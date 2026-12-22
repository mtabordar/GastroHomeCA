import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ShoppingListsClient, ProductsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { ArrowLeft, Plus, Package } from 'lucide-react';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

export function ShoppingListDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [list, setList] = useState(null);
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({
    ProductId: '',
    Quantity: 1,
    Note: ''
  });
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');

  const fetchList = useCallback(async () => {
    try {
      setLoading(true);
      const client = new ShoppingListsClient(null, httpClient);
      const listDto = await client.shoppingLists(parseInt(id));
      setList(listDto);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load shopping list');
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    fetchList();

    const fetchProducts = async () => {
      try {
        const productsClient = new ProductsClient(null, httpClient);
        const result = await productsClient.productsAll();
        setProducts(result || []);
      } catch {
        setProducts([]);
      }
    };
    fetchProducts();
  }, [id, fetchList]);

  const handleAddItem = async (e) => {
    e.preventDefault();

    if (!formData.ProductId) {
      setError('Please select a product');
      return;
    }

    setIsSubmitting(true);
    setSuccessMessage('');

    try {
      const client = new ShoppingListsClient(null, httpClient);
      await client.items(parseInt(id), {
        productId: parseInt(formData.ProductId),
        quantity: parseInt(formData.Quantity),
        note: formData.Note || null
      });

      setSuccessMessage('Item added to list!');
      setFormData({ ProductId: '', Quantity: 1, Note: '' });
      setError('');
      fetchList();
    } catch (err) {
      setError(err.message || 'Failed to add item');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleTogglePurchased = async (item) => {
    try {
      const client = new ShoppingListsClient(null, httpClient);
      await client.purchased(item.id, { isPurchased: !item.isPurchased });
      fetchList();
    } catch (err) {
      setError(err.message || 'Failed to update item');
    }
  };

  if (loading) {
    return (
      <div className="page">
        <p className="muted">Loading shopping list…</p>
      </div>
    );
  }

  if (error && !list) {
    return (
      <div className="page">
        <div className="alert alert-error">{error}</div>
      </div>
    );
  }

  if (!list) {
    return (
      <div className="page">
        <div className="alert alert-error">Shopping list not found</div>
      </div>
    );
  }

  return (
    <div className="page">
      <button className="back-link" onClick={() => navigate('/shopping-lists')}>
        <ArrowLeft size={15} strokeWidth={2.2} />
        Back to Lists
      </button>
      <p className="eyebrow">Shopping list</p>
      <h1 className="page-title">{list.name}</h1>

      <div className="card info-grid">
        <div>
          <div className="info-label">Created</div>
          <div className="info-value">{new Date(list.createdDate).toLocaleDateString()}</div>
        </div>
        <div>
          <div className="info-label">Progress</div>
          <div className="info-value price">
            {list.purchasedCount}/{list.itemCount} items purchased
          </div>
        </div>
      </div>

      <div className="section-head">
        <span className="section-icon">
          <Plus size={15} strokeWidth={2.4} />
        </span>
        <h2>Add an item</h2>
      </div>

      <form className="card form-inline" onSubmit={handleAddItem}>
        <div className="field grow">
          <label htmlFor="itemProduct">Product</label>
          <select
            id="itemProduct"
            value={formData.ProductId}
            onChange={(e) => setFormData({ ...formData, ProductId: e.target.value })}
          >
            <option value="">Select a product…</option>
            {products.map((product) => (
              <option key={product.id} value={product.id}>
                {product.name}
              </option>
            ))}
          </select>
        </div>
        <div className="field">
          <label htmlFor="itemQuantity">Quantity</label>
          <input
            id="itemQuantity"
            type="number"
            min="1"
            value={formData.Quantity}
            onChange={(e) => setFormData({ ...formData, Quantity: e.target.value })}
          />
        </div>
        <div className="field grow">
          <label htmlFor="itemNote">
            Note <span className="muted">(optional)</span>
          </label>
          <input
            id="itemNote"
            type="text"
            placeholder="Add a note about this item"
            value={formData.Note}
            onChange={(e) => setFormData({ ...formData, Note: e.target.value })}
          />
        </div>
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Adding…' : 'Add Item'}
        </button>
      </form>

      {error && <div className="alert alert-error">{error}</div>}
      {successMessage && <div className="alert alert-success">{successMessage}</div>}

      <div className="section-head">
        <span className="section-icon">
          <Package size={15} strokeWidth={2} />
        </span>
        <h2>List items</h2>
      </div>

      {list.items.length === 0 ? (
        <EmptyState icon={Package} text="No items in this list yet." />
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Purchased</th>
                <th>Product</th>
                <th>Quantity</th>
                <th>Note</th>
              </tr>
            </thead>
            <tbody>
              {list.items.map((item) => (
                <tr key={item.id} className={item.isPurchased ? 'done' : undefined}>
                  <td>
                    <input
                      type="checkbox"
                      checked={item.isPurchased}
                      onChange={() => handleTogglePurchased(item)}
                    />
                  </td>
                  <td>{item.productName}</td>
                  <td>{item.quantity}</td>
                  <td>{item.note || ''}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
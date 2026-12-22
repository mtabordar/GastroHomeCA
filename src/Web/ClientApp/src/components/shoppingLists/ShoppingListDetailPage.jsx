import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ShoppingListsClient, ProductsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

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
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Shopping List...</h1>
      </div>
    );
  }

  if (error && !list) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Error</h1>
        <div style={styles.errorMessage}>{error}</div>
      </div>
    );
  }

  if (!list) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Shopping list not found</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <button style={styles.backButton} onClick={() => navigate('/shopping-lists')}>
          ← Back to Lists
        </button>
        <h1 style={styles.title}>{list.name}</h1>
      </div>

      <div style={styles.card}>
        <p><strong>Created:</strong> {new Date(list.createdDate).toLocaleDateString()}</p>
        <p><strong>Progress:</strong> {list.purchasedCount}/{list.itemCount} items purchased</p>
      </div>

      <form style={styles.form} onSubmit={handleAddItem}>
        <div style={styles.field}>
          <label htmlFor="itemProduct">Product *</label>
          <select
            id="itemProduct"
            value={formData.ProductId}
            onChange={(e) => setFormData({ ...formData, ProductId: e.target.value })}
          >
            <option value="">Select a product...</option>
            {products.map((product) => (
              <option key={product.id} value={product.id}>
                {product.name}
              </option>
            ))}
          </select>
        </div>
        <div style={styles.field}>
          <label htmlFor="itemQuantity">Quantity *</label>
          <input
            id="itemQuantity"
            type="number"
            min="1"
            value={formData.Quantity}
            onChange={(e) => setFormData({ ...formData, Quantity: e.target.value })}
          />
        </div>
        <div style={styles.field}>
          <label htmlFor="itemNote">Note</label>
          <input
            id="itemNote"
            type="text"
            placeholder="Optional note"
            value={formData.Note}
            onChange={(e) => setFormData({ ...formData, Note: e.target.value })}
          />
        </div>
        <button type="submit" style={styles.addButton} disabled={isSubmitting}>
          {isSubmitting ? 'Adding...' : 'Add Item'}
        </button>
      </form>

      {error && <div style={styles.errorMessage}>{error}</div>}
      {successMessage && <div style={styles.successMessage}>{successMessage}</div>}

      <h2 style={styles.sectionTitle}>Items</h2>
      {list.items.length === 0 ? (
        <p style={styles.empty}>No items in this list yet.</p>
      ) : (
        <table style={styles.table}>
          <thead>
            <tr>
              <th style={styles.th}>Purchased</th>
              <th style={styles.th}>Product</th>
              <th style={styles.th}>Quantity</th>
              <th style={styles.th}>Note</th>
            </tr>
          </thead>
          <tbody>
            {list.items.map((item) => (
              <tr key={item.id} style={item.isPurchased ? styles.purchasedRow : undefined}>
                <td style={styles.td}>
                  <input
                    type="checkbox"
                    checked={item.isPurchased}
                    onChange={() => handleTogglePurchased(item)}
                  />
                </td>
                <td style={styles.td}>{item.productName}</td>
                <td style={styles.td}>{item.quantity}</td>
                <td style={styles.td}>{item.note || ''}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
}

const styles = {
  container: {
    maxWidth: '800px',
    margin: '0 auto',
    padding: '20px'
  },
  header: {
    display: 'flex',
    alignItems: 'center',
    gap: '16px',
    marginBottom: '20px'
  },
  backButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#6c757d',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  title: {
    margin: 0,
    fontSize: '28px',
    color: 'var(--pico-color)'
  },
  card: {
    padding: '16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    backgroundColor: 'var(--pico-card-background-color)',
    marginBottom: '20px',
    fontSize: '16px',
    color: 'var(--pico-muted-color)'
  },
  form: {
    display: 'flex',
    gap: '12px',
    alignItems: 'flex-end',
    marginBottom: '20px',
    padding: '16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    backgroundColor: 'var(--pico-card-background-color)'
  },
  field: {
    display: 'flex',
    flexDirection: 'column',
    gap: '4px',
    fontSize: '14px',
    color: 'var(--pico-muted-color)'
  },
  addButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  sectionTitle: {
    fontSize: '20px',
    color: 'var(--pico-color)',
    marginBottom: '12px'
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse'
  },
  th: {
    textAlign: 'left',
    padding: '8px',
    borderBottom: '2px solid var(--pico-muted-border-color)',
    color: 'var(--pico-muted-color)',
    fontSize: '14px'
  },
  td: {
    padding: '8px',
    borderBottom: '1px solid var(--pico-muted-border-color)',
    color: 'var(--pico-color)'
  },
  purchasedRow: {
    opacity: 0.6
  },
  empty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic'
  },
  errorMessage: {
    padding: '12px',
    marginBottom: '16px',
    backgroundColor: '#f8d7da',
    color: '#721c24',
    borderRadius: '4px'
  },
  successMessage: {
    padding: '12px',
    marginBottom: '16px',
    backgroundColor: '#d4edda',
    color: '#155724',
    borderRadius: '4px'
  }
};

export default ShoppingListDetailPage;
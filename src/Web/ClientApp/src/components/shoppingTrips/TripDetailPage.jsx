import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ShoppingTripsClient, ProductsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { ArrowLeft, Plus, Package } from 'lucide-react';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

export function TripDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [trip, setTrip] = useState(null);
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({
    ProductId: '',
    Quantity: 1,
    PricePaid: ''
  });
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');

  const fetchTrip = useCallback(async () => {
    try {
      setLoading(true);
      const client = new ShoppingTripsClient(null, httpClient);
      const tripDto = await client.shoppingTrips(parseInt(id));
      setTrip(tripDto);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load trip');
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    fetchTrip();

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
  }, [id, fetchTrip]);

  const handleAddItem = async (e) => {
    e.preventDefault();

    if (!formData.ProductId) {
      setError('Please select a product');
      return;
    }

    setIsSubmitting(true);
    setSuccessMessage('');

    try {
      const client = new ShoppingTripsClient(null, httpClient);
      await client.items(parseInt(id), {
        productId: parseInt(formData.ProductId),
        quantity: parseInt(formData.Quantity),
        pricePaid: parseFloat(formData.PricePaid)
      });

      setSuccessMessage('Item added to trip!');
      setFormData({ ProductId: '', Quantity: 1, PricePaid: '' });
      setError('');
      fetchTrip();
    } catch (err) {
      setError(err.message || 'Failed to add item');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div className="page">
        <p className="muted">Loading trip…</p>
      </div>
    );
  }

  if (error && !trip) {
    return (
      <div className="page">
        <div className="alert alert-error">{error}</div>
      </div>
    );
  }

  if (!trip) {
    return (
      <div className="page">
        <div className="alert alert-error">Trip not found</div>
      </div>
    );
  }

  return (
    <div className="page">
      <button className="back-link" onClick={() => navigate('/trips')}>
        <ArrowLeft size={15} strokeWidth={2.2} />
        Back to Trips
      </button>
      <p className="eyebrow">Shopping trip</p>
      <h1 className="page-title">Trip #{trip.id}</h1>

      <div className="card info-grid">
        <div>
          <div className="info-label">Date</div>
          <div className="info-value">{new Date(trip.tripDate).toLocaleDateString()}</div>
        </div>
        {trip.note && (
          <div>
            <div className="info-label">Note</div>
            <div className="info-value">{trip.note}</div>
          </div>
        )}
        {trip.storeName && (
          <div>
            <div className="info-label">Store</div>
            <div className="info-value">{trip.storeName}</div>
          </div>
        )}
        <div>
          <div className="info-label">Total</div>
          <div className="info-value price">${trip.total.toFixed(2)}</div>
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
                {product.name} (${product.currentPrice.toFixed(2)})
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
        <div className="field">
          <label htmlFor="itemPrice">Price Paid ($)</label>
          <input
            id="itemPrice"
            type="number"
            min="0"
            step="0.01"
            placeholder="0.00"
            value={formData.PricePaid}
            onChange={(e) => setFormData({ ...formData, PricePaid: e.target.value })}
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
        <h2>Trip items</h2>
      </div>

      {trip.items.length === 0 ? (
        <EmptyState icon={Package} text="No items in this trip yet." />
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>Product</th>
                <th>Quantity</th>
                <th>Price Paid</th>
                <th>Subtotal</th>
              </tr>
            </thead>
            <tbody>
              {trip.items.map((item) => (
                <tr key={item.id}>
                  <td>{item.productName}</td>
                  <td>{item.quantity}</td>
                  <td>${item.pricePaid.toFixed(2)}</td>
                  <td>${item.subtotal.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
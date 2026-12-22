import React, { useState, useEffect, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ShoppingTripsClient, ProductsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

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
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Trip...</h1>
      </div>
    );
  }

  if (error && !trip) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Error</h1>
        <div style={styles.errorMessage}>{error}</div>
      </div>
    );
  }

  if (!trip) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Trip not found</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <button style={styles.backButton} onClick={() => navigate('/trips')}>
          ← Back to Trips
        </button>
        <h1 style={styles.title}>Trip #{trip.id}</h1>
      </div>

      <div style={styles.card}>
        <p><strong>Date:</strong> {new Date(trip.tripDate).toLocaleDateString()}</p>
        {trip.note && <p><strong>Note:</strong> {trip.note}</p>}
        <p><strong>Total:</strong> ${trip.total.toFixed(2)}</p>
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
                {product.name} (${product.currentPrice.toFixed(2)})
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
          <label htmlFor="itemPrice">Price Paid *</label>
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
        <button type="submit" style={styles.addButton} disabled={isSubmitting}>
          {isSubmitting ? 'Adding...' : 'Add Item'}
        </button>
      </form>

      {error && <div style={styles.errorMessage}>{error}</div>}
      {successMessage && <div style={styles.successMessage}>{successMessage}</div>}

      <h2 style={styles.sectionTitle}>Items</h2>
      {trip.items.length === 0 ? (
        <p style={styles.empty}>No items in this trip yet.</p>
      ) : (
        <table style={styles.table}>
          <thead>
            <tr>
              <th style={styles.th}>Product</th>
              <th style={styles.th}>Quantity</th>
              <th style={styles.th}>Price Paid</th>
              <th style={styles.th}>Subtotal</th>
            </tr>
          </thead>
          <tbody>
            {trip.items.map((item) => (
              <tr key={item.id}>
                <td style={styles.td}>{item.productName}</td>
                <td style={styles.td}>{item.quantity}</td>
                <td style={styles.td}>${item.pricePaid.toFixed(2)}</td>
                <td style={styles.td}>${item.subtotal.toFixed(2)}</td>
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
    margin: '20px 0 12px 0'
  },
  empty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic'
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse',
    backgroundColor: 'var(--pico-card-background-color)',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px'
  },
  th: {
    textAlign: 'left',
    padding: '10px 12px',
    borderBottom: '2px solid var(--pico-muted-border-color)',
    color: 'var(--pico-color)'
  },
  td: {
    padding: '10px 12px',
    borderBottom: '1px solid var(--pico-muted-border-color)',
    color: 'var(--pico-muted-color)'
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

export default TripDetailPage;
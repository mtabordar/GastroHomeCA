import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ShoppingTripsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

const httpClient = createSingletonHttpClient();

export function TripsPage() {
  const navigate = useNavigate();
  const [trips, setTrips] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({ TripDate: '', Note: '' });
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');

  const fetchTrips = async () => {
    try {
      setLoading(true);
      const client = new ShoppingTripsClient(null, httpClient);
      const result = await client.shoppingTripsAll();
      setTrips(result || []);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load trips');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchTrips();
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!formData.TripDate) {
      setError('Trip date is required');
      return;
    }

    setIsSubmitting(true);
    setSuccessMessage('');

    try {
      const client = new ShoppingTripsClient(null, httpClient);
      const tripId = await client.createShoppingTrip({
        tripDate: formData.TripDate,
        note: formData.Note || null
      });

      setSuccessMessage('Shopping trip created!');
      setFormData({ TripDate: '', Note: '' });
      setError('');
      navigate(`/trips/${tripId}`);
    } catch (err) {
      setError(err.message || 'Failed to create trip');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Trips...</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Shopping Trips</h1>

      {error && <div style={styles.errorMessage}>{error}</div>}
      {successMessage && <div style={styles.successMessage}>{successMessage}</div>}

      <form style={styles.form} onSubmit={handleSubmit}>
        <div style={styles.field}>
          <label htmlFor="tripDate">Trip Date *</label>
          <input
            id="tripDate"
            type="date"
            value={formData.TripDate}
            onChange={(e) => setFormData({ ...formData, TripDate: e.target.value })}
          />
        </div>
        <div style={styles.field}>
          <label htmlFor="tripNote">Note</label>
          <input
            id="tripNote"
            type="text"
            placeholder="Optional note"
            value={formData.Note}
            onChange={(e) => setFormData({ ...formData, Note: e.target.value })}
          />
        </div>
        <button type="submit" style={styles.createButton} disabled={isSubmitting}>
          {isSubmitting ? 'Creating...' : 'Create Trip'}
        </button>
      </form>

      {trips.length === 0 ? (
        <p style={styles.empty}>No shopping trips yet.</p>
      ) : (
        <div style={styles.list}>
          {trips.map((trip) => (
            <div
              key={trip.id}
              style={styles.card}
              onClick={() => navigate(`/trips/${trip.id}`)}
            >
              <div style={styles.cardHeader}>
                <h3 style={styles.cardTitle}>Trip #{trip.id}</h3>
                <span style={styles.cardTotal}>${trip.total.toFixed(2)}</span>
              </div>
              <p style={styles.cardMeta}>
                {new Date(trip.tripDate).toLocaleDateString()} · {trip.itemCount} item(s)
              </p>
              {trip.note && <p style={styles.cardNote}>{trip.note}</p>}
            </div>
          ))}
        </div>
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
  title: {
    margin: '0 0 20px 0',
    fontSize: '28px',
    color: 'var(--pico-color)'
  },
  form: {
    display: 'flex',
    gap: '12px',
    alignItems: 'flex-end',
    marginBottom: '24px',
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
  createButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  empty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic'
  },
  list: {
    display: 'flex',
    flexDirection: 'column',
    gap: '12px'
  },
  card: {
    padding: '16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    backgroundColor: 'var(--pico-card-background-color)',
    cursor: 'pointer',
    boxShadow: '0 1px 3px rgba(0,0,0,0.08)'
  },
  cardHeader: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center'
  },
  cardTitle: {
    margin: 0,
    fontSize: '18px',
    color: 'var(--pico-color)'
  },
  cardTotal: {
    fontSize: '18px',
    fontWeight: 'bold',
    color: '#28a745'
  },
  cardMeta: {
    margin: '6px 0 0 0',
    fontSize: '14px',
    color: 'var(--pico-muted-color)'
  },
  cardNote: {
    margin: '6px 0 0 0',
    fontSize: '14px',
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

export default TripsPage;
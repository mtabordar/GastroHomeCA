import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ShoppingTripsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { ShoppingBag } from 'lucide-react';
import { EmptyState } from '../ui';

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
      <div className="page">
        <p className="muted">Loading trips…</p>
      </div>
    );
  }

  return (
    <div className="page">
      <p className="eyebrow">Grocery workspace</p>
      <h1 className="page-title">Shopping Trips</h1>
      <p className="page-sub">Log each grocery run and keep track of what you bought.</p>

      {error && <div className="alert alert-error">{error}</div>}
      {successMessage && <div className="alert alert-success">{successMessage}</div>}

      <form className="card form-inline" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="tripDate">Trip Date</label>
          <input
            id="tripDate"
            type="date"
            value={formData.TripDate}
            onChange={(e) => setFormData({ ...formData, TripDate: e.target.value })}
          />
        </div>
        <div className="field grow">
          <label htmlFor="tripNote">
            Note <span className="muted">(optional)</span>
          </label>
          <input
            id="tripNote"
            type="text"
            placeholder="Add a note about this trip"
            value={formData.Note}
            onChange={(e) => setFormData({ ...formData, Note: e.target.value })}
          />
        </div>
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Creating…' : 'Create Trip'}
        </button>
      </form>

      <div className="list-head">
        <h2>All trips</h2>
      </div>

      {trips.length === 0 ? (
        <EmptyState icon={ShoppingBag} text="No shopping trips yet." />
      ) : (
        <div className="grid">
          {trips.map((trip) => (
            <article
              className="card card-click"
              key={trip.id}
              onClick={() => navigate(`/trips/${trip.id}`)}
            >
              <div className="pc-top">
                <span className="tile tile-produce">
                  <ShoppingBag size={18} strokeWidth={2} />
                </span>
                <div className="pc-name">Trip #{trip.id}</div>
                <span className="pc-price">${trip.total.toFixed(2)}</span>
              </div>
              <p className="pc-meta">
                {new Date(trip.tripDate).toLocaleDateString()} · {trip.itemCount} items
              </p>
              {trip.note && <p className="pc-meta">{trip.note}</p>}
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
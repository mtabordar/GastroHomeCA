import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { PurchaseHistoryClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import {
  ShoppingBasket,
  ReceiptText,
  ShoppingBag,
  Package,
  TrendingUp,
} from 'lucide-react';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

const emptyFilters = { from: '', to: '', productId: '', tripId: '' };

function toFilterParams(filters) {
  return {
    from: filters.from ? new Date(filters.from) : undefined,
    to: filters.to ? new Date(filters.to) : undefined,
    productId: filters.productId ? Number(filters.productId) : undefined,
    tripId: filters.tripId ? Number(filters.tripId) : undefined
  };
}

export function PurchaseHistoryPage() {
  const navigate = useNavigate();
  const [filters, setFilters] = useState(emptyFilters);
  const [entries, setEntries] = useState([]);
  const [summary, setSummary] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchData = async (activeFilters) => {
    try {
      setLoading(true);
      const params = toFilterParams(activeFilters);
      const client = new PurchaseHistoryClient(null, httpClient);
      const [history, summaryResult] = await Promise.all([
        client.purchaseHistory(params.from, params.to, params.productId, params.tripId),
        client.summary(params.from, params.to, params.productId)
      ]);
      setEntries(history || []);
      setSummary(summaryResult || null);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load purchase history');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData(emptyFilters);
  }, []);

  const handleApply = (e) => {
    e.preventDefault();

    if (filters.from && filters.to && filters.from > filters.to) {
      setError('"From" date must be earlier than or equal to "To" date');
      return;
    }

    fetchData(filters);
  };

  const handleClear = () => {
    setFilters(emptyFilters);
    fetchData(emptyFilters);
  };

  return (
    <div className="page">
      <p className="eyebrow">Grocery workspace</p>
      <h1 className="page-title">Purchase History</h1>
      <p className="page-sub">Explore your purchases and see where your grocery budget went.</p>

      {error && <div className="alert alert-error">{error}</div>}

      <form className="card form-inline" onSubmit={handleApply}>
        <div className="field">
          <label htmlFor="from">From</label>
          <input
            id="from"
            type="date"
            value={filters.from}
            onChange={(e) => setFilters({ ...filters, from: e.target.value })}
          />
        </div>
        <div className="field">
          <label htmlFor="to">To</label>
          <input
            id="to"
            type="date"
            value={filters.to}
            onChange={(e) => setFilters({ ...filters, to: e.target.value })}
          />
        </div>
        <div className="field">
          <label htmlFor="productId">Product ID</label>
          <input
            id="productId"
            type="number"
            min="1"
            placeholder="All"
            value={filters.productId}
            onChange={(e) => setFilters({ ...filters, productId: e.target.value })}
          />
        </div>
        <div className="field">
          <label htmlFor="tripId">Trip ID</label>
          <input
            id="tripId"
            type="number"
            min="1"
            placeholder="All"
            value={filters.tripId}
            onChange={(e) => setFilters({ ...filters, tripId: e.target.value })}
          />
        </div>
        <button type="submit" disabled={loading}>
          Apply
        </button>
        <button type="button" className="btn-outline" onClick={handleClear} disabled={loading}>
          Clear
        </button>
      </form>

      {summary && (
        <>
          <div className="stat-grid">
            <div className="card stat-card">
              <span className="stat-label">
                <ShoppingBasket size={15} />
                Total spent
              </span>
              <span className="stat-value">${summary.totalSpent.toFixed(2)}</span>
            </div>
            <div className="card stat-card">
              <span className="stat-label">
                <ReceiptText size={15} />
                Purchases
              </span>
              <span className="stat-value">{summary.itemCount}</span>
            </div>
            <div className="card stat-card">
              <span className="stat-label">
                <ShoppingBag size={15} />
                Trips
              </span>
              <span className="stat-value">{summary.tripCount}</span>
            </div>
            <div className="card stat-card">
              <span className="stat-label">
                <Package size={15} />
                Products
              </span>
              <span className="stat-value">{summary.productCount}</span>
            </div>
          </div>

          {summary.topProducts.length > 0 && (
            <>
              <div className="section-head">
                <span className="section-icon">
                  <TrendingUp size={15} strokeWidth={2} />
                </span>
                <h2>Top products</h2>
              </div>
              <div className="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Product</th>
                      <th>Times</th>
                      <th>Quantity</th>
                      <th>Spent</th>
                      <th>Last purchased</th>
                    </tr>
                  </thead>
                  <tbody>
                    {summary.topProducts.map((product) => (
                      <tr key={product.productId}>
                        <td>{product.productName}</td>
                        <td>{product.timesPurchased}</td>
                        <td>{product.totalQuantity}</td>
                        <td>${product.totalSpent.toFixed(2)}</td>
                        <td>
                          {product.lastPurchasedDate
                            ? new Date(product.lastPurchasedDate).toLocaleDateString()
                            : '-'}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </>
          )}
        </>
      )}

      <div className="list-head">
        <h2>Purchase entries</h2>
      </div>

      {loading ? (
        <p className="muted">Loading…</p>
      ) : entries.length === 0 ? (
        <EmptyState icon={ReceiptText} text="No purchases match the current filters." />
      ) : (
        <div className="grid">
          {entries.map((entry) => (
            <article
              className="card card-click"
              key={entry.shoppingTripItemId}
              onClick={() => navigate(`/trips/${entry.shoppingTripId}`)}
            >
              <div className="pc-top">
                <div className="pc-name">{entry.productName}</div>
                <span className="pc-price">${entry.subtotal.toFixed(2)}</span>
              </div>
              <p className="pc-meta">
                {new Date(entry.tripDate).toLocaleDateString()} · Trip #{entry.shoppingTripId} ·{' '}
                {entry.quantity} × ${entry.pricePaid.toFixed(2)}
              </p>
              {entry.category && <span className="badge badge-under">{entry.category}</span>}
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
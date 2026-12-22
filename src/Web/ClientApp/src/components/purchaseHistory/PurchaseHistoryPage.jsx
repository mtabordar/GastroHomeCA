import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { PurchaseHistoryClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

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
    <div style={styles.container}>
      <h1 style={styles.title}>Purchase History</h1>

      {error && <div style={styles.errorMessage}>{error}</div>}

      <form style={styles.form} onSubmit={handleApply}>
        <div style={styles.field}>
          <label htmlFor="from">From</label>
          <input
            id="from"
            type="date"
            value={filters.from}
            onChange={(e) => setFilters({ ...filters, from: e.target.value })}
          />
        </div>
        <div style={styles.field}>
          <label htmlFor="to">To</label>
          <input
            id="to"
            type="date"
            value={filters.to}
            onChange={(e) => setFilters({ ...filters, to: e.target.value })}
          />
        </div>
        <div style={styles.field}>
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
        <div style={styles.field}>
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
        <button type="submit" style={styles.applyButton} disabled={loading}>
          Apply
        </button>
        <button type="button" style={styles.clearButton} onClick={handleClear} disabled={loading}>
          Clear
        </button>
      </form>

      {summary && (
        <div style={styles.summaryPanel}>
          <div style={styles.summaryStats}>
            <div style={styles.stat}>
              <span style={styles.statValue}>${summary.totalSpent.toFixed(2)}</span>
              <span style={styles.statLabel}>Total spent</span>
            </div>
            <div style={styles.stat}>
              <span style={styles.statValue}>{summary.itemCount}</span>
              <span style={styles.statLabel}>Purchases</span>
            </div>
            <div style={styles.stat}>
              <span style={styles.statValue}>{summary.tripCount}</span>
              <span style={styles.statLabel}>Trips</span>
            </div>
            <div style={styles.stat}>
              <span style={styles.statValue}>{summary.productCount}</span>
              <span style={styles.statLabel}>Products</span>
            </div>
          </div>

          {summary.topProducts.length > 0 && (
            <div style={styles.topProducts}>
              <h3 style={styles.topProductsTitle}>Most purchased products</h3>
              <table style={styles.table}>
                <thead>
                  <tr>
                    <th style={styles.th}>Product</th>
                    <th style={styles.th}>Times</th>
                    <th style={styles.th}>Quantity</th>
                    <th style={styles.th}>Spent</th>
                    <th style={styles.th}>Last purchased</th>
                  </tr>
                </thead>
                <tbody>
                  {summary.topProducts.map((product) => (
                    <tr key={product.productId}>
                      <td style={styles.td}>{product.productName}</td>
                      <td style={styles.td}>{product.timesPurchased}</td>
                      <td style={styles.td}>{product.totalQuantity}</td>
                      <td style={styles.td}>${product.totalSpent.toFixed(2)}</td>
                      <td style={styles.td}>
                        {product.lastPurchasedDate
                          ? new Date(product.lastPurchasedDate).toLocaleDateString()
                          : '-'}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      )}

      {loading ? (
        <p style={styles.empty}>Loading...</p>
      ) : entries.length === 0 ? (
        <p style={styles.empty}>No purchases match the current filters.</p>
      ) : (
        <div style={styles.list}>
          {entries.map((entry) => (
            <div
              key={entry.shoppingTripItemId}
              style={styles.card}
              onClick={() => navigate(`/trips/${entry.shoppingTripId}`)}
            >
              <div style={styles.cardHeader}>
                <span style={styles.cardTitle}>{entry.productName}</span>
                <span style={styles.cardTotal}>${entry.subtotal.toFixed(2)}</span>
              </div>
              <p style={styles.cardMeta}>
                {new Date(entry.tripDate).toLocaleDateString()} · Trip #{entry.shoppingTripId} ·{' '}
                {entry.quantity} × ${entry.pricePaid.toFixed(2)}
              </p>
              {entry.category && <p style={styles.cardNote}>{entry.category}</p>}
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
    flexWrap: 'wrap',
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
  applyButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  clearButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#6c757d',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  summaryPanel: {
    marginBottom: '24px',
    padding: '16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    backgroundColor: 'var(--pico-card-background-color)'
  },
  summaryStats: {
    display: 'flex',
    gap: '24px',
    flexWrap: 'wrap',
    marginBottom: '16px'
  },
  stat: {
    display: 'flex',
    flexDirection: 'column'
  },
  statValue: {
    fontSize: '20px',
    fontWeight: 'bold',
    color: '#28a745'
  },
  statLabel: {
    fontSize: '13px',
    color: 'var(--pico-muted-color)'
  },
  topProducts: {
    marginTop: '8px'
  },
  topProductsTitle: {
    margin: '0 0 8px 0',
    fontSize: '16px',
    color: 'var(--pico-color)'
  },
  table: {
    width: '100%',
    borderCollapse: 'collapse',
    fontSize: '14px'
  },
  th: {
    textAlign: 'left',
    padding: '6px 8px',
    borderBottom: '2px solid var(--pico-muted-border-color)',
    color: 'var(--pico-muted-color)'
  },
  td: {
    padding: '6px 8px',
    borderBottom: '1px solid var(--pico-muted-border-color)',
    color: 'var(--pico-color)'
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
    fontSize: '16px',
    fontWeight: 'bold',
    color: 'var(--pico-color)'
  },
  cardTotal: {
    fontSize: '16px',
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
  }
};

export default PurchaseHistoryPage;
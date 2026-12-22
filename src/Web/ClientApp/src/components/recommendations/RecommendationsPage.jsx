import React, { useState, useEffect } from 'react';
import { RecommendationsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

const httpClient = createSingletonHttpClient();

function formatDate(value) {
  return value ? new Date(value).toLocaleDateString() : '-';
}

function ProductList({ title, items, emptyText, renderDetail }) {
  return (
    <div style={styles.section}>
      <h2 style={styles.sectionTitle}>{title}</h2>
      {items.length === 0 ? (
        <p style={styles.empty}>{emptyText}</p>
      ) : (
        <div style={styles.list}>
          {items.map((item) => (
            <div key={item.productId} style={styles.card}>
              <div style={styles.cardHeader}>
                <span style={styles.cardTitle}>{item.productName}</span>
                {item.category && <span style={styles.cardBadge}>{item.category}</span>}
              </div>
              <p style={styles.cardMeta}>{renderDetail(item)}</p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export function RecommendationsPage() {
  const [recommendations, setRecommendations] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const fetchRecommendations = async () => {
    try {
      setLoading(true);
      const client = new RecommendationsClient(null, httpClient);
      const result = await client.recommendations();
      setRecommendations(result || null);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load recommendations');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRecommendations();
  }, []);

  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Recommendations</h1>

      {error && <div style={styles.errorMessage}>{error}</div>}

      {loading ? (
        <p style={styles.empty}>Loading...</p>
      ) : !recommendations ? null : (
        <>
          <ProductList
            title="Running out soon"
            items={recommendations.runningOutSoon}
            emptyText="Nothing is expected to run out soon."
            renderDetail={(item) =>
              `Purchased every ~${item.averageIntervalDays.toFixed(0)} days · last purchased ${formatDate(item.lastPurchasedDate)} (${item.daysSinceLastPurchase} days ago)`
            }
          />
          <ProductList
            title="Overdue"
            items={recommendations.overdueProducts}
            emptyText="No product is overdue relative to its usual purchase interval."
            renderDetail={(item) =>
              `Purchased every ~${item.averageIntervalDays.toFixed(0)} days · last purchased ${formatDate(item.lastPurchasedDate)} (${item.daysSinceLastPurchase} days ago)`
            }
          />
          <ProductList
            title="Price drop"
            items={recommendations.priceDrops}
            emptyText="No current price is lower than the last recorded price."
            renderDetail={(item) =>
              `Was $${item.previousPrice.toFixed(2)} · now $${item.currentPrice.toFixed(2)} (save $${(item.previousPrice - item.currentPrice).toFixed(2)})`
            }
          />
          <ProductList
            title="Quantity trend"
            items={recommendations.quantityTrends}
            emptyText="No product shows an increasing purchase quantity."
            renderDetail={(item) =>
              `Average quantity ${item.averageQuantityPerPurchase.toFixed(1)} → recent ${item.recentAverageQuantity.toFixed(1)} per purchase`
            }
          />
          <ProductList
            title="Most purchased"
            items={recommendations.frequentProducts}
            emptyText="No purchase patterns yet."
            renderDetail={(item) =>
              `${item.timesPurchased} purchases · ${item.totalQuantity} units total`
            }
          />
        </>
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
  section: {
    marginBottom: '24px'
  },
  sectionTitle: {
    margin: '0 0 10px 0',
    fontSize: '18px',
    color: 'var(--pico-color)'
  },
  list: {
    display: 'flex',
    flexDirection: 'column',
    gap: '10px'
  },
  card: {
    padding: '14px 16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    backgroundColor: 'var(--pico-card-background-color)',
    boxShadow: '0 1px 3px rgba(0,0,0,0.08)'
  },
  cardHeader: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center'
  },
  cardTitle: {
    fontSize: '15px',
    fontWeight: 'bold',
    color: 'var(--pico-color)'
  },
  cardBadge: {
    fontSize: '12px',
    padding: '2px 8px',
    borderRadius: '10px',
    backgroundColor: 'var(--pico-muted-border-color)',
    color: 'var(--pico-muted-color)'
  },
  cardMeta: {
    margin: '6px 0 0 0',
    fontSize: '13px',
    color: 'var(--pico-muted-color)'
  },
  empty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic',
    margin: '0'
  },
  errorMessage: {
    padding: '12px',
    marginBottom: '16px',
    backgroundColor: '#f8d7da',
    color: '#721c24',
    borderRadius: '4px'
  }
};

export default RecommendationsPage;
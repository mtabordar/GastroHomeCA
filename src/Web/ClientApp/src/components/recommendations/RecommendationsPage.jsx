import React, { useState, useEffect } from 'react';
import {
  ShoppingBag,
  CalendarDays,
  ArrowDownRight,
  TrendingUp,
  ShoppingBasket,
  Sparkles,
} from 'lucide-react';
import { RecommendationsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

function formatDate(value) {
  return value ? new Date(value).toLocaleDateString() : '-';
}

function RecommendationSection({ icon: Icon, title, items, emptyText, badgeClass, renderDetail }) {
  return (
    <>
      <div className="section-head">
        <span className="section-icon">
          <Icon size={15} strokeWidth={2} />
        </span>
        <h2>{title}</h2>
      </div>
      {items.length === 0 ? (
        <EmptyState icon={Icon} text={emptyText} />
      ) : (
        <div className="grid">
          {items.map((item) => (
            <article className="card" key={item.productId}>
              <div className="pc-top">
                <span className="pc-name">{item.productName}</span>
                {item.category && (
                  <span className={`badge ${badgeClass || ''}`}>{item.category}</span>
                )}
              </div>
              <p className="pc-meta">{renderDetail(item)}</p>
            </article>
          ))}
        </div>
      )}
    </>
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
    <div className="page">
      <p className="eyebrow">
        <Sparkles size={13} />
        Grocery insights
      </p>
      <h1 className="page-title">Recommendations</h1>
      <p className="page-sub">What to buy next, what to watch, and where you can save.</p>

      {error && <div className="alert alert-error">{error}</div>}

      {loading ? (
        <p className="muted">Loading…</p>
      ) : !recommendations ? null : (
        <>
          <RecommendationSection
            icon={ShoppingBag}
            title="Running out soon"
            items={recommendations.runningOutSoon}
            emptyText="Nothing is expected to run out soon."
            badgeClass="badge-under"
            renderDetail={(item) =>
              `Purchased every ~${item.averageIntervalDays.toFixed(0)} days · last purchased ${formatDate(item.lastPurchasedDate)} (${item.daysSinceLastPurchase} days ago)`
            }
          />
          <RecommendationSection
            icon={CalendarDays}
            title="Overdue"
            items={recommendations.overdueProducts}
            emptyText="No product is overdue relative to its usual purchase interval."
            renderDetail={(item) =>
              `Purchased every ~${item.averageIntervalDays.toFixed(0)} days · last purchased ${formatDate(item.lastPurchasedDate)} (${item.daysSinceLastPurchase} days ago)`
            }
          />
          <RecommendationSection
            icon={ArrowDownRight}
            title="Price drops"
            items={recommendations.priceDrops}
            emptyText="No current price is lower than the last recorded price."
            renderDetail={(item) =>
              `Was $${item.previousPrice.toFixed(2)} · now $${item.currentPrice.toFixed(2)} (save $${(item.previousPrice - item.currentPrice).toFixed(2)})`
            }
          />
          <RecommendationSection
            icon={TrendingUp}
            title="Quantity trends"
            items={recommendations.quantityTrends}
            emptyText="No product shows an increasing purchase quantity."
            renderDetail={(item) =>
              `Average quantity ${item.averageQuantityPerPurchase.toFixed(1)} → recent ${item.recentAverageQuantity.toFixed(1)} per purchase`
            }
          />
          <RecommendationSection
            icon={ShoppingBasket}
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

export default RecommendationsPage;
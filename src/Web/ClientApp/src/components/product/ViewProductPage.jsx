import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ProductsClient, PriceHistoryClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { ArrowLeft, Pencil, Trash2, History } from 'lucide-react';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

export function ViewProductPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [product, setProduct] = useState(null);
  const [priceHistory, setPriceHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const productsClient = new ProductsClient(null, httpClient);
    const priceHistoryClient = new PriceHistoryClient(null, httpClient);

    const fetchProduct = async () => {
      try {
        setLoading(true);
        const productDto = await productsClient.productsGET(parseInt(id));
        setProduct(productDto);
        setError('');

        const history = await priceHistoryClient.priceHistory(parseInt(id));
        setPriceHistory(history || []);
      } catch (err) {
        if (err && err.status === 404) {
          setError('Product not found');
        } else {
          setError(err.message || 'Failed to load product');
        }
      } finally {
        setLoading(false);
      }
    };

    fetchProduct();
  }, [id]);

  const handleDelete = async () => {
    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    try {
      const productsClient = new ProductsClient(null, httpClient);
      await productsClient.productsDELETE(parseInt(id));
      navigate('/products');
    } catch (err) {
      setError(err.message || 'Failed to delete product');
    }
  };

  const handleBack = () => {
    navigate('/products');
  };

  if (loading) {
    return (
      <div className="page">
        <p className="muted">Loading product…</p>
      </div>
    );
  }

  if (error || !product) {
    return (
      <div className="page">
        <button className="back-link" onClick={handleBack}>
          <ArrowLeft size={15} strokeWidth={2.2} />
          Back to Products
        </button>
        <div className="alert alert-error">{error || 'Product not found'}</div>
      </div>
    );
  }

  return (
    <div className="page">
      <button className="back-link" onClick={handleBack}>
        <ArrowLeft size={15} strokeWidth={2.2} />
        Back to Products
      </button>

      <div className="page-head">
        <div>
          <p className="eyebrow">Product details</p>
          <h1 className="page-title">{product.name}</h1>
        </div>
        <div className="actions">
          <button onClick={() => navigate(`/product/${id}/edit`)}>
            <Pencil size={15} />
            Edit Product
          </button>
          <button className="btn-outline" onClick={handleDelete}>
            <Trash2 size={15} />
            Delete Product
          </button>
        </div>
      </div>

      <div className="card info-grid">
        <div>
          <div className="info-label">ID</div>
          <div className="info-value">#{product.id}</div>
        </div>
        <div>
          <div className="info-label">Name</div>
          <div className="info-value">{product.name}</div>
        </div>
        <div>
          <div className="info-label">Category</div>
          <div className="info-value">{product.category}</div>
        </div>
        {product.barcode && (
          <div>
            <div className="info-label">Barcode</div>
            <div className="info-value">{product.barcode}</div>
          </div>
        )}
        <div>
          <div className="info-label">Current Price</div>
          <div className="info-value price">${product.currentPrice.toFixed(2)}</div>
        </div>
      </div>

      <div className="section-head">
        <span className="section-icon">
          <History size={15} strokeWidth={2} />
        </span>
        <h2>Price History</h2>
      </div>

      {priceHistory.length === 0 ? (
        <EmptyState icon={History} text="No price changes recorded." />
      ) : (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th>Price</th>
                <th>Recorded Date</th>
              </tr>
            </thead>
            <tbody>
              {priceHistory.map((entry) => (
                <tr key={entry.id}>
                  <td>{entry.id}</td>
                  <td>${entry.price.toFixed(2)}</td>
                  <td>{new Date(entry.recordedDate).toLocaleDateString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
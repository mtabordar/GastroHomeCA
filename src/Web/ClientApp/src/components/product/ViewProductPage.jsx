import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ProductsClient, PriceHistoryClient, ProductDto } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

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
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Product...</h1>
      </div>
    );
  }

  if (error) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Error</h1>
        <div style={styles.errorMessage}>{error}</div>
      </div>
    );
  }

  if (!product) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Product not found</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <div style={styles.header}>
        <button style={styles.backButton} onClick={handleBack}>
          ← Back to Products
        </button>
        <h1 style={styles.title}>{product.name}</h1>
      </div>

      <div style={styles.card}>
        <div style={styles.cardBody}>
          <p><strong>ID:</strong> {product.id}</p>
          <p><strong>Name:</strong> {product.name}</p>
          <p><strong>Category:</strong> {product.category}</p>
          {product.barcode && (
            <p><strong>Barcode:</strong> {product.barcode}</p>
          )}
          <p><strong>Current Price:</strong> ${product.currentPrice.toFixed(2)}</p>
        </div>

        <div style={styles.historySection}>
          <h2 style={styles.historyTitle}>Price History</h2>
          {priceHistory.length === 0 ? (
            <p style={styles.historyEmpty}>No price changes recorded.</p>
          ) : (
            <table style={styles.historyTable}>
              <thead>
                <tr>
                  <th style={styles.historyTh}>#</th>
                  <th style={styles.historyTh}>Price</th>
                  <th style={styles.historyTh}>Recorded Date</th>
                </tr>
              </thead>
              <tbody>
                {priceHistory.map((entry) => (
                  <tr key={entry.id}>
                    <td style={styles.historyTd}>{entry.id}</td>
                    <td style={styles.historyTd}>${entry.price.toFixed(2)}</td>
                    <td style={styles.historyTd}>
                      {new Date(entry.recordedDate).toLocaleDateString()}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        <div style={styles.cardFooter}>
          <button
            style={styles.editButton}
            onClick={() => navigate(`/product/${id}/edit`)}
          >
            Edit Product
          </button>
          <button
            style={styles.deleteButton}
            onClick={handleDelete}
          >
            Delete Product
          </button>
        </div>
      </div>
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
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: '30px'
  },
  backButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#6c757d',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    transition: 'background-color 0.2s'
  },
  title: {
    margin: 0,
    fontSize: '28px',
    color: 'var(--pico-color)'
  },
  card: {
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '8px',
    padding: '25px',
    backgroundColor: 'var(--pico-card-background-color)',
    boxShadow: '0 2px 4px rgba(0,0,0,0.1)'
  },
  cardBody: {
    fontSize: '16px',
    color: 'var(--pico-muted-color)',
    lineHeight: '1.8'
  },
  historySection: {
    marginTop: '20px',
    paddingTop: '20px',
    borderTop: '1px solid var(--pico-muted-border-color)'
  },
  historyTitle: {
    fontSize: '20px',
    color: 'var(--pico-color)',
    margin: '0 0 12px 0'
  },
  historyEmpty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic'
  },
  historyTable: {
    width: '100%',
    borderCollapse: 'collapse'
  },
  historyTh: {
    textAlign: 'left',
    padding: '8px 12px',
    borderBottom: '2px solid var(--pico-muted-border-color)',
    color: 'var(--pico-color)'
  },
  historyTd: {
    padding: '8px 12px',
    borderBottom: '1px solid var(--pico-muted-border-color)',
    color: 'var(--pico-muted-color)'
  },
  cardFooter: {
    display: 'flex',
    gap: '10px',
    marginTop: '30px',
    justifyContent: 'flex-end'
  },
  editButton: {
    padding: '12px 24px',
    fontSize: '16px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    transition: 'background-color 0.2s'
  },
  deleteButton: {
    padding: '12px 24px',
    fontSize: '16px',
    backgroundColor: '#dc3545',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    transition: 'background-color 0.2s'
  },
  errorMessage: {
    padding: '15px',
    backgroundColor: '#f8d7da',
    color: '#721c24',
    borderRadius: '4px'
  }
};

export default ViewProductPage;

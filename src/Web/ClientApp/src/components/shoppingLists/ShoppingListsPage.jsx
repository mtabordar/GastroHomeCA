import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ShoppingListsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';

const httpClient = createSingletonHttpClient();

export function ShoppingListsPage() {
  const navigate = useNavigate();
  const [lists, setLists] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [name, setName] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');

  const fetchLists = async () => {
    try {
      setLoading(true);
      const client = new ShoppingListsClient(null, httpClient);
      const result = await client.shoppingListsAll();
      setLists(result || []);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load shopping lists');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchLists();
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!name.trim()) {
      setError('Shopping list name is required');
      return;
    }

    setIsSubmitting(true);
    setSuccessMessage('');

    try {
      const client = new ShoppingListsClient(null, httpClient);
      const listId = await client.createShoppingList({ name: name.trim() });

      setSuccessMessage('Shopping list created!');
      setName('');
      setError('');
      navigate(`/shopping-lists/${listId}`);
    } catch (err) {
      setError(err.message || 'Failed to create shopping list');
    } finally {
      setIsSubmitting(false);
    }
  };

  if (loading) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Shopping Lists...</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Shopping Lists</h1>

      {error && <div style={styles.errorMessage}>{error}</div>}
      {successMessage && <div style={styles.successMessage}>{successMessage}</div>}

      <form style={styles.form} onSubmit={handleSubmit}>
        <div style={styles.field}>
          <label htmlFor="listName">List Name *</label>
          <input
            id="listName"
            type="text"
            placeholder="e.g. Weekly groceries"
            value={name}
            onChange={(e) => setName(e.target.value)}
          />
        </div>
        <button type="submit" style={styles.createButton} disabled={isSubmitting}>
          {isSubmitting ? 'Creating...' : 'Create List'}
        </button>
      </form>

      {lists.length === 0 ? (
        <p style={styles.empty}>No shopping lists yet.</p>
      ) : (
        <div style={styles.list}>
          {lists.map((list) => (
            <div
              key={list.id}
              style={styles.card}
              onClick={() => navigate(`/shopping-lists/${list.id}`)}
            >
              <div style={styles.cardHeader}>
                <h3 style={styles.cardTitle}>{list.name}</h3>
                <span style={styles.cardProgress}>{list.purchasedCount}/{list.itemCount} purchased</span>
              </div>
              <p style={styles.cardMeta}>
                {new Date(list.createdDate).toLocaleDateString()} · {list.itemCount} item(s)
              </p>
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
  cardProgress: {
    fontSize: '14px',
    color: '#28a745'
  },
  cardMeta: {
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

export default ShoppingListsPage;
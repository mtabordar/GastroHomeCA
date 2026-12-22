import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { ShoppingListsClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { ClipboardList } from 'lucide-react';
import { EmptyState } from '../ui';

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
      <div className="page">
        <p className="muted">Loading shopping lists…</p>
      </div>
    );
  }

  return (
    <div className="page">
      <p className="eyebrow">Grocery workspace</p>
      <h1 className="page-title">Shopping Lists</h1>
      <p className="page-sub">Plan your runs before you go and tick items off as you buy.</p>

      {error && <div className="alert alert-error">{error}</div>}
      {successMessage && <div className="alert alert-success">{successMessage}</div>}

      <form className="card form-inline" onSubmit={handleSubmit}>
        <div className="field grow">
          <label htmlFor="listName">List Name</label>
          <input
            id="listName"
            type="text"
            placeholder="e.g. Weekly groceries"
            value={name}
            onChange={(e) => setName(e.target.value)}
          />
        </div>
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Creating…' : 'Create List'}
        </button>
      </form>

      <div className="list-head">
        <h2>All lists</h2>
      </div>

      {lists.length === 0 ? (
        <EmptyState icon={ClipboardList} text="No shopping lists yet." />
      ) : (
        <div className="grid">
          {lists.map((list) => (
            <article
              className="card card-click"
              key={list.id}
              onClick={() => navigate(`/shopping-lists/${list.id}`)}
            >
              <div className="pc-top">
                <span className="tile tile-default">
                  <ClipboardList size={18} strokeWidth={2} />
                </span>
                <div>
                  <div className="pc-name">{list.name}</div>
                  <span className="badge badge-under">
                    {list.purchasedCount}/{list.itemCount} purchased
                  </span>
                </div>
              </div>
              <p className="pc-meta">
                {new Date(list.createdDate).toLocaleDateString()} · {list.itemCount} items
              </p>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
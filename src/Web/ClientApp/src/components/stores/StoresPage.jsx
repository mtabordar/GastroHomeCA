import React, { useState, useEffect } from 'react';
import { Store, Plus } from 'lucide-react';
import { StoresClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage } from '../product/problemDetails';
import { EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

export function StoresPage() {
  const [stores, setStores] = useState([]);
  const [newName, setNewName] = useState('');
  const [editingId, setEditingId] = useState(null);
  const [editingName, setEditingName] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  const fetchStores = async () => {
    try {
      setLoading(true);
      const client = new StoresClient(null, httpClient);
      const result = await client.storesAll();
      setStores(result || []);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load stores');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchStores();
  }, []);

  const handleCreate = async (e) => {
    e.preventDefault();

    const name = newName.trim();
    if (!name) {
      setError('Store name is required');
      return;
    }

    try {
      const client = new StoresClient(null, httpClient);
      await client.createStore({ name });
      setNewName('');
      setSuccessMessage('Store created!');
      setError('');
      fetchStores();
    } catch (err) {
      setSuccessMessage('');
      setError(extractApiErrorMessage(err, 'Failed to create store'));
    }
  };

  const handleUpdate = async (e) => {
    e.preventDefault();

    const name = editingName.trim();
    if (!name) {
      setError('Store name is required');
      return;
    }

    try {
      const client = new StoresClient(null, httpClient);
      await client.updateStore(editingId, { id: editingId, name });
      setEditingId(null);
      setEditingName('');
      setSuccessMessage('Store updated!');
      setError('');
      fetchStores();
    } catch (err) {
      setSuccessMessage('');
      setError(extractApiErrorMessage(err, 'Failed to update store'));
    }
  };

  const handleDelete = async (store) => {
    if (!confirm(`Delete store "${store.name}"?`)) return;

    try {
      const client = new StoresClient(null, httpClient);
      await client.deleteStore(store.id);
      setSuccessMessage('Store deleted!');
      setError('');
      fetchStores();
    } catch (err) {
      setSuccessMessage('');
      let problemData = null;
      if (err && typeof err.response === 'string') {
        try {
          problemData = JSON.parse(err.response);
        } catch {
          problemData = null;
        }
      }
      setError(extractApiErrorMessage(problemData, err.message || 'Failed to delete store'));
    }
  };

  const startEdit = (store) => {
    setEditingId(store.id);
    setEditingName(store.name);
    setSuccessMessage('');
    setError('');
  };

  const cancelEdit = () => {
    setEditingId(null);
    setEditingName('');
  };

  return (
    <div className="page">
      <p className="eyebrow">
        <Store size={13} />
        Catalog
      </p>
      <h1 className="page-title">Store Management</h1>
      <p className="page-sub">Manage the stores where you shop and link them to your trips.</p>

      {successMessage && <div className="alert alert-success">{successMessage}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <form className="card form-card" onSubmit={handleCreate}>
        <div className="form-inline">
          <label className="field grow">
            Store name
            <input
              type="text"
              placeholder="e.g. Central Market, Corner Store…"
              value={newName}
              onChange={(e) => setNewName(e.target.value)}
            />
          </label>
          <button type="submit" className="btn-outline">
            <Plus size={15} />
            Create
          </button>
        </div>
      </form>

      <div className="list-head">
        <h2>Stores</h2>
        {stores.length > 0 && <span className="count-pill">{stores.length}</span>}
      </div>

      {loading ? (
        <p className="muted">Loading…</p>
      ) : stores.length === 0 ? (
        <EmptyState icon={Store} text="No stores yet. Create your first store!" />
      ) : (
        <div className="grid">
          {stores.map((store) => (
            <article className="card" key={store.id}>
              {editingId === store.id ? (
                <form className="form-inline" onSubmit={handleUpdate}>
                  <label className="field grow">
                    Rename
                    <input
                      type="text"
                      value={editingName}
                      onChange={(e) => setEditingName(e.target.value)}
                      autoFocus
                    />
                  </label>
                  <button type="submit" className="btn-outline">Save</button>
                  <button type="button" className="btn-outline" onClick={cancelEdit}>
                    Cancel
                  </button>
                </form>
              ) : (
                <>
                  <div className="pc-top">
                    <span className="pc-name">
                      <span className="tile tile-default">
                        <Store size={16} strokeWidth={2} />
                      </span>
                      {store.name}
                    </span>
                  </div>
                  <div className="pc-actions">
                    <button type="button" className="card-link" onClick={() => startEdit(store)}>
                      Edit
                    </button>
                    <button
                      type="button"
                      className="card-link danger"
                      onClick={() => handleDelete(store)}
                    >
                      Delete
                    </button>
                  </div>
                </>
              )}
            </article>
          ))}
        </div>
      )}
    </div>
  );
}

export default StoresPage;
import React, { useState, useEffect } from 'react';
import { Tags, Plus } from 'lucide-react';
import { CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage } from '../product/problemDetails';
import { CategoryTile, EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();

export function CategoriesPage() {
  const [categories, setCategories] = useState([]);
  const [newName, setNewName] = useState('');
  const [editingId, setEditingId] = useState(null);
  const [editingName, setEditingName] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  const fetchCategories = async () => {
    try {
      setLoading(true);
      const client = new CategoriesClient(null, httpClient);
      const result = await client.categoriesAll();
      setCategories(result || []);
      setError('');
    } catch (err) {
      setError(err.message || 'Failed to load categories');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchCategories();
  }, []);

  const handleCreate = async (e) => {
    e.preventDefault();

    const name = newName.trim();
    if (!name) {
      setError('Category name is required');
      return;
    }

    try {
      const client = new CategoriesClient(null, httpClient);
      await client.createCategory({ name });
      setNewName('');
      setSuccessMessage('Category created!');
      setError('');
      fetchCategories();
    } catch (err) {
      setSuccessMessage('');
      setError(extractApiErrorMessage(err, 'Failed to create category'));
    }
  };

  const handleUpdate = async (e) => {
    e.preventDefault();

    const name = editingName.trim();
    if (!name) {
      setError('Category name is required');
      return;
    }

    try {
      const client = new CategoriesClient(null, httpClient);
      await client.updateCategory(editingId, { id: editingId, name });
      setEditingId(null);
      setEditingName('');
      setSuccessMessage('Category updated!');
      setError('');
      fetchCategories();
    } catch (err) {
      setSuccessMessage('');
      setError(extractApiErrorMessage(err, 'Failed to update category'));
    }
  };

  const handleDelete = async (category) => {
    if (!confirm(`Delete category "${category.name}"?`)) return;

    try {
      const client = new CategoriesClient(null, httpClient);
      await client.deleteCategory(category.id);
      setSuccessMessage('Category deleted!');
      setError('');
      fetchCategories();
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
      setError(extractApiErrorMessage(problemData, err.message || 'Failed to delete category'));
    }
  };

  const startEdit = (category) => {
    setEditingId(category.id);
    setEditingName(category.name);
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
        <Tags size={13} />
        Catalog
      </p>
      <h1 className="page-title">Category Management</h1>
      <p className="page-sub">Organize products into categories for filtering and reporting.</p>

      {successMessage && <div className="alert alert-success">{successMessage}</div>}
      {error && <div className="alert alert-error">{error}</div>}

      <form className="card form-card" onSubmit={handleCreate}>
        <div className="form-inline">
          <label className="field grow">
            Category name
            <input
              type="text"
              placeholder="e.g. Dairy, Produce…"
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
        <h2>Categories</h2>
        {categories.length > 0 && <span className="count-pill">{categories.length}</span>}
      </div>

      {loading ? (
        <p className="muted">Loading…</p>
      ) : categories.length === 0 ? (
        <EmptyState icon={Tags} text="No categories yet. Create your first category!" />
      ) : (
        <div className="grid">
          {categories.map((category) => (
            <article className="card" key={category.id}>
              {editingId === category.id ? (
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
                      <CategoryTile category={category.name} size={16} />
                      {category.name}
                    </span>
                  </div>
                  <div className="pc-actions">
                    <button type="button" className="card-link" onClick={() => startEdit(category)}>
                      Edit
                    </button>
                    <button
                      type="button"
                      className="card-link danger"
                      onClick={() => handleDelete(category)}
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

export default CategoriesPage;
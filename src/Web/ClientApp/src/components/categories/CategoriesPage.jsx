import React, { useState, useEffect } from 'react';
import { CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage } from '../product/problemDetails';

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

  if (loading) {
    return (
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Categories...</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Category Management</h1>

      {successMessage && (
        <div style={styles.successMessage}>{successMessage}</div>
      )}

      {error && (
        <div style={styles.errorMessage}>{error}</div>
      )}

      <form style={styles.form} onSubmit={handleCreate}>
        <div style={styles.field}>
          <label htmlFor="newCategory">Category Name *</label>
          <input
            id="newCategory"
            type="text"
            placeholder="Enter category name"
            value={newName}
            onChange={(e) => setNewName(e.target.value)}
          />
        </div>
        <button type="submit" style={styles.createButton}>
          Create Category
        </button>
      </form>

      {categories.length === 0 ? (
        <p style={styles.empty}>No categories yet. Create your first category!</p>
      ) : (
        <div style={styles.list}>
          {categories.map((category) => (
            <div key={category.id} style={styles.card}>
              {editingId === category.id ? (
                <form style={styles.editForm} onSubmit={handleUpdate}>
                  <input
                    style={styles.editInput}
                    type="text"
                    value={editingName}
                    onChange={(e) => setEditingName(e.target.value)}
                    autoFocus
                  />
                  <button type="submit" style={styles.saveButton}>Save</button>
                  <button type="button" style={styles.cancelButton} onClick={cancelEdit}>Cancel</button>
                </form>
              ) : (
                <>
                  <div style={styles.cardHeader}>
                    <span style={styles.cardTitle}>{category.name}</span>
                    <div style={styles.buttonGroup}>
                      <button style={styles.editButton} onClick={() => startEdit(category)}>Edit</button>
                      <button style={styles.deleteButton} onClick={() => handleDelete(category)}>Delete</button>
                    </div>
                  </div>
                  <p style={styles.cardMeta}>ID: {category.id}</p>
                </>
              )}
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
    color: 'var(--pico-muted-color)',
    flex: 1
  },
  createButton: {
    padding: '10px 20px',
    fontSize: '16px',
    backgroundColor: '#28a745',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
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
  cardMeta: {
    margin: '6px 0 0 0',
    fontSize: '13px',
    color: 'var(--pico-muted-color)'
  },
  buttonGroup: {
    display: 'flex',
    gap: '8px'
  },
  editForm: {
    display: 'flex',
    gap: '8px',
    alignItems: 'center'
  },
  editInput: {
    flex: 1,
    padding: '8px 12px',
    fontSize: '15px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '4px'
  },
  saveButton: {
    padding: '8px 16px',
    fontSize: '14px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  editButton: {
    padding: '8px 16px',
    fontSize: '14px',
    backgroundColor: '#ffc107',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  cancelButton: {
    padding: '8px 16px',
    fontSize: '14px',
    backgroundColor: '#6c757d',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  deleteButton: {
    padding: '8px 16px',
    fontSize: '14px',
    backgroundColor: '#dc3545',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer'
  },
  empty: {
    color: 'var(--pico-muted-color)',
    fontStyle: 'italic'
  },
  successMessage: {
    padding: '12px',
    marginBottom: '16px',
    backgroundColor: '#d4edda',
    color: '#155724',
    borderRadius: '4px'
  },
  errorMessage: {
    padding: '12px',
    marginBottom: '16px',
    backgroundColor: '#f8d7da',
    color: '#721c24',
    borderRadius: '4px'
  }
};

export default CategoriesPage;
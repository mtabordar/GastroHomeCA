import React, { useState, useEffect, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { ProductsClient, CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { Eye, Pencil, Trash2, Search, Plus, Leaf, Barcode } from 'lucide-react';
import { CategoryTile, HeroIllustration, EmptyState } from '../ui';

const httpClient = createSingletonHttpClient();
const productsClient = new ProductsClient(null, httpClient);

export function ProductListPage() {
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [query, setQuery] = useState('');
  const [category, setCategory] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    const fetchProducts = async () => {
      try {
        setLoading(true);
        const result = await productsClient.productsAll();
        setProducts(result || []);
        setError('');
      } catch (err) {
        setError(err.message || 'Failed to load products');
      } finally {
        setLoading(false);
      }
    };

    const fetchCategories = async () => {
      try {
        const client = new CategoriesClient(null, httpClient);
        const result = await client.categoriesAll();
        setCategories(result || []);
      } catch {
        setCategories([]);
      }
    };

    fetchProducts();
    fetchCategories();
  }, []);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    return products.filter((p) => {
      if (category && p.category !== category) return false;
      if (q && !p.name.toLowerCase().includes(q)) return false;
      return true;
    });
  }, [products, query, category]);

  const handleViewProduct = (productId) => navigate(`/product/${productId}`);
  const handleEditProduct = (productId) => navigate(`/product/${productId}/edit`);

  const handleDeleteProduct = async (productId) => {
    if (!confirm('Are you sure you want to delete this product?')) return;
    try {
      await productsClient.productsDELETE(productId);
      setProducts(products.filter((p) => p.id !== productId));
    } catch (err) {
      setError(err.message || 'Failed to delete product');
    }
  };

  const handleCreateNew = () => navigate('/product');

  if (loading) {
    return (
      <div className="page">
        <p className="muted">Loading products…</p>
      </div>
    );
  }

  return (
    <div className="page">
      <section className="hero">
        <div className="hero-inner">
          <div className="hero-copy">
            <span className="pill">
              <Leaf size={13} strokeWidth={2.2} />
              Your grocery workspace
            </span>
            <h1 className="hero-title">Product Management</h1>
            <p className="hero-sub">
              Keep your grocery essentials organized, track prices, and see what's in your
              pantry at a glance.
            </p>
            <button onClick={handleCreateNew}>
              <Plus size={16} strokeWidth={2.4} />
              Create New Product
            </button>
          </div>
          <div className="hero-art">
            <HeroIllustration />
          </div>
        </div>
      </section>

      {error && <div className="alert alert-error">{error}</div>}

      <div className="list-head">
        <div>
          <h2>
            All products <span className="count-pill">{filtered.length}</span>
          </h2>
          <p className="muted list-sub">Browse and manage the items in your catalog.</p>
        </div>
        <div className="toolbar">
          <div className="search-box">
            <Search size={15} />
            <input
              type="search"
              placeholder="Search products…"
              value={query}
              onChange={(e) => setQuery(e.target.value)}
            />
          </div>
          <select value={category} onChange={(e) => setCategory(e.target.value)}>
            <option value="">All categories</option>
            {categories.map((c) => (
              <option key={c.id} value={c.name}>
                {c.name}
              </option>
            ))}
          </select>
        </div>
      </div>

      {filtered.length === 0 ? (
        <EmptyState text="No products found. Create your first product!" />
      ) : (
        <div className="grid">
          {filtered.map((product) => (
            <article className="card" key={product.id}>
              <div className="pc-top">
                <CategoryTile category={product.category} />
                <div>
                  <div className="pc-name">{product.name}</div>
                  <span className="badge badge-under">{product.category}</span>
                </div>
                <span className="pc-price">${product.currentPrice.toFixed(2)}</span>
              </div>
              <p className="pc-meta">
                <span>ID #{product.id}</span>
                {product.barcode && (
                  <>
                    <span>·</span>
                    <Barcode size={14} />
                    <span>{product.barcode}</span>
                  </>
                )}
              </p>
              <div className="pc-actions">
                <button className="card-link" onClick={() => handleViewProduct(product.id)}>
                  <Eye size={14} />
                  View
                </button>
                <button className="card-link" onClick={() => handleEditProduct(product.id)}>
                  <Pencil size={14} />
                  Edit
                </button>
                <span className="spacer" />
                <button
                  className="card-link danger"
                  onClick={() => handleDeleteProduct(product.id)}
                >
                  <Trash2 size={14} />
                  Delete
                </button>
              </div>
            </article>
          ))}
        </div>
      )}
    </div>
  );
}
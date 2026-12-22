import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ProductsClient, CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage } from './problemDetails';
import { ArrowLeft } from 'lucide-react';

const httpClient = createSingletonHttpClient();

export function EditProductPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    Name: '',
    Category: '',
    Barcode: '',
    CurrentPrice: 0
  });
  const [errors, setErrors] = useState({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');
  const [errorMessage, setErrorMessage] = useState('');
  const [loading, setLoading] = useState(true);
  const [categories, setCategories] = useState([]);

  const requiredFields = ['Name', 'Category'];

  useEffect(() => {
    const fetchCategories = async () => {
      try {
        const client = new CategoriesClient(null, httpClient);
        const result = await client.categoriesAll();
        setCategories(result || []);
      } catch {
        setCategories([]);
      }
    };
    fetchCategories();
  }, []);

  useEffect(() => {
    const fetchProduct = async () => {
      try {
        setLoading(true);
        const productsClient = new ProductsClient(null, httpClient);
        const product = await productsClient.productsGET(parseInt(id));
        setFormData({
          Name: product.name || '',
          Category: product.category || '',
          Barcode: product.barcode || '',
          CurrentPrice: product.currentPrice || 0
        });
        setErrorMessage('');
      } catch (err) {
        if (err && err.status === 404) {
          setErrorMessage('Product not found');
        } else {
          setErrorMessage(err.message || 'Failed to load product');
        }
      } finally {
        setLoading(false);
      }
    };
    fetchProduct();
  }, [id]);

  const validateForm = () => {
    const newErrors = {};

    requiredFields.forEach(field => {
      if (!formData[field] || formData[field].trim() === '') {
        newErrors[field] = `${field} is required`;
      }
    });

    const price = Number(formData.CurrentPrice);
    if (!Number.isFinite(price) || price <= 0) {
      newErrors.CurrentPrice = 'Price must be greater than 0';
    }

    const barcodePattern = /^[0-9\s-]*$/;
    if (formData.Barcode && !barcodePattern.test(formData.Barcode)) {
      newErrors.Barcode = 'Barcode must contain only numbers, spaces, and dashes';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (!validateForm()) {
      return;
    }

    setIsSubmitting(true);

    try {
      const productsClient = new ProductsClient(null, httpClient);
      await productsClient.updateProduct(parseInt(id), {
        id: parseInt(id),
        name: formData.Name,
        category: formData.Category,
        barcode: formData.Barcode || null,
        currentPrice: formData.CurrentPrice
      });

      setSuccessMessage('Product updated successfully!');
      setErrorMessage('');

      setTimeout(() => {
        navigate('/products');
      }, 1500);
    } catch (error) {
      setSuccessMessage('');
      let problemData = null;
      if (error && typeof error.response === 'string') {
        try {
          problemData = JSON.parse(error.response);
        } catch {
          problemData = null;
        }
      }
      setErrorMessage(
        extractApiErrorMessage(problemData, error.message || 'Failed to update product')
      );
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
    if (errors[name]) {
      setErrors(prev => ({ ...prev, [name]: '' }));
    }
  };

  const handleCancel = () => {
    navigate('/products');
  };

  if (loading) {
    return (
      <div className="page page-narrow">
        <p className="muted">Loading product…</p>
      </div>
    );
  }

  return (
    <div className="page page-narrow">
      <button className="back-link" onClick={handleCancel}>
        <ArrowLeft size={15} strokeWidth={2.2} />
        Back to Products
      </button>
      <p className="eyebrow">Product management</p>
      <h1 className="page-title">Edit Product</h1>
      <p className="page-sub">Update the details and price of this grocery item.</p>

      {successMessage && <div className="alert alert-success">{successMessage}</div>}
      {errorMessage && <div className="alert alert-error">{errorMessage}</div>}

      <form className="form-card" onSubmit={handleSubmit}>
        <div>
          <label htmlFor="Name">Name</label>
          <input
            type="text"
            id="Name"
            name="Name"
            value={formData.Name}
            onChange={handleChange}
            placeholder="Enter product name"
            disabled={isSubmitting}
          />
          {errors.Name && <span className="field-hint">{errors.Name}</span>}
        </div>

        <div>
          <label htmlFor="Category">Category</label>
          <select
            id="Category"
            name="Category"
            value={formData.Category}
            onChange={handleChange}
            disabled={isSubmitting}
          >
            <option value="">Select a category…</option>
            {formData.Category && !categories.some((c) => c.name === formData.Category) && (
              <option value={formData.Category}>{formData.Category} (not in list)</option>
            )}
            {categories.map((category) => (
              <option key={category.id} value={category.name}>
                {category.name}
              </option>
            ))}
          </select>
          {categories.length === 0 && (
            <span className="field-hint">
              No categories yet. <a href="/categories">Create one first</a>.
            </span>
          )}
          {errors.Category && <span className="field-hint">{errors.Category}</span>}
        </div>

        <div>
          <label htmlFor="Barcode">
            Barcode <span className="muted">(optional)</span>
          </label>
          <input
            type="text"
            id="Barcode"
            name="Barcode"
            value={formData.Barcode}
            onChange={handleChange}
            placeholder="Enter barcode"
            disabled={isSubmitting}
          />
          {errors.Barcode && <span className="field-hint">{errors.Barcode}</span>}
        </div>

        <div>
          <label htmlFor="CurrentPrice">Current Price ($)</label>
          <input
            type="number"
            id="CurrentPrice"
            name="CurrentPrice"
            value={formData.CurrentPrice}
            onChange={handleChange}
            placeholder="0.00"
            step="0.01"
            disabled={isSubmitting}
          />
          {errors.CurrentPrice && <span className="field-hint">{errors.CurrentPrice}</span>}
        </div>

        <div className="form-actions">
          <button
            type="button"
            className="btn-outline"
            onClick={handleCancel}
            disabled={isSubmitting}
          >
            Cancel
          </button>
          <button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Updating…' : 'Update Product'}
          </button>
        </div>
      </form>
    </div>
  );
}
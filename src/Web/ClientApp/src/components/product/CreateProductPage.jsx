import React, { useState, useEffect } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage, readProblemDetails } from './problemDetails';
import { ArrowLeft } from 'lucide-react';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || import.meta.env.VITE_APP_API_URL || 'http://localhost:5000';
const httpClient = createSingletonHttpClient();

export function CreateProductPage() {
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
  const [categories, setCategories] = useState([]);
  const navigate = useNavigate();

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

  const requiredFields = ['Name', 'Category'];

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
      const response = await fetch(`${API_BASE_URL}/api/Products`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          name: formData.Name,
          category: formData.Category,
          barcode: formData.Barcode || null,
          currentPrice: formData.CurrentPrice
        })
      });

      if (!response.ok) {
        const errorData = await readProblemDetails(response);
        throw new Error(extractApiErrorMessage(errorData, `HTTP error! status: ${response.status}`));
      }

      setSuccessMessage('Product created successfully!');
      setErrorMessage('');

      setTimeout(() => {
        navigate('/products');
      }, 1500);
    } catch (error) {
      setSuccessMessage('');
      setErrorMessage(error.message || 'Failed to create product');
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

  return (
    <div className="page page-narrow">
      <button className="back-link" onClick={handleCancel}>
        <ArrowLeft size={15} strokeWidth={2.2} />
        Back to Products
      </button>
      <p className="eyebrow">Product management</p>
      <h1 className="page-title">Create Product</h1>
      <p className="page-sub">Add a grocery item to your product catalog.</p>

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
            disabled={isSubmitting || categories.length === 0}
          >
            <option value="">
              {categories.length === 0 ? 'No categories available' : 'Select a category…'}
            </option>
            {categories.map((category) => (
              <option key={category.id} value={category.name}>
                {category.name}
              </option>
            ))}
          </select>
          {categories.length === 0 && (
            <span className="field-hint">
              No categories yet. <Link to="/categories">Create one first</Link>.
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
            {isSubmitting ? 'Creating…' : 'Create Product'}
          </button>
        </div>
      </form>
    </div>
  );
}
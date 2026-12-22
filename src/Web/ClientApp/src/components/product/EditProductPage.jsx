import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { ProductsClient, ProductDto, CategoriesClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { extractApiErrorMessage } from './problemDetails';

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
      <div style={styles.container}>
        <h1 style={styles.title}>Loading Product...</h1>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Edit Product</h1>

      {successMessage && (
        <div style={styles.successMessage}>{successMessage}</div>
      )}

      {errorMessage && (
        <div style={styles.errorMessage}>{errorMessage}</div>
      )}

      <form onSubmit={handleSubmit} style={styles.form}>
        <div style={styles.formGroup}>
          <label style={styles.label} htmlFor="Name">
            Product Name *
          </label>
          <input
            style={styles.input}
            type="text"
            id="Name"
            name="Name"
            value={formData.Name}
            onChange={handleChange}
            placeholder="Enter product name"
            disabled={isSubmitting}
          />
          {errors.Name && <span style={styles.errorText}>{errors.Name}</span>}
        </div>

        <div style={styles.formGroup}>
          <label style={styles.label} htmlFor="Category">
            Category *
          </label>
          <select
            style={styles.input}
            id="Category"
            name="Category"
            value={formData.Category}
            onChange={handleChange}
            disabled={isSubmitting}
          >
            <option value="">Select a category...</option>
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
            <span style={styles.errorText}>
              No categories yet. <a href="/categories">Create one first</a>.
            </span>
          )}
          {errors.Category && <span style={styles.errorText}>{errors.Category}</span>}
        </div>

        <div style={styles.formGroup}>
          <label style={styles.label} htmlFor="Barcode">
            Barcode
          </label>
          <input
            style={styles.input}
            type="text"
            id="Barcode"
            name="Barcode"
            value={formData.Barcode}
            onChange={handleChange}
            placeholder="Enter barcode (optional, numbers, spaces, and dashes only)"
            disabled={isSubmitting}
          />
          {errors.Barcode && <span style={styles.errorText}>{errors.Barcode}</span>}
        </div>

        <div style={styles.formGroup}>
          <label style={styles.label} htmlFor="CurrentPrice">
            Current Price ($) *
          </label>
          <input
            style={styles.input}
            type="number"
            id="CurrentPrice"
            name="CurrentPrice"
            value={formData.CurrentPrice}
            onChange={handleChange}
            placeholder="0.00"
            step="0.01"
            disabled={isSubmitting}
          />
          {errors.CurrentPrice && <span style={styles.errorText}>{errors.CurrentPrice}</span>}
        </div>

        <div style={styles.formActions}>
          <button
            type="button"
            style={styles.cancelButton}
            onClick={handleCancel}
            disabled={isSubmitting}
          >
            Cancel
          </button>
          <button
            type="submit"
            style={styles.submitButton}
            disabled={isSubmitting}
          >
            {isSubmitting ? 'Updating...' : 'Update Product'}
          </button>
        </div>
      </form>
    </div>
  );
}

const styles = {
  container: {
    maxWidth: '600px',
    margin: '0 auto',
    padding: '20px'
  },
  title: {
    textAlign: 'center',
    marginBottom: '30px',
    color: 'var(--pico-color)'
  },
  successMessage: {
    padding: '15px',
    backgroundColor: '#d4edda',
    color: '#155724',
    borderRadius: '4px',
    marginBottom: '20px',
    textAlign: 'center'
  },
  errorMessage: {
    padding: '15px',
    backgroundColor: '#f8d7da',
    color: '#721c24',
    borderRadius: '4px',
    marginBottom: '20px',
    textAlign: 'center'
  },
  form: {
    display: 'flex',
    flexDirection: 'column',
    gap: '20px'
  },
  formGroup: {
    display: 'flex',
    flexDirection: 'column',
    gap: '8px'
  },
  label: {
    fontWeight: '600',
    fontSize: '14px',
    color: 'var(--pico-color)'
  },
  input: {
    padding: '12px',
    fontSize: '16px',
    border: '1px solid var(--pico-muted-border-color)',
    borderRadius: '4px',
    transition: 'border-color 0.2s'
  },
  errorText: {
    color: '#dc3545',
    fontSize: '12px'
  },
  formActions: {
    display: 'flex',
    gap: '10px',
    justifyContent: 'flex-end',
    marginTop: '10px'
  },
  cancelButton: {
    padding: '12px 24px',
    fontSize: '16px',
    backgroundColor: '#6c757d',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    transition: 'background-color 0.2s'
  },
  submitButton: {
    padding: '12px 24px',
    fontSize: '16px',
    backgroundColor: '#007bff',
    color: 'white',
    border: 'none',
    borderRadius: '4px',
    cursor: 'pointer',
    transition: 'background-color 0.2s'
  }
};

export default EditProductPage;

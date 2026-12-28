import React, { useState, useEffect } from 'react';
import Tesseract from 'tesseract.js';
import { ReceiptText } from 'lucide-react';
import { StoresClient } from '../../web-api-client';
import { createSingletonHttpClient } from '../../api-http-client';
import { parseReceiptText } from './receiptParser';

const httpClient = createSingletonHttpClient();

export function ImportReceiptCard({ onTripCreated }) {
  const [file, setFile] = useState(null);
  const [items, setItems] = useState([]);
  const [stores, setStores] = useState([]);
  const [storeId, setStoreId] = useState('');
  const [status, setStatus] = useState('');
  const [error, setError] = useState('');
  const [isScanning, setIsScanning] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);

  useEffect(() => {
    const fetchStores = async () => {
      try {
        const storesClient = new StoresClient(null, httpClient);
        const result = await storesClient.storesAll();
        setStores(result || []);
      } catch {
        setStores([]);
      }
    };
    fetchStores();
  }, []);

  const handleScan = async () => {
    if (!file) {
      setError('Please choose a receipt image first');
      return;
    }

    setIsScanning(true);
    setError('');
    setItems([]);
    setStatus('Reading receipt…');

    try {
      const { data } = await Tesseract.recognize(file, 'eng');
      const parsed = parseReceiptText(data.text || '');

      if (parsed.length === 0) {
        setError('No product lines with prices could be read from the image.');
        setStatus('');
      } else {
        setStatus('');
        setItems(parsed);
      }
    } catch (err) {
      setError(err.message || 'Failed to read the receipt image');
      setStatus('');
    } finally {
      setIsScanning(false);
    }
  };

  const updateItem = (index, patch) => {
    setItems((prev) => prev.map((item, i) => (i === index ? { ...item, ...patch } : item)));
  };

  const removeItem = (index) => {
    setItems((prev) => prev.filter((_, i) => i !== index));
  };

  const handleSubmit = async () => {
    if (items.length === 0) {
      setError('Nothing to submit — scan a receipt first');
      return;
    }

    setIsSubmitting(true);
    setError('');

    try {
      const response = await httpClient.fetch('/api/ShoppingTrips/from-receipt', {
        method: 'POST',
        body: JSON.stringify({
          items: items.map((item) => ({
            name: item.name,
            quantity: parseInt(item.quantity, 10) || 1,
            pricePaid: parseFloat(item.price) || 0
          })),
          storeId: storeId ? parseInt(storeId) : null
        })
      });

      if (!response.ok) {
        const text = await response.text();
        throw new Error(text || 'Failed to create trip from receipt');
      }

      const result = await response.json();

      setFile(null);
      setItems([]);
      setStoreId('');

      if (result.skippedItems?.length > 0) {
        setError(
          `Ignored ${result.skippedItems.length} line(s) with no matching product: ${result.skippedItems.join(', ')}`
        );
      }

      onTripCreated(result.tripId);
    } catch (err) {
      setError(err.message || 'Failed to create trip from receipt');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div className="card">
      <div className="section-head">
        <span className="section-icon">
          <ReceiptText size={15} strokeWidth={2} />
        </span>
        <h2>Import from receipt</h2>
      </div>
      <p className="pc-meta">
        Upload a receipt photo, review the products found, and a new trip is created with the
        matching ones. Lines with no known product are ignored.
      </p>

      <div className="form-inline">
        <div className="field grow">
          <label htmlFor="receiptFile">Receipt image</label>
          <input
            id="receiptFile"
            type="file"
            accept="image/*"
            onChange={(e) => setFile(e.target.files[0] || null)}
          />
        </div>
        <div className="field">
          <label htmlFor="receiptStore">
            Store <span className="muted">(optional)</span>
          </label>
          <select
            id="receiptStore"
            value={storeId}
            onChange={(e) => setStoreId(e.target.value)}
          >
            <option value="">No store</option>
            {stores.map((store) => (
              <option key={store.id} value={store.id}>
                {store.name}
              </option>
            ))}
          </select>
        </div>
        <button type="button" onClick={handleScan} disabled={isScanning || !file}>
          {isScanning ? 'Reading…' : 'Scan Receipt'}
        </button>
      </div>

      {status && <p className="muted">{status}</p>}
      {error && <div className="alert alert-error">{error}</div>}

      {items.length > 0 && (
        <>
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Product</th>
                  <th>Quantity</th>
                  <th>Price</th>
                  <th aria-label="Remove" />
                </tr>
              </thead>
              <tbody>
                {items.map((item, index) => (
                  <tr key={`${item.name}-${index}`}>
                    <td>
                      <input
                        type="text"
                        value={item.name}
                        onChange={(e) => updateItem(index, { name: e.target.value })}
                      />
                    </td>
                    <td>
                      <input
                        type="number"
                        min="1"
                        style={{ width: 70 }}
                        value={item.quantity}
                        onChange={(e) => updateItem(index, { quantity: e.target.value })}
                      />
                    </td>
                    <td>
                      <input
                        type="number"
                        min="0"
                        step="0.01"
                        style={{ width: 90 }}
                        value={item.price}
                        onChange={(e) => updateItem(index, { price: e.target.value })}
                      />
                    </td>
                    <td>
                      <button
                        type="button"
                        className="secondary"
                        onClick={() => removeItem(index)}
                      >
                        Remove
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
          <button type="button" onClick={handleSubmit} disabled={isSubmitting}>
            {isSubmitting ? 'Creating…' : 'Create Trip from Receipt'}
          </button>
        </>
      )}
    </div>
  );
}
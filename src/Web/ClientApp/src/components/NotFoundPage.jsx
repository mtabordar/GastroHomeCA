import { Link } from 'react-router-dom';
import { ArrowLeft, MapPinOff } from 'lucide-react';

export function NotFoundPage() {
  return (
    <div className="page center">
      <span className="section-icon">
        <MapPinOff size={20} strokeWidth={2} />
      </span>
      <h1 className="page-title">Page not found</h1>
      <p className="page-sub">The page you are looking for does not exist.</p>
      <Link to="/products" className="back-link">
        <ArrowLeft size={14} />
        Back to Products
      </Link>
    </div>
  );
}

export default NotFoundPage;
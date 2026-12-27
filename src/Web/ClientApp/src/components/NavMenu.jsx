import { Link } from 'react-router-dom';
import {
  ShoppingBasket,
  Home,
  Plus,
  Package,
  ShoppingBag,
  History,
  Sparkles,
  ListChecks,
  ClipboardList,
  Store,
} from 'lucide-react';
import { ThemeToggle } from './ThemeToggle';

const links = [
  { to: '/', label: 'Home', icon: Home, match: (p) => p === '/' },
  {
    to: '/product',
    label: 'Create',
    icon: Plus,
    match: (p) => p.startsWith('/product') && !p.startsWith('/products') && !/^\/product\/\d+/.test(p),
  },
  {
    to: '/products',
    label: 'Products',
    icon: Package,
    match: (p) => p.startsWith('/products') || /^\/product\/\d+/.test(p),
  },
  { to: '/categories', label: 'Categories', icon: ListChecks, match: (p) => p.startsWith('/categories') },
  { to: '/stores', label: 'Stores', icon: Store, match: (p) => p.startsWith('/stores') },
  { to: '/shopping-lists', label: 'Lists', icon: ClipboardList, match: (p) => p.startsWith('/shopping-lists') },
  { to: '/trips', label: 'Trips', icon: ShoppingBag, match: (p) => p.startsWith('/trips') },
  { to: '/purchase-history', label: 'History', icon: History, match: (p) => p.startsWith('/purchase-history') },
  { to: '/recommendations', label: 'Recommendations', icon: Sparkles, match: (p) => p.startsWith('/recommendations') },
];

export function NavMenu({ pathname }) {
  return (
    <header className="app-header">
      <div className="header-inner">
        <Link to="/" className="brand">
          <span className="brand-logo">
            <ShoppingBasket size={20} strokeWidth={2.2} />
          </span>
          <span className="brand-name">
            GastroHome<span className="brand-accent">CA</span>
          </span>
        </Link>
        <nav className="nav-links">
          {links.map(({ to, label, icon: Icon, match }) => (
            <Link key={to} to={to} className={`nav-link${match(pathname) ? ' active' : ''}`}>
              <Icon size={16} strokeWidth={2} />
              {label}
            </Link>
          ))}
        </nav>
        <ThemeToggle />
      </div>
    </header>
  );
}
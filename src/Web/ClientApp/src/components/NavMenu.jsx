import { Link } from 'react-router-dom';
import { ThemeToggle } from './ThemeToggle';

export function NavMenu() {
  return (
    <header>
      <nav>
        <ul>
          <li><Link to="/">GastroHomeCA</Link></li>
        </ul>
        <ul>
          <li><Link to="/">Home</Link></li>
          <li><Link to="/product">Create</Link></li>
          <li><Link to="/products">Products</Link></li>
          <li><Link to="/categories">Categories</Link></li>
          <li><Link to="/shopping-lists">Lists</Link></li>
          <li><Link to="/trips">Trips</Link></li>
          <li><Link to="/purchase-history">History</Link></li>
          <li><Link to="/recommendations">Recommendations</Link></li>
        </ul>
        <ul>
          <li><ThemeToggle /></li>
        </ul>
      </nav>
    </header>
  );
}


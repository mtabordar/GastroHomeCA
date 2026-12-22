import { Link } from 'react-router-dom';

export function NotFoundPage() {
  return (
    <div style={styles.container}>
      <h1 style={styles.title}>Page not found</h1>
      <p style={styles.message}>
        The page you are looking for does not exist.
      </p>
      <Link to="/products">Back to Products</Link>
    </div>
  );
}

const styles = {
  container: {
    maxWidth: '600px',
    margin: '0 auto',
    padding: '20px',
    textAlign: 'center'
  },
  title: {
    marginBottom: '12px'
  },
  message: {
    color: 'var(--pico-muted-color)',
    marginBottom: '20px'
  }
};

export default NotFoundPage;
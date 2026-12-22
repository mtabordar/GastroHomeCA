import { useLocation } from 'react-router-dom';
import { NavMenu } from './NavMenu';
import { Footer } from './Footer';

export function Layout({ children }) {
  const { pathname } = useLocation();
  return (
    <>
      <NavMenu pathname={pathname} />
      <main>{children}</main>
      <Footer />
    </>
  );
}
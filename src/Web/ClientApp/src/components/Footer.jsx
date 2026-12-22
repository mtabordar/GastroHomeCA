import { Leaf } from 'lucide-react';

export function Footer() {
  return (
    <footer className="app-footer">
      <div className="footer-inner">
        <span className="footer-brand">
          <Leaf size={16} strokeWidth={2} />
          GastroHomeCA
        </span>
        <span>Sample workspace · Changes last until you refresh</span>
      </div>
    </footer>
  );
}
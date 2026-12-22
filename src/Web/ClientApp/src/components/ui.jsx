import { Milk, Leaf, Wheat, Package } from 'lucide-react';

const categoryTiles = [
  { match: /dairy/i, icon: Milk, cls: 'tile-dairy' },
  { match: /produce|veg/i, icon: Leaf, cls: 'tile-produce' },
  { match: /bakery|bread/i, icon: Wheat, cls: 'tile-bakery' },
  { match: /pantry|oil/i, icon: Package, cls: 'tile-pantry' },
];

export function CategoryTile({ category, size = 18 }) {
  const entry = categoryTiles.find((t) => t.match.test(category || ''));
  const Icon = entry ? entry.icon : Package;
  const cls = entry ? entry.cls : 'tile-default';
  return (
    <span className={`tile ${cls}`}>
      <Icon size={size} strokeWidth={2} />
    </span>
  );
}

export function EmptyState({ icon: Icon = Package, text }) {
  return (
    <div className="empty">
      <span className="section-icon">
        <Icon size={16} strokeWidth={2} />
      </span>
      {text}
    </div>
  );
}

export function HeroIllustration() {
  return (
    <svg viewBox="0 0 220 190" role="img" aria-label="Grocery bag with fresh food">
      <g stroke="#8a8f85" strokeWidth="1.5" strokeLinecap="round">
        <path d="M38 26v10M33 31h10M178 40v8M174 44h8M150 14v8M146 18h8" />
      </g>
      <path
        d="M96 40c-10-14 2-26 10-16 4-12 18-10 16 2 10-4 16 8 6 14z"
        fill="#3f7a4d"
      />
      <path d="M104 44c-2-16 6-24 10-24s10 8 8 24" fill="none" stroke="#2c5a38" strokeWidth="2" />
      <rect x="70" y="52" width="26" height="34" rx="3" fill="#cfd8e8" />
      <rect x="70" y="52" width="26" height="10" rx="3" fill="#aebadb" />
      <rect x="52" y="60" width="16" height="30" rx="3" fill="#d9b98a" transform="rotate(-14 60 75)" />
      <path d="M50 66l10 4M48 76l10 4M46 86l10 4" stroke="#b98d55" strokeWidth="2" strokeLinecap="round" />
      <path d="M60 96h108l-10 84H70z" fill="#d9a066" />
      <path d="M60 96h108l-4 16H64z" fill="#c98d52" />
      <circle cx="114" cy="136" r="20" fill="none" stroke="#8a6a3f" strokeWidth="2" strokeDasharray="4 5" />
      <path d="M106 136c4-8 12-8 16 0-4 8-12 8-16 0z" fill="#3f7a4d" />
      <circle cx="42" cy="140" r="14" fill="#d84b3e" />
      <path d="M42 126l-4 6M42 126l4 6M42 124v6" stroke="#3f7a4d" strokeWidth="2" strokeLinecap="round" />
      <ellipse cx="70" cy="158" rx="12" ry="15" fill="#7ba65a" />
      <ellipse cx="70" cy="158" rx="7" ry="9" fill="#e8e3c9" />
      <circle cx="70" cy="160" r="4.5" fill="#8a5a33" />
      <path d="M170 150c8-2 14 4 12 12-8 2-14-4-12-12z" fill="#3f7a4d" />
    </svg>
  );
}
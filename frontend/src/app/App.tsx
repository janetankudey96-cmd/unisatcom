import { useState } from 'react';
import { Activity, ClipboardList, LayoutDashboard, Menu, ShieldCheck, X } from 'lucide-react';
import './app.css';

const sections = [
  { id: 'dashboard', label: 'Dashboard', icon: LayoutDashboard },
  { id: 'partners', label: 'Partner management', icon: ShieldCheck },
  { id: 'repairs', label: 'Repair management', icon: ClipboardList },
  { id: 'reports', label: 'Reports', icon: Activity },
  { id: 'account', label: 'Account & security', icon: ShieldCheck },
] as const;

type SectionId = (typeof sections)[number]['id'];

export default function App() {
  const [active, setActive] = useState<SectionId>('dashboard');
  const [menuOpen, setMenuOpen] = useState(false);
  const current = sections.find((section) => section.id === active) ?? sections[0];

  return (
    <div className="portal-shell">
      <a className="skip-link" href="#main-content">Skip to content</a>
      <aside className={`sidebar${menuOpen ? ' sidebar-open' : ''}`} aria-label="Portal navigation">
        <div className="brand-lockup">
          <div className="brand-mark" aria-hidden="true">U</div>
          <div><strong>UNISATCOM</strong><span>Retailer Network</span></div>
          <button className="icon-button close-menu" type="button" aria-label="Close navigation" onClick={() => setMenuOpen(false)}><X size={19} /></button>
        </div>
        <div className="environment-label">FOUNDATION PREVIEW</div>
        <nav className="nav-list">
          {sections.map(({ id, label, icon: Icon }) => (
            <button key={id} className={`nav-item${active === id ? ' nav-item-active' : ''}`} type="button" aria-current={active === id ? 'page' : undefined} onClick={() => { setActive(id); setMenuOpen(false); }}>
              <Icon size={18} aria-hidden="true" /> <span>{label}</span>
            </button>
          ))}
        </nav>
        <p className="sidebar-foot">Business workflows are disabled in this technical foundation.</p>
      </aside>
      {menuOpen && <button className="mobile-overlay" aria-label="Close navigation overlay" type="button" onClick={() => setMenuOpen(false)} />}
      <section className="portal-main">
        <header className="topbar">
          <button className="icon-button open-menu" type="button" aria-label="Open navigation" aria-expanded={menuOpen} onClick={() => setMenuOpen(true)}><Menu size={21} /></button>
          <div className="topbar-title">Partner workspace</div>
          <span className="mode-pill"><span /> Development placeholder</span>
        </header>
        <main id="main-content" className="content" tabIndex={-1}>
          <div className="page-heading"><div><p className="eyebrow">UNISATCOM · FOUNDATION</p><h1>{current.label}</h1><p className="page-subtitle">Retailer and mobile repair partner portal foundation.</p></div></div>
          <section className="notice-card" aria-labelledby="inactive-title">
            <div className="notice-icon"><ShieldCheck size={22} aria-hidden="true" /></div>
            <div><h2 id="inactive-title">Inactive placeholder</h2><p>This screen is layout-only. Registration, partner records, repairs, reports, authentication, payments and integrations are not enabled.</p></div>
          </section>
          <section className="placeholder-grid" aria-label="Foundation modules">
            {sections.slice(1).map(({ id, label, icon: Icon }) => <article className="module-card" key={id}><span className="module-icon"><Icon size={19} aria-hidden="true" /></span><div><h2>{label}</h2><p>Not implemented</p></div><span className="status-chip">Inactive</span></article>)}
          </section>
          <footer className="page-foot">Separate application · no UNICOMMERCE account, database, order, or inventory connection.</footer>
        </main>
      </section>
    </div>
  );
}

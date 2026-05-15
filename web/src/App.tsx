import { CartButton } from './features/cart/CartButton';
import { CartDrawer } from './features/cart/CartDrawer';
import { CatalogPage } from './features/catalog/CatalogPage';

export default function App() {
  return (
    <div className="min-h-screen">
      <header className="sticky top-0 z-30 border-b border-pinta-200 bg-pinta-50/90 backdrop-blur">
        <div className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div>
            <h1 className="text-3xl font-bold text-pinta-600">Pintacaritas</h1>
            <p className="text-xs text-pinta-900/60">
              Pinturas, eventos y cotizaciones AI para artistas faciales.
            </p>
          </div>
          <CartButton />
        </div>
      </header>

      <main className="mx-auto max-w-6xl px-6 py-8">
        <CatalogPage />
      </main>

      <CartDrawer />
    </div>
  );
}

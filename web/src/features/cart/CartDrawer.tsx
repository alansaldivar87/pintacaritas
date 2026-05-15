import { selectSubtotal, useCart } from './cartStore';
import { formatMoney } from '@/shared/lib/format';

export function CartDrawer() {
  const { lines, isOpen, close, updateQty, remove, clear } = useCart();
  const subtotal = useCart(selectSubtotal);
  const currency = lines[0]?.currency ?? 'MXN';

  return (
    <>
      <div
        onClick={close}
        className={`fixed inset-0 z-40 bg-black/40 transition-opacity ${
          isOpen ? 'opacity-100' : 'pointer-events-none opacity-0'
        }`}
        aria-hidden
      />
      <aside
        role="dialog"
        aria-label="Carrito"
        className={`fixed right-0 top-0 z-50 flex h-full w-full max-w-md flex-col bg-white shadow-2xl transition-transform ${
          isOpen ? 'translate-x-0' : 'translate-x-full'
        }`}
      >
        <header className="flex items-center justify-between border-b p-4">
          <h2 className="text-xl font-bold">Tu carrito</h2>
          <button
            type="button"
            onClick={close}
            className="rounded-full px-2 py-1 text-2xl leading-none text-pinta-900/60 hover:bg-pinta-50"
            aria-label="Cerrar carrito"
          >
            ×
          </button>
        </header>

        <div className="flex-1 overflow-y-auto p-4">
          {lines.length === 0 && (
            <p className="text-center text-pinta-900/60">
              Tu carrito está vacío. ¡Agrega pintura! 🎨
            </p>
          )}
          <ul className="space-y-3">
            {lines.map((l) => (
              <li
                key={l.id}
                className="flex items-center gap-3 rounded-xl bg-pinta-50 p-3"
              >
                <span className="text-3xl" aria-hidden>{l.emoji}</span>
                <div className="flex-1">
                  <p className="font-medium leading-tight">{l.name}</p>
                  <p className="text-xs text-pinta-900/60">
                    {formatMoney(l.price, l.currency)} c/u
                  </p>
                </div>
                <div className="flex items-center gap-1">
                  <button
                    type="button"
                    onClick={() => updateQty(l.id, l.qty - 1)}
                    className="h-7 w-7 rounded-full bg-white text-lg font-bold leading-none shadow hover:bg-pinta-100"
                    aria-label="Disminuir"
                  >
                    −
                  </button>
                  <span className="w-6 text-center font-semibold">{l.qty}</span>
                  <button
                    type="button"
                    onClick={() => updateQty(l.id, l.qty + 1)}
                    className="h-7 w-7 rounded-full bg-white text-lg font-bold leading-none shadow hover:bg-pinta-100"
                    aria-label="Aumentar"
                  >
                    +
                  </button>
                </div>
                <button
                  type="button"
                  onClick={() => remove(l.id)}
                  className="text-xs text-red-600 hover:underline"
                >
                  Quitar
                </button>
              </li>
            ))}
          </ul>
        </div>

        <footer className="border-t bg-pinta-50 p-4">
          <div className="mb-3 flex items-center justify-between text-lg">
            <span className="font-medium">Subtotal</span>
            <span className="font-bold text-pinta-600">
              {formatMoney(subtotal, currency)}
            </span>
          </div>
          <div className="flex gap-2">
            <button
              type="button"
              onClick={clear}
              disabled={lines.length === 0}
              className="flex-1 rounded-full border border-pinta-200 px-4 py-2 text-sm font-medium text-pinta-900 hover:bg-white disabled:opacity-50"
            >
              Vaciar
            </button>
            <button
              type="button"
              disabled={lines.length === 0}
              onClick={() => alert('Checkout con Stripe llega en Sprint 2 🚀')}
              className="flex-2 flex-1 rounded-full bg-pinta-600 px-4 py-2 text-sm font-bold text-white shadow hover:bg-pinta-900 disabled:opacity-50"
            >
              Pagar
            </button>
          </div>
        </footer>
      </aside>
    </>
  );
}

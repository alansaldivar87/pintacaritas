import { selectCount, useCart } from './cartStore';

export function CartButton() {
  const count = useCart(selectCount);
  const open = useCart((s) => s.open);

  return (
    <button
      type="button"
      onClick={open}
      className="relative rounded-full bg-white px-4 py-2 text-sm font-semibold text-pinta-900 shadow-sm transition hover:bg-pinta-100"
      aria-label={`Abrir carrito con ${count} artículos`}
    >
      🛒 Carrito
      {count > 0 && (
        <span className="absolute -right-1 -top-1 flex h-6 w-6 items-center justify-center rounded-full bg-pinta-600 text-xs font-bold text-white shadow">
          {count}
        </span>
      )}
    </button>
  );
}

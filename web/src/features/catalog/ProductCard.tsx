import { useCart } from '../cart/cartStore';
import { formatMoney } from '@/shared/lib/format';
import type { Product } from './types';

type Props = { product: Product };

export function ProductCard({ product }: Props) {
  const add = useCart((s) => s.add);
  const lowStock = product.stock <= 10;

  return (
    <article className="group flex flex-col overflow-hidden rounded-2xl bg-white shadow-sm transition hover:-translate-y-0.5 hover:shadow-lg">
      <div
        className="relative flex h-32 items-center justify-center text-5xl"
        style={{ backgroundColor: product.colorHex }}
      >
        <span aria-hidden>{product.emoji}</span>
        {lowStock && (
          <span className="absolute right-2 top-2 rounded-full bg-white/90 px-2 py-0.5 text-[10px] font-bold uppercase text-red-600">
            Quedan {product.stock}
          </span>
        )}
      </div>
      <div className="flex flex-1 flex-col p-4">
        <h3 className="text-base font-semibold leading-tight">{product.name}</h3>
        <p className="mt-1 line-clamp-2 text-xs text-pinta-900/70">{product.description}</p>
        <div className="mt-3 flex items-center justify-between">
          <span className="text-lg font-bold text-pinta-600">
            {formatMoney(product.price, product.currency)}
          </span>
          <button
            type="button"
            onClick={() =>
              add({
                id: product.id,
                name: product.name,
                price: product.price,
                currency: product.currency,
                emoji: product.emoji,
              })
            }
            className="rounded-full bg-pinta-600 px-3 py-1.5 text-xs font-semibold text-white shadow transition hover:bg-pinta-900 active:scale-95"
          >
            + Carrito
          </button>
        </div>
      </div>
    </article>
  );
}

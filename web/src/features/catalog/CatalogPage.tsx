import { useState } from 'react';
import { ProductCard } from './ProductCard';
import { CategoryFilter } from './CategoryFilter';
import { useCategories, useProducts } from './useProducts';

export function CatalogPage() {
  const [category, setCategory] = useState<string | null>(null);
  const { data: categories } = useCategories();
  const { data, isLoading, error } = useProducts(category ?? undefined);

  return (
    <section>
      <div className="mb-6 flex flex-col gap-3">
        <h2 className="text-2xl font-bold">Catálogo</h2>
        <CategoryFilter
          categories={categories ?? []}
          selected={category}
          onSelect={setCategory}
        />
      </div>

      {isLoading && <p className="text-pinta-900/70">Cargando productos…</p>}
      {error && (
        <p className="rounded-lg bg-red-50 p-4 text-red-700">
          No pude cargar el catálogo. ¿El backend está corriendo en :5000?
        </p>
      )}

      {data && (
        <>
          <p className="mb-3 text-sm text-pinta-900/60">{data.total} productos</p>
          <div className="grid grid-cols-2 gap-4 sm:grid-cols-3 lg:grid-cols-4">
            {data.items.map((p) => (
              <ProductCard key={p.id} product={p} />
            ))}
          </div>
        </>
      )}
    </section>
  );
}

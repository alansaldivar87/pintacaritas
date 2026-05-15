import { useQuery } from '@tanstack/react-query';
import type { ProductsResponse } from './types';

export function useProducts(category?: string) {
  return useQuery({
    queryKey: ['products', category ?? 'all'],
    queryFn: async (): Promise<ProductsResponse> => {
      const url = category ? `/api/catalog/products?category=${encodeURIComponent(category)}` : '/api/catalog/products';
      const res = await fetch(url);
      if (!res.ok) throw new Error(`Failed to load products: ${res.status}`);
      return res.json();
    },
  });
}

export function useCategories() {
  return useQuery({
    queryKey: ['categories'],
    queryFn: async (): Promise<string[]> => {
      const res = await fetch('/api/catalog/categories');
      if (!res.ok) throw new Error(`Failed to load categories: ${res.status}`);
      return res.json();
    },
  });
}

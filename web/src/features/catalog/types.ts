export type Product = {
  id: string;
  name: string;
  description: string;
  category: string;
  price: number;
  currency: string;
  colorHex: string;
  emoji: string;
  stock: number;
};

export type ProductsResponse = {
  items: Product[];
  total: number;
};

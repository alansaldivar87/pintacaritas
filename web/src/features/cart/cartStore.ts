import { create } from 'zustand';
import { persist } from 'zustand/middleware';

export type CartLine = {
  id: string;
  name: string;
  price: number;
  currency: string;
  emoji: string;
  qty: number;
};

type CartState = {
  lines: CartLine[];
  isOpen: boolean;
  add: (item: Omit<CartLine, 'qty'>) => void;
  remove: (id: string) => void;
  updateQty: (id: string, qty: number) => void;
  clear: () => void;
  open: () => void;
  close: () => void;
  toggle: () => void;
};

export const useCart = create<CartState>()(
  persist(
    (set) => ({
      lines: [],
      isOpen: false,
      add: (item) =>
        set((s) => {
          const existing = s.lines.find((l) => l.id === item.id);
          if (existing) {
            return {
              lines: s.lines.map((l) => (l.id === item.id ? { ...l, qty: l.qty + 1 } : l)),
              isOpen: true,
            };
          }
          return { lines: [...s.lines, { ...item, qty: 1 }], isOpen: true };
        }),
      remove: (id) => set((s) => ({ lines: s.lines.filter((l) => l.id !== id) })),
      updateQty: (id, qty) =>
        set((s) => ({
          lines: qty <= 0
            ? s.lines.filter((l) => l.id !== id)
            : s.lines.map((l) => (l.id === id ? { ...l, qty } : l)),
        })),
      clear: () => set({ lines: [] }),
      open: () => set({ isOpen: true }),
      close: () => set({ isOpen: false }),
      toggle: () => set((s) => ({ isOpen: !s.isOpen })),
    }),
    { name: 'pintacaritas-cart' },
  ),
);

export const selectCount = (s: { lines: CartLine[] }) =>
  s.lines.reduce((acc, l) => acc + l.qty, 0);

export const selectSubtotal = (s: { lines: CartLine[] }) =>
  s.lines.reduce((acc, l) => acc + l.qty * l.price, 0);

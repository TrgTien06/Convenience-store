import { create } from 'zustand';

export interface CartItem {
  productId: number;
  name: string;
  unitPrice: number;
  imageUrl: string;
  quantity: number;
}

interface CartState {
  items: CartItem[];
  currentUserId: number | null;
  setUser: (userId: number | null) => void;
  addItem: (product: { productId: number; name: string; unitPrice: number; imageUrl: string }) => void;
  removeItem: (productId: number) => void;
  updateQuantity: (productId: number, quantity: number) => void;
  clearCart: () => void;
  getTotal: () => number;
  getItemCount: () => number;
}

function getCartKey(userId: number | null): string {
  return userId ? `cart_user_${userId}` : 'cart_guest';
}

function loadCart(userId: number | null): CartItem[] {
  try {
    const key = getCartKey(userId);
    return JSON.parse(localStorage.getItem(key) || '[]');
  } catch {
    return [];
  }
}

function saveCart(userId: number | null, items: CartItem[]) {
  const key = getCartKey(userId);
  localStorage.setItem(key, JSON.stringify(items));
}

const useCartStore = create<CartState>((set, get) => ({
  items: [],
  currentUserId: null,

  setUser: (userId) => {
    const items = loadCart(userId);
    set({ currentUserId: userId, items });
  },

  addItem: (product) => {
    set((state) => {
      const existing = state.items.find((i) => i.productId === product.productId);
      let newItems: CartItem[];

      if (existing) {
        newItems = state.items.map((i) =>
          i.productId === product.productId
            ? { ...i, quantity: i.quantity + 1 }
            : i
        );
      } else {
        newItems = [...state.items, { ...product, quantity: 1 }];
      }

      saveCart(state.currentUserId, newItems);
      return { items: newItems };
    });
  },

  removeItem: (productId) => {
    set((state) => {
      const newItems = state.items.filter((i) => i.productId !== productId);
      saveCart(state.currentUserId, newItems);
      return { items: newItems };
    });
  },

  updateQuantity: (productId, quantity) => {
    set((state) => {
      if (quantity <= 0) {
        const newItems = state.items.filter((i) => i.productId !== productId);
        saveCart(state.currentUserId, newItems);
        return { items: newItems };
      }
      const newItems = state.items.map((i) =>
        i.productId === productId ? { ...i, quantity } : i
      );
      saveCart(state.currentUserId, newItems);
      return { items: newItems };
    });
  },

  clearCart: () => {
    const userId = get().currentUserId;
    const key = getCartKey(userId);
    localStorage.removeItem(key);
    set({ items: [] });
  },

  getTotal: () => {
    return get().items.reduce((sum, item) => sum + item.unitPrice * item.quantity, 0);
  },

  getItemCount: () => {
    return get().items.reduce((sum, item) => sum + item.quantity, 0);
  },
}));

export default useCartStore;

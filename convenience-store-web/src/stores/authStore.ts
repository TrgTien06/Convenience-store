import { create } from 'zustand';
import type { AuthResponseDto } from '../types';
import useCartStore from './cartStore';

function safeParse<T>(key: string): T | null {
  try {
    const value = localStorage.getItem(key);
    if (!value || value === 'undefined' || value === 'null') return null;
    return JSON.parse(value) as T;
  } catch {
    return null;
  }
}

interface AuthState {
  token: string | null;
  user: AuthResponseDto | null;
  isAuthenticated: boolean;
  isAdmin: boolean;

  login: (token: string, user: AuthResponseDto) => void;
  logout: () => void;
}

const token = localStorage.getItem('token');
const user = safeParse<AuthResponseDto>('user');

// Auto-load cart khi app start (nếu đã đăng nhập)
if (user?.userId) {
  setTimeout(() => {
    useCartStore.getState().setUser(user.userId);
  }, 0);
}

const useAuthStore = create<AuthState>(() => ({
  token,
  user,
  isAuthenticated: !!token && !!user,
  isAdmin: user?.role === 'ADMIN',

  login: (newToken, newUser) => {
    localStorage.setItem('token', newToken);
    localStorage.setItem('user', JSON.stringify(newUser));

    // Load cart riêng cho user này
    useCartStore.getState().setUser(newUser.userId);

    useAuthStore.setState({
      token: newToken,
      user: newUser,
      isAuthenticated: true,
      isAdmin: newUser.role === 'ADMIN',
    });
  },

  logout: () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');

    // Reset cart state
    useCartStore.getState().setUser(null);

    useAuthStore.setState({
      token: null,
      user: null,
      isAuthenticated: false,
      isAdmin: false,
    });
  },
}));

export default useAuthStore;

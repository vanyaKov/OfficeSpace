import { create } from 'zustand';
import type { AuthResponse, UserDto } from '../types';
import { clearAuthStorage } from '../api/client';

interface AuthState {
  user: UserDto | null;
  isAuthenticated: boolean;
  isAdmin: boolean;
  hydrate: () => void;
  setSession: (auth: AuthResponse) => void;
  logout: () => void;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  isAuthenticated: false,
  isAdmin: false,
  hydrate: () => {
    const userRaw = localStorage.getItem('officespace_user');
    const tokens = localStorage.getItem('officespace_auth');
    if (!userRaw || !tokens) {
      set({ user: null, isAuthenticated: false, isAdmin: false });
      return;
    }
    const user = JSON.parse(userRaw) as UserDto;
    set({
      user,
      isAuthenticated: true,
      isAdmin: user.roles.includes('Admin'),
    });
  },
  setSession: (auth) => {
    localStorage.setItem(
      'officespace_auth',
      JSON.stringify({
        accessToken: auth.accessToken,
        refreshToken: auth.refreshToken,
      }),
    );
    localStorage.setItem('officespace_user', JSON.stringify(auth.user));
    set({
      user: auth.user,
      isAuthenticated: true,
      isAdmin: auth.user.roles.includes('Admin'),
    });
  },
  logout: () => {
    clearAuthStorage();
    set({ user: null, isAuthenticated: false, isAdmin: false });
  },
}));

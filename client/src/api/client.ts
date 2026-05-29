import axios, { type AxiosError, type InternalAxiosRequestConfig } from 'axios';

const API_URL = import.meta.env.VITE_API_URL ?? '';

export const api = axios.create({
  baseURL: API_URL,
  headers: { 'Content-Type': 'application/json' },
});

type RetryConfig = InternalAxiosRequestConfig & { _retry?: boolean };

let refreshPromise: Promise<string> | null = null;

function getStoredTokens() {
  const raw = localStorage.getItem('officespace_auth');
  if (!raw) return null;
  try {
    return JSON.parse(raw) as {
      accessToken: string;
      refreshToken: string;
    };
  } catch {
    return null;
  }
}

export function clearAuthStorage() {
  localStorage.removeItem('officespace_auth');
  localStorage.removeItem('officespace_user');
}

api.interceptors.request.use((config) => {
  const tokens = getStoredTokens();
  if (tokens?.accessToken) {
    config.headers.Authorization = `Bearer ${tokens.accessToken}`;
  }
  return config;
});

api.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const original = error.config as RetryConfig | undefined;
    if (!original || error.response?.status !== 401 || original._retry) {
      return Promise.reject(error);
    }

    if (original.url?.includes('/api/auth/')) {
      return Promise.reject(error);
    }

    const tokens = getStoredTokens();
    if (!tokens?.refreshToken) {
      clearAuthStorage();
      window.location.href = '/login';
      return Promise.reject(error);
    }

    original._retry = true;

    if (!refreshPromise) {
      refreshPromise = api
        .post<{ accessToken: string; refreshToken: string }>('/api/auth/refresh', {
          refreshToken: tokens.refreshToken,
        })
        .then((res) => {
          const next = {
            accessToken: res.data.accessToken,
            refreshToken: res.data.refreshToken,
          };
          localStorage.setItem('officespace_auth', JSON.stringify(next));
          return next.accessToken;
        })
        .catch((refreshError) => {
          clearAuthStorage();
          window.location.href = '/login';
          throw refreshError;
        })
        .finally(() => {
          refreshPromise = null;
        });
    }

    try {
      const accessToken = await refreshPromise;
      original.headers.Authorization = `Bearer ${accessToken}`;
      return api(original);
    } catch {
      return Promise.reject(error);
    }
  },
);

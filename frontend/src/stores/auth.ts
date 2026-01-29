import { defineStore } from 'pinia';
import { ref } from 'vue';
import api from '../api';

interface User {
  id: string;
  username: string;
  email: string;
  createdAt: string;
}

interface LoginData {
  email: string;
  password: string;
}

interface RegisterData {
  username: string;
  email: string;
  password: string;
}

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(null);
  const token = ref<string | null>(null);
  const isLoading = ref(false);
  const initialized = ref(false);

  // Set token
  const setToken = (newToken: string) => {
    token.value = newToken;
    localStorage.setItem('token', newToken);
    api.defaults.headers.common['Authorization'] = `Bearer ${newToken}`;
  };

  // Remove token
  const clearToken = () => {
    token.value = null;
    localStorage.removeItem('token');
    delete api.defaults.headers.common['Authorization'];
  };

  // Initialize auth
  const initialize = async () => {
    if (initialized.value) return;
    
    const savedToken = localStorage.getItem('token');
    if (savedToken) {
      token.value = savedToken;
      api.defaults.headers.common['Authorization'] = `Bearer ${savedToken}`;
      
      try {
        const response = await api.get('/api/auth/me');
        user.value = response.data;
      } catch (err) {
        clearToken();
      }
    }
    
    initialized.value = true;
  };

  // Login
  const login = async (data: LoginData) => {
    isLoading.value = true;
    try {
      const response = await api.post('/api/auth/login', data);
      
      if (response.data.token) {
        setToken(response.data.token);
        user.value = response.data.user;
      }
      
      return response.data;
    } catch (error: any) {
      throw error;
    } finally {
      isLoading.value = false;
    }
  };

  // Register
  const register = async (data: RegisterData) => {
    isLoading.value = true;
    try {
      const response = await api.post('/api/auth/register', data);
      return response.data;
    } catch (error: any) {
      throw error;
    } finally {
      isLoading.value = false;
    }
  };

  // Logout
  const logout = () => {
    clearToken();
    user.value = null;
    window.location.href = '/login';
  };

  // Check auth
  const isAuthenticated = () => {
    return !!token.value;
  };

  return {
    user,
    token,
    isLoading,
    initialized,
    login,
    register,
    logout,
    initialize,
    isAuthenticated,
    setToken,
    clearToken
  };
});
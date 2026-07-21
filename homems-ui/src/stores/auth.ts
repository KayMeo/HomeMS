import { defineStore } from 'pinia';
import api from '../services/api.ts';

// Shape declaration matching your backend database return properties
interface UserState {
  id: string | null;
  name: string | null;
  email: string | null;
  role: 'Admin' | 'Landlord' | 'Tenant' | null;
  token: string | null;
}

export const useAuthStore = defineStore('auth', {
  state: (): UserState => ({
    id: localStorage.getItem('userId'),
    name: localStorage.getItem('userName'),
    email: localStorage.getItem('userEmail'),
    role: localStorage.getItem('userRole') as any,
    token: localStorage.getItem('token'),
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
    isLandlord: (state) => state.role === 'Landlord',
    isTenant: (state) => state.role === 'Tenant',
    isAdmin: (state) => state.role === 'Admin',
  },

  actions: {
    // Save authentication details post-login/register
    setAuthData(user: { id: string; name: string; email: string; role: string }, token: string) {
      this.id = user.id;
      this.name = user.name;
      this.email = user.email;
      this.role = user.role as any;
      this.token = token;

      localStorage.setItem('token', token);
      localStorage.setItem('userId', user.id);
      localStorage.setItem('userName', user.name);
      localStorage.setItem('userEmail', user.email);
      localStorage.setItem('userRole', user.role);
    },

    // Clear session details out of memory
    logout() {
      this.id = null;
      this.name = null;
      this.email = null;
      this.role = null;
      this.token = null;

      localStorage.clear();
    }
  },
});
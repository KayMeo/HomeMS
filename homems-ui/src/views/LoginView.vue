<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '../stores/auth';
import api from '../services/api.ts';

const email = ref('');
const password = ref('');
const errorMessage = ref('');
const isLoading = ref(false);

const router = useRouter();
const authStore = useAuthStore();

const handleLogin = async () => {
  if (!email.value || !password.value) {
    errorMessage.value = 'Please enter both email and password.';
    return;
  }

  isLoading.value = true;
  errorMessage.value = '';

  try {
    const response = await api.post('/api/auth/login', {
      email: email.value,
      password: password.value
    });

    const { user, token } = response.data;
    
    authStore.setAuthData(user, token);

    if (authStore.role === 'Landlord') {
      router.push('/owner-dashboard');
    } else {
      router.push('/marketplace');
    }
  } catch (error: any) {
    errorMessage.value = error.response?.data?.message || 'Invalid email or password.';
  } finally {
    isLoading.value = false;
  }
};
</script>

<template>
  <div class="login-container">
    <div class="login-card">
      <h2>Sign In to SafeHome</h2>
      <p class="subtitle">Enter your credentials to access your dashboard</p>

      <form @submit.prevent="handleLogin">
        <div class="form-group">
          <label for="email">Email Address</label>
          <input id="email" v-model="email" type="email" placeholder="name@example.com" required />
        </div>

        <div class="form-group">
          <label for="password">Password</label>
          <input id="password" v-model="password" type="password" placeholder="••••••••" required />
        </div>

        <p v-if="errorMessage" class="error-msg">{{ errorMessage }}</p>

        <button type="submit" :disabled="isLoading">
          {{ isLoading ? 'Signing In...' : 'Sign In' }}
        </button>

        <p class="footer-link">
          Don't have an account? <router-link to="/register">Register here</router-link>
        </p>
      </form>
    </div>
  </div>
</template>

<style scoped>
.login-container { display: flex; justify-content: center; align-items: center; min-height: 90vh; font-family: sans-serif; padding: 1.5rem; }
.login-card { background: #ffffff; padding: 2.5rem; border-radius: 12px; box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08); width: 100%; max-width: 450px; }
h2 { margin-bottom: 0.5rem; color: #1a1a1a; }
.subtitle { color: #666; font-size: 0.9rem; margin-bottom: 2rem; }
.form-group { margin-bottom: 1.25rem; display: flex; flex-direction: column; }
label { font-size: 0.85rem; font-weight: 600; margin-bottom: 0.5rem; color: #333; }
input { padding: 0.75rem; border: 1px solid #ccc; border-radius: 6px; font-size: 0.95rem; }
button { width: 100%; padding: 0.85rem; background: #007bff; color: white; border: none; border-radius: 6px; font-size: 1rem; font-weight: bold; cursor: pointer; margin-top: 1rem; }
button:disabled { background: #cccccc; }
.error-msg { color: #dc3545; font-size: 0.85rem; margin-top: 0.5rem; }
.footer-link { text-align: center; font-size: 0.9rem; color: #666; margin-top: 1.5rem; }
.footer-link a { color: #28a745; text-decoration: none; font-weight: bold; }
</style>
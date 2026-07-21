<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import api from '../services/api.ts';

const name = ref('');
const email = ref('');
const password = ref('');
const cccd = ref('');
const phone = ref('');
const dob = ref('');
const role = ref('Tenant'); // Default role choice

const errorMessage = ref('');
const successMessage = ref('');
const isLoading = ref(false);

const router = useRouter();

const handleRegister = async () => {
  if (!name.value || !email.value || !password.value || !cccd.value || !phone.value || !dob.value) {
    errorMessage.value = 'Please complete all required identity fields.';
    return;
  }

  isLoading.value = true;
  errorMessage.value = '';
  successMessage.value = '';

  try {
    // Post new registration to the .NET 10 API
    await api.post('/api/auth/register', {
      name: name.value,
      email: email.value,
      password: password.value,
      cccd: cccd.value,
      phone: phone.value,
      dob: new Date(dob.value).toISOString(),
      role: role.value,
    });

    successMessage.value = 'Account provisioned successfully! Redirecting to sign in...';
    setTimeout(() => {
      router.push('/login');
    }, 2000);
  } catch (error: any) {
    errorMessage.value = error.response?.data?.message || 'Registration failed. Identity indices might already exist.';
  } finally {
    isLoading.value = false;
  }
};
</script>

<template>
  <div class="register-container">
    <div class="register-card">
      <h2>Create SafeHome Account</h2>
      <p class="subtitle">Complete your digital profile authentication credentials</p>

      <form @submit.prevent="handleRegister">
        <div class="form-group">
          <label for="name">Full Name (Họ và Tên)</label>
          <input id="name" v-model="name" type="text" placeholder="Nguyen Van A" required />
        </div>

        <div class="form-grid">
          <div class="form-group">
            <label for="email">Email Address</label>
            <input id="email" v-model="email" type="email" placeholder="name@example.com" required />
          </div>

          <div class="form-group">
            <label for="password">Password</label>
            <input id="password" v-model="password" type="password" placeholder="••••••••" required />
          </div>
        </div>

        <div class="form-grid">
          <div class="form-group">
            <label for="cccd">Citizen ID (Số CCCD)</label>
            <input id="cccd" v-model="cccd" type="text" placeholder="001xxxxxxxx" required />
          </div>

          <div class="form-group">
            <label for="phone">Phone Number</label>
            <input id="phone" v-model="phone" type="tel" placeholder="09xxxxxxxx" required />
          </div>
        </div>

        <div class="form-grid">
          <div class="form-group">
            <label for="dob">Date of Birth</label>
            <input id="dob" v-model="dob" type="date" required />
          </div>

          <div class="form-group">
            <label for="role">Account Classification</label>
            <select id="role" v-model="role">
              <option value="Tenant">Tenant (Người Thuê)</option>
              <option value="Landlord">Landlord (Chủ Nhà)</option>
            </select>
          </div>
        </div>

        <p v-if="errorMessage" class="error-msg">{{ errorMessage }}</p>
        <p v-if="successMessage" class="success-msg">{{ successMessage }}</p>

        <button type="submit" :disabled="isLoading">
          {{ isLoading ? 'Processing...' : 'Register Profile' }}
        </button>

      </form>

      <p class="footer-link">
          Already have an account? <router-link to="/login">Sign In</router-link>
      </p>
    </div>
  </div>
</template>

<style scoped>
.register-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 90vh;
  font-family: sans-serif;
  padding: 1.5rem;
}

.register-card {
  background: #ffffff;
  padding: 2.5rem;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
  width: 100%;
  max-width: 550px;
}

h2 {
  margin-bottom: 0.5rem;
  color: #1a1a1a;
}

.subtitle {
  color: #666;
  font-size: 0.9rem;
  margin-bottom: 2rem;
}

.form-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 1rem;
}

.form-group {
  margin-bottom: 1.25rem;
  display: flex;
  flex-direction: column;
}

label {
  font-size: 0.85rem;
  font-weight: 600;
  margin-bottom: 0.5rem;
  color: #333;
}

input, select {
  padding: 0.75rem;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 0.95rem;
}

button {
  width: 100%;
  padding: 0.85rem;
  background: #28a745;
  color: white;
  border: none;
  border-radius: 6px;
  font-size: 1rem;
  font-weight: bold;
  cursor: pointer;
  margin-top: 1rem;
}

button:disabled {
  background: #cccccc;
}

.error-msg {
  color: #dc3545;
  font-size: 0.85rem;
  margin-top: 0.5rem;
}

.success-msg {
  color: #28a745;
  font-size: 0.85rem;
  margin-top: 0.5rem;
}

.footer-link {
  text-align: center;
  font-size: 0.9rem;
  color: #666;
  margin-top: 1.5rem;
}

.footer-link a {
  color: #007bff;
  text-decoration: none;
  font-weight: bold;
}
</style>
<script setup lang="ts">
import { RouterView, RouterLink, useRouter } from 'vue-router';
import { useAuthStore } from './stores/auth';

const authStore = useAuthStore();
const router = useRouter();

const handleLogout = () => {
  authStore.logout();
  router.push('/login');
};
</script>

<template>
  <div class="app-container">
    <!-- Single System-Wide Navbar -->
    <nav class="main-navbar" v-if="authStore.isAuthenticated">
      <div class="nav-brand">
        <span class="logo-icon">🏠</span> 
        <strong>HOME MS</strong>
      </div>
      
      <div class="nav-links">
        <!-- Dynamic Menu Items Based on Role -->
        <RouterLink v-if="authStore.isTenant" to="/marketplace" class="nav-item">🛒 Marketplace</RouterLink>
        <RouterLink v-if="authStore.isLandlord" to="/owner-dashboard" class="nav-item">📊 Owner Console</RouterLink>
        
        <RouterLink to="/contracts" class="nav-item">📄 Leases</RouterLink>
        <RouterLink to="/invoices" class="nav-item">🧾 Invoices</RouterLink>
        <RouterLink to="/chat" class="nav-item">💬 Messages</RouterLink>
        <RouterLink to="/iot" class="nav-item">⚡ IoT SmartHome</RouterLink>
      </div>

      <div class="nav-user">
        <span class="user-name">Welcome, <strong>{{ authStore.name || 'User' }}</strong> ({{ authStore.role }})</span>
        <button @click="handleLogout" class="btn-logout">Logout</button>
      </div>
    </nav>

    <!-- Main Dynamic Content Area -->
    <main class="main-content">
      <RouterView />
    </main>
  </div>
</template>

<style>
body {
  margin: 0;
  font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
  background-color: #f8fafc;
  color: #1e293b;
}

.app-container {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.main-navbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background-color: #0f172a;
  color: white;
  padding: 0.85rem 2rem;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);
}

.nav-brand {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 1.25rem;
}

.nav-links {
  display: flex;
  gap: 1.25rem;
}

.nav-item {
  color: #94a3b8;
  text-decoration: none;
  font-size: 0.95rem;
  font-weight: 500;
  padding: 0.4rem 0.75rem;
  border-radius: 6px;
  transition: all 0.2s;
}

.nav-item:hover {
  color: white;
  background-color: #1e293b;
}

.router-link-active {
  color: #38bdf8 !important;
  background-color: #1e293b;
  font-weight: 600;
}

.nav-user {
  display: flex;
  align-items: center;
  gap: 1rem;
  font-size: 0.9rem;
}

.user-name {
  color: #cbd5e1;
}

.btn-logout {
  background-color: #ef4444;
  color: white;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
  font-weight: 600;
  font-size: 0.85rem;
  transition: background 0.2s;
}

.btn-logout:hover {
  background-color: #dc2626;
}

.main-content {
  flex-grow: 1;
  display: flex;
  flex-direction: column;
}
</style>
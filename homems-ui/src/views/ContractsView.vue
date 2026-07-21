<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useAuthStore } from '../stores/auth';
import api from '../services/api.ts';

const authStore = useAuthStore();
const leases = ref<any[]>([]);
const isLoading = ref(true);

const fetchContracts = async () => {
  try {
    const response = await api.get('/api/leases');
    leases.value = response.data;
  } catch (err) {
    console.error('No custom leases API defined yet, loading empty UI state.');
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchContracts();
});
</script>

<template>
  <div class="contracts-container">
    <header class="header">
      <h2>My Lease Agreements</h2>
      <p>Secure contractual terms between Tenants and Property Owners</p>
    </header>

    <div v-if="isLoading" class="state-msg">Loading active contract variables...</div>
    
    <div v-else-if="leases.length === 0" class="empty-state">
      <div class="empty-icon">📂</div>
      <h3>No Active Leases found</h3>
      <p>Once you send a request and the landlord signs it, your digital agreement will display here.</p>
    </div>

    <div v-else class="contracts-grid">
      <div v-for="lease in leases" :key="lease.id" class="contract-card">
        <div class="card-header">
          <span class="status-badge" :class="lease.status.toLowerCase()">{{ lease.status }}</span>
          <h4>Lease ID: <code class="mono">{{ lease.id.substring(0, 8) }}...</code></h4>
        </div>
        <div class="card-body">
          <p><strong>Monthly Rent:</strong> ${{ lease.rentPrice }}</p>
          <p><strong>Timeline:</strong> {{ new Date(lease.startDate).toLocaleDateString() }} - {{ new Date(lease.endDate).toLocaleDateString() }}</p>
          <div class="binding-type">
            <span v-if="lease.propertyId">🏠 Entire Property Binding</span>
            <span v-else-if="lease.roomId">🚪 Partitioned Room Unit</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.contracts-container { padding: 2rem; font-family: sans-serif; background: white; border-radius: 8px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); }
.header { margin-bottom: 2rem; border-bottom: 2px solid #f8f9fa; padding-bottom: 1rem; }
h2 { margin: 0; color: #222; }
.header p { margin: 0.25rem 0 0 0; color: #666; font-size: 0.9rem; }
.state-msg { text-align: center; font-style: italic; color: #888; }

.empty-state { text-align: center; padding: 4rem 2rem; background: #fafafa; border-radius: 8px; border: 2px dashed #e3e6f0; }
.empty-icon { font-size: 3rem; margin-bottom: 1rem; }
.empty-state h3 { margin: 0; color: #333; }
.empty-state p { margin: 0.5rem 0 0 0; color: #666; font-size: 0.9rem; }

.contracts-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 1.5rem; }
.contract-card { border: 1px solid #e3e6f0; border-radius: 8px; overflow: hidden; background: white; box-shadow: 0 2px 6px rgba(0,0,0,0.02); }
.card-header { background: #f8f9fa; padding: 1rem; display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #e3e6f0; }
.card-header h4 { margin: 0; font-size: 0.9rem; color: #333; }
.mono { font-family: monospace; background: #eaecf4; padding: 0.1rem 0.3rem; border-radius: 3px; }
.status-badge { font-size: 0.75rem; font-weight: bold; text-transform: uppercase; padding: 0.2rem 0.5rem; border-radius: 12px; color: white; }
.status-badge.active { background: #28a745; }
.status-badge.expired { background: #6c757d; }
.card-body { padding: 1rem; font-size: 0.9rem; line-height: 1.6; }
.binding-type { margin-top: 1rem; padding: 0.4rem; background: #e8f4fd; color: #0056b3; border-radius: 4px; text-align: center; font-weight: bold; font-size: 0.8rem; }
</style>
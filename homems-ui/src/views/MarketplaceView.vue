<script setup lang="ts">
import { ref, onMounted } from 'vue';
import api from '../services/api.ts';

const listings = ref<any[]>([]);
const isLoading = ref(true);
const errorMessage = ref('');

const fetchListings = async () => {
  isLoading.value = true;
  errorMessage.value = '';
  try {
    const response = await api.get('/api/listings');
    listings.value = response.data || [];
  } catch (err: any) {
    console.error(err);
    errorMessage.value = 'Failed to connect to the server or load active listings.';
  } finally {
    isLoading.value = false;
  }
};

onMounted(() => {
  fetchListings();
});
</script>

<template>
  <div class="page-wrapper">
    <div class="content-container">
      <header class="page-header">
        <h2>🛒 Rental Property Marketplace</h2>
        <p class="subtitle">Browse houses and private room listings synced directly from our database</p>
      </header>

      <!-- 1. Loading State -->
      <div v-if="isLoading" class="state-box loading">
        ⏳ Querying active property listings from database...
      </div>

      <!-- 2. Error State -->
      <div v-else-if="errorMessage" class="state-box error">
        ⚠️ {{ errorMessage }}
      </div>

      <!-- 3. Empty State (No active listings in DB) -->
      <div v-else-if="listings.length === 0" class="state-box empty">
        🏠 No active property or room listings available in the marketplace right now.
      </div>

      <!-- 4. Render Active Listings -->
      <div v-else class="listings-grid">
        <div v-for="item in listings" :key="item.id" class="card">
          <div class="card-badge" :class="item.propertyId ? 'badge-property' : 'badge-room'">
            {{ item.propertyId ? 'Entire Property' : 'Single Room' }}
          </div>
          <div class="card-body">
            <h3>{{ item.title }}</h3>
            <p class="price">${{ item.price }}/month</p>
            <p class="desc">{{ item.description || 'No additional property details provided.' }}</p>

            <div class="asset-meta">
              <span v-if="item.property">🏢 Building: {{ item.property.name }}</span>
              <span v-if="item.room">🚪 Room Unit: #{{ item.room.roomNumber }}</span>
            </div>

            <button class="btn-action">Request Lease Agreement</button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.page-wrapper { padding: 2rem; }
.content-container { max-width: 1200px; margin: 0 auto; }

.page-header { margin-bottom: 2rem; }
h2 { margin: 0 0 0.5rem 0; color: #0f172a; font-size: 1.75rem; }
.subtitle { color: #64748b; margin: 0; }

.state-box {
  background: white;
  padding: 3rem;
  text-align: center;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
  font-weight: 500;
}
.loading { color: #64748b; }
.error { color: #ef4444; background: #fef2f2; border-color: #fecaca; }
.empty { color: #475569; }

.listings-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
  gap: 1.5rem;
}
.card {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
  border: 1px solid #e2e8f0;
  display: flex;
  flex-direction: column;
  position: relative;
}
.card-badge {
  position: absolute;
  top: 1rem;
  right: 1rem;
  padding: 0.25rem 0.65rem;
  border-radius: 20px;
  font-size: 0.75rem;
  font-weight: 700;
  text-transform: uppercase;
  color: white;
}
.badge-property { background: #0284c7; }
.badge-room { background: #7c3aed; }

.card-body { padding: 1.5rem; display: flex; flex-direction: column; flex-grow: 1; }
h3 { margin: 0 0 0.5rem 0; font-size: 1.2rem; color: #0f172a; }
.price { font-size: 1.25rem; font-weight: 700; color: #16a34a; margin-bottom: 0.75rem; }
.desc { color: #64748b; font-size: 0.9rem; line-height: 1.5; margin-bottom: 1.25rem; flex-grow: 1; }
.asset-meta { background: #f8fafc; padding: 0.6rem; border-radius: 6px; font-size: 0.85rem; color: #334155; margin-bottom: 1.25rem; font-weight: 500; }

.btn-action {
  width: 100%;
  padding: 0.75rem;
  background: #2563eb;
  color: white;
  border: none;
  border-radius: 6px;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.2s;
}
.btn-action:hover { background: #1d4ed8; }
</style>
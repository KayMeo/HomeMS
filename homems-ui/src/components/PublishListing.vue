<script setup lang="ts">
import { ref } from 'vue';
import api from '../services/api.ts';

const emit = defineEmits(['listingCreated']);

const isModalOpen = ref(false);
const title = ref('');
const description = ref('');
const price = ref(0);
const targetType = ref<'property' | 'room'>('property');
const targetId = ref<number | null>(null);

const isLoading = ref(false);
const alertMessage = ref('');

const handleSubmit = async () => {
  if (!title.value || !price.value || !targetId.value) {
    alertMessage.value = 'Please complete the required listing parameters.';
    return;
  }

  isLoading.value = true;
  alertMessage.value = '';

  const payload = {
    title: title.value,
    description: description.value,
    price: Number(price.value),
    propertyId: targetType.value === 'property' ? targetId.value : null,
    roomId: targetType.value === 'room' ? targetId.value : null,
  };

  try {
    await api.post('/api/listings', payload);
    emit('listingCreated');
    isModalOpen.value = false;
    // Clear inputs post-publish
    title.value = '';
    description.value = '';
    price.value = 0;
    targetId.value = null;
  } catch (err: any) {
    alertMessage.value = err.response?.data || 'Database synchronization crash.';
  } finally {
    isLoading.value = false;
  }
};
</script>

<template>
  <div class="publisher-wrapper">
    <button @click="isModalOpen = true" class="btn-primary-publish">
      🚀 Launch New Marketplace Listing
    </button>

    <!-- Modal Backdrop Overlay -->
    <div v-if="isModalOpen" class="modal-backdrop">
      <div class="modal-card">
        <h3>📢 Formulate New Rental Ad</h3>
        <p class="desc">Binds marketplace visibility directly to your PostgreSQL spatial models.</p>

        <form @submit.prevent="handleSubmit" class="form">
          <div class="form-group">
            <label>Ad Campaign Title</label>
            <input v-model="title" type="text" placeholder="Cozy studio near downtown..." required />
          </div>

          <div class="form-group">
            <label>Select Allocation Asset Type</label>
            <select v-model="targetType" @change="targetId = null">
              <option value="property">Entire Independent Property</option>
              <option value="room">Single Partitioned Room</option>
            </select>
          </div>

          <div class="form-group">
            <label>Assigned ID Target (From DB)</label>
            <input v-model.number="targetId" type="number" placeholder="Enter Integer Key (e.g., 1)" required />
          </div>

          <div class="form-group">
            <label>Monthly Rent Price (USD)</label>
            <input v-model.number="price" type="number" min="1" step="0.01" required />
          </div>

          <div class="form-group">
            <label>Description (Optional)</label>
            <textarea v-model="description" rows="3" placeholder="Describe inclusions..."></textarea>
          </div>

          <p v-if="alertMessage" class="error">{{ alertMessage }}</p>

          <div class="action-footer">
            <button type="button" @click="isModalOpen = false" class="btn-cancel">Cancel</button>
            <button type="submit" :disabled="isLoading" class="btn-submit">
              {{ isLoading ? 'Writing to DB...' : 'Publish Listing' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<style scoped>
.btn-primary-publish { background: #4e73df; color: white; border: none; padding: 0.85rem; border-radius: 6px; font-weight: bold; font-size: 0.95rem; cursor: pointer; text-align: center; }
.modal-backdrop { position: fixed; top: 0; left: 0; width: 100vw; height: 100vh; background: rgba(0,0,0,0.5); display: flex; justify-content: center; align-items: center; z-index: 1000; }
.modal-card { background: white; padding: 2rem; border-radius: 12px; max-width: 480px; width: 90%; box-shadow: 0 10px 25px rgba(0,0,0,0.25); color: #212529; }
.desc { font-size: 0.85rem; color: #6c757d; margin-bottom: 1.5rem; }
.form { display: flex; flex-direction: column; gap: 1rem; }
.form-group { display: flex; flex-direction: column; }
.form-group label { font-size: 0.8rem; font-weight: bold; margin-bottom: 0.25rem; color: #495057; }
.form-group input, .form-group select, .form-group textarea { padding: 0.6rem; border: 1px solid #ced4da; border-radius: 4px; font-size: 0.9rem; }
.error { color: #dc3545; font-size: 0.8rem; font-weight: bold; margin: 0; }
.action-footer { display: flex; justify-content: flex-end; gap: 0.75rem; margin-top: 1rem; }
.btn-cancel { background: #e2e8f0; color: #475569; border: none; padding: 0.6rem 1.2rem; border-radius: 6px; cursor: pointer; }
.btn-submit { background: #10b981; color: white; border: none; padding: 0.6rem 1.2rem; border-radius: 6px; cursor: pointer; font-weight: bold; }
</style>
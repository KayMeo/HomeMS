<script setup lang="ts">
import PublishListing from '../components/PublishListing.vue';
import IotDashboard from '../components/IotDashboard.vue';

const handleListingSuccess = () => {
  alert('Listing published successfully!');
  // Stay on dashboard to prevent infinite redirect loops
};
</script>

<template>
  <div class="page-wrapper">
    <div class="content-container">
      <header class="page-header">
        <h2>📊 Properties Management Console</h2>
        <p class="subtitle">Overview parameters for real estate spatial structures and tenant services</p>
      </header>

      <div class="dashboard-layout">
        <!-- Left Column: Controls & Listings -->
        <div class="left-column">
          <div class="action-card">
            <h3>⚡ Quick Actions</h3>
            <div class="action-list">
              <PublishListing @listingCreated="handleListingSuccess" />
              <button class="btn-secondary">+ Add New Property Structure</button>
              <button class="btn-secondary">+ Divide Sub-unit Rooms</button>
            </div>
          </div>
        </div>

        <!-- Right Column: IoT Devices -->
        <div class="right-column">
          <IotDashboard />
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

.dashboard-layout { display: grid; grid-template-columns: 1.2fr 0.8fr; gap: 2rem; }

.action-card {
  background: white;
  padding: 1.5rem;
  border-radius: 12px;
  border: 1px solid #e2e8f0;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.02);
}
.action-card h3 {
  margin-top: 0;
  margin-bottom: 1.25rem;
  font-size: 1.1rem;
  border-bottom: 1px solid #f1f5f9;
  padding-bottom: 0.75rem;
  color: #1e293b;
}

.action-list { display: flex; flex-direction: column; gap: 0.75rem; }
.btn-secondary {
  background: #f8fafc;
  color: #475569;
  border: 1px solid #cbd5e1;
  padding: 0.85rem;
  border-radius: 6px;
  font-weight: 600;
  cursor: pointer;
  text-align: left;
  transition: all 0.2s;
}
.btn-secondary:hover { background: #f1f5f9; color: #0f172a; }
</style>
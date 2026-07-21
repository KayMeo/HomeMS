<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue';

const smartLockLocked = ref(true);
const livingRoomLight = ref(false);
const temperature = ref(24);
const powerUsage = ref(1.2); // Kilowatts
const isSyncing = ref(false);

let intervalId: any = null;

// Simulate live data fluctuations from an active ESP32 sensor cluster
const startSimulation = () => {
  intervalId = setInterval(() => {
    // Fluctuating energy consumption based on appliances toggled
    const baseConsumption = livingRoomLight.value ? 0.8 : 0.2;
    const acConsumption = temperature.value < 22 ? 1.5 : 0.6;
    powerUsage.value = Number((baseConsumption + acConsumption + Math.random() * 0.15).toFixed(2));
  }, 3000);
};

const handleLockToggle = () => {
  isSyncing.value = true;
  setTimeout(() => {
    smartLockLocked.value = !smartLockLocked.value;
    isSyncing.value = false;
  }, 800); // Mimics network latency to the micro-controller
};

onMounted(() => {
  startSimulation();
});

onUnmounted(() => {
  if (intervalId) clearInterval(intervalId);
});
</script>

<template>
  <div class="iot-panel">
    <div class="iot-header">
      <h4>⚡ Live SmartHome Hardware Status (ESP32 Node)</h4>
      <span class="pulse-indicator" :class="{ syncing: isSyncing }">
        {{ isSyncing ? 'Sending Frame...' : 'Connected (Live)' }}
      </span>
    </div>

    <div class="metrics-row">
      <div class="metric-box">
        <span class="icon">🔌</span>
        <div class="val">{{ powerUsage }} kW/h</div>
        <div class="lbl">Real-time Power Load</div>
      </div>
      <div class="metric-box">
        <span class="icon">🌡️</span>
        <div class="val">{{ temperature }}°C</div>
        <div class="lbl">Ambient Temperature</div>
      </div>
    </div>

    <div class="controls-grid">
      <!-- Smart Lock Control -->
      <div class="control-card">
        <div class="control-info">
          <h5>Smart Deadbolt</h5>
          <p>{{ smartLockLocked ? 'Securely Locked' : 'Unlocked (Access Granted)' }}</p>
        </div>
        <button 
          @click="handleLockToggle" 
          class="btn-toggle" 
          :class="{ active: !smartLockLocked, disabled: isSyncing }"
        >
          {{ smartLockLocked ? 'Unlock Door' : 'Lock Door' }}
        </button>
      </div>

      <!-- Living Room Light Control -->
      <div class="control-card">
        <div class="control-info">
          <h5>Main Relay Switch</h5>
          <p>{{ livingRoomLight ? 'Light is ON' : 'Light is OFF' }}</p>
        </div>
        <button 
          @click="livingRoomLight = !livingRoomLight" 
          class="btn-toggle" 
          :class="{ active: livingRoomLight }"
        >
          {{ livingRoomLight ? 'Switch Off' : 'Switch On' }}
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.iot-panel { background: #1e293b; color: white; padding: 1.5rem; border-radius: 12px; box-shadow: 0 4px 15px rgba(0,0,0,0.15); margin-top: 1.5rem; }
.iot-header { display: flex; justify-content: space-between; align-items: center; border-bottom: 1px solid #334155; padding-bottom: 0.75rem; margin-bottom: 1.25rem; }
.iot-header h4 { margin: 0; font-size: 1rem; color: #cbd5e1; }
.pulse-indicator { font-size: 0.75rem; font-weight: bold; padding: 0.2rem 0.5rem; border-radius: 20px; background: #10b981; }
.pulse-indicator.syncing { background: #3b82f6; animation: pulse 1s infinite alternate; }

.metrics-row { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; margin-bottom: 1.5rem; }
.metric-box { background: #0f172a; padding: 1rem; border-radius: 8px; text-align: center; border: 1px solid #334155; }
.metric-box .icon { font-size: 1.5rem; margin-bottom: 0.25rem; display: block; }
.metric-box .val { font-size: 1.4rem; font-weight: bold; color: #f8fafc; }
.metric-box .lbl { font-size: 0.75rem; color: #94a3b8; margin-top: 0.25rem; }

.controls-grid { display: flex; flex-direction: column; gap: 0.75rem; }
.control-card { display: flex; justify-content: space-between; align-items: center; background: #334155; padding: 0.85rem; border-radius: 8px; }
.control-info h5 { margin: 0; font-size: 0.9rem; color: #f8fafc; }
.control-info p { margin: 0.15rem 0 0 0; font-size: 0.75rem; color: #cbd5e1; }
.btn-toggle { background: #475569; color: white; border: none; padding: 0.5rem 1rem; border-radius: 6px; font-weight: bold; font-size: 0.8rem; cursor: pointer; transition: all 0.2s; }
.btn-toggle.active { background: #10b981; }
.btn-toggle.disabled { opacity: 0.5; pointer-events: none; }

@keyframes pulse {
  0% { opacity: 0.6; }
  100% { opacity: 1; }
}
</style>
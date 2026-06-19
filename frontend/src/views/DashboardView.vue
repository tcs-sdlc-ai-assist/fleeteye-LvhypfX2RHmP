<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue';
import { useVehiclesStore } from '@/stores/vehicles';
import { useTripsStore } from '@/stores/trips';
import { useAlertsStore } from '@/stores/alerts';
import { usePositionsStore } from '@/stores/positions';
import { useAuthStore } from '@/stores/auth';
import {
  createConnection,
  onPosition,
  onTripUpdate,
  onAlert,
  startConnection,
  stopConnection,
} from '@/api/signalr';
import type { HubConnection } from '@microsoft/signalr';
import LiveMap from '@/components/LiveMap.vue';
import AlertFeed from '@/components/AlertFeed.vue';

const vehiclesStore = useVehiclesStore();
const tripsStore = useTripsStore();
const alertsStore = useAlertsStore();
const positionsStore = usePositionsStore();
const authStore = useAuthStore();

const connectionError = ref<string | null>(null);
let hubConnection: HubConnection | null = null;

const totalVehicles = computed<number>(() => vehiclesStore.vehicles.length);
const activeTrips = computed<number>(
  () => tripsStore.trips.filter((t) => t.status !== 'Completed').length,
);
const alertCount = computed<number>(() => alertsStore.alerts.length);

async function initSignalR(): Promise<void> {
  if (!authStore.token) {
    return;
  }
  try {
    hubConnection = createConnection(authStore.token);
    authStore.setHubConnection(hubConnection);

    onPosition(hubConnection, (pos) => {
      positionsStore.updatePosition(pos);
      vehiclesStore.updateVehiclePosition(pos.vehicleId, pos);
    });

    onTripUpdate(hubConnection, (trip) => {
      tripsStore.handleTripUpdate(trip);
    });

    onAlert(hubConnection, (alert) => {
      alertsStore.addAlert(alert);
    });

    await startConnection(hubConnection);
    connectionError.value = null;
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to connect to real-time feed';
    connectionError.value = message;
  }
}

onMounted(async () => {
  try {
    await vehiclesStore.fetchVehicles();
  } catch {
    // error is captured in the store
  }
  await initSignalR();
});

onUnmounted(async () => {
  if (hubConnection) {
    try {
      await stopConnection(hubConnection);
    } catch {
      // connection may already be stopped
    }
    hubConnection = null;
  }
});
</script>

<template>
  <div class="dashboard">
    <header class="dashboard-header">
      <h1 class="dashboard-title">Dashboard</h1>
      <div
        v-if="connectionError"
        class="connection-error"
        role="alert"
        aria-live="assertive"
      >
        <svg
          width="16"
          height="16"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="2"
          stroke-linecap="round"
          stroke-linejoin="round"
          aria-hidden="true"
        >
          <path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z" />
          <line x1="12" y1="9" x2="12" y2="13" />
          <line x1="12" y1="17" x2="12.01" y2="17" />
        </svg>
        <span>{{ connectionError }}</span>
      </div>
    </header>

    <div class="kpi-row">
      <div class="kpi-card">
        <div class="kpi-icon kpi-icon--vehicles" aria-hidden="true">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <rect x="1" y="3" width="15" height="13" rx="2" />
            <polygon points="16 8 20 8 23 11 23 16 16 16 16 8" />
            <circle cx="5.5" cy="18.5" r="2.5" />
            <circle cx="18.5" cy="18.5" r="2.5" />
          </svg>
        </div>
        <div class="kpi-content">
          <span class="kpi-value">{{ totalVehicles }}</span>
          <span class="kpi-label">Total Vehicles</span>
        </div>
      </div>

      <div class="kpi-card">
        <div class="kpi-icon kpi-icon--trips" aria-hidden="true">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M12 22s-8-4.5-8-11.8A8 8 0 0 1 12 2a8 8 0 0 1 8 8.2c0 7.3-8 11.8-8 11.8z" />
            <circle cx="12" cy="10" r="3" />
          </svg>
        </div>
        <div class="kpi-content">
          <span class="kpi-value">{{ activeTrips }}</span>
          <span class="kpi-label">Active Trips</span>
        </div>
      </div>

      <div class="kpi-card">
        <div class="kpi-icon kpi-icon--alerts" aria-hidden="true">
          <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9" />
            <path d="M13.73 21a2 2 0 0 1-3.46 0" />
          </svg>
        </div>
        <div class="kpi-content">
          <span class="kpi-value">{{ alertCount }}</span>
          <span class="kpi-label">Alerts</span>
        </div>
      </div>
    </div>

    <div class="dashboard-grid">
      <div class="map-area">
        <LiveMap />
      </div>
      <div class="feed-area">
        <AlertFeed />
      </div>
    </div>

    <div
      v-if="vehiclesStore.loading"
      class="loading-overlay"
      role="status"
      aria-live="polite"
    >
      <svg
        class="spinner"
        width="32"
        height="32"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="2"
        aria-hidden="true"
      >
        <path d="M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83" />
      </svg>
      <span>Loading vehicles...</span>
    </div>
  </div>
</template>

<style scoped>
.dashboard {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
  padding: 1.5rem;
}

.dashboard-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  flex-wrap: wrap;
  gap: 0.75rem;
}

.dashboard-title {
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--color-neutral-900, #0f172a);
  margin: 0;
}

.connection-error {
  display: flex;
  align-items: center;
  gap: 0.375rem;
  padding: 0.375rem 0.75rem;
  background: var(--color-warning-light, #fffbeb);
  color: var(--color-warning, #d97706);
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.8125rem;
}

.kpi-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1rem;
}

.kpi-card {
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 1.25rem;
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  transition: box-shadow 0.2s ease;
}

.kpi-card:hover {
  box-shadow: var(--shadow-card-hover, 0 4px 6px rgba(0, 0, 0, 0.1));
}

.kpi-icon {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 48px;
  height: 48px;
  border-radius: var(--radius-md, 0.5rem);
  flex-shrink: 0;
}

.kpi-icon--vehicles {
  background: var(--color-primary-100, #dbeafe);
  color: var(--color-primary-600, #2563eb);
}

.kpi-icon--trips {
  background: var(--color-success-light, #dcfce7);
  color: var(--color-success, #16a34a);
}

.kpi-icon--alerts {
  background: var(--color-warning-light, #fffbeb);
  color: var(--color-warning, #d97706);
}

.kpi-content {
  display: flex;
  flex-direction: column;
}

.kpi-value {
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--color-neutral-900, #0f172a);
  line-height: 1.2;
}

.kpi-label {
  font-size: 0.8125rem;
  color: var(--color-neutral-500, #64748b);
  margin-top: 0.125rem;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: 1fr 360px;
  gap: 1.5rem;
  min-height: 480px;
}

.map-area {
  min-height: 400px;
  border-radius: var(--radius-lg, 0.75rem);
  overflow: hidden;
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
}

.feed-area {
  min-height: 400px;
  max-height: 600px;
  overflow-y: auto;
}

.loading-overlay {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
  padding: 2rem;
  color: var(--color-neutral-500, #64748b);
  font-size: 0.875rem;
}

.spinner {
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}

@media (max-width: 1024px) {
  .dashboard-grid {
    grid-template-columns: 1fr;
  }

  .feed-area {
    max-height: 300px;
  }
}

@media (max-width: 640px) {
  .dashboard {
    padding: 1rem;
  }

  .kpi-row {
    grid-template-columns: 1fr;
  }
}
</style>

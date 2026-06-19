<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { useTripsStore } from '@/stores/trips';
import { getDriverTrips, updateDriverTripStatus } from '@/api/client';
import { TripStatus } from '@/types';
import type { Trip } from '@/types';

const authStore = useAuthStore();
const tripsStore = useTripsStore();

const loading = ref<boolean>(false);
const error = ref<string | null>(null);
const successMessage = ref<string | null>(null);
const locationSharing = ref<boolean>(false);
const updatingTripId = ref<string | null>(null);

const driverName = computed<string>(() => {
  if (!authStore.user) {
    return 'Driver';
  }
  return authStore.user.email.split('@')[0] ?? 'Driver';
});

const driverId = computed<string>(() => authStore.user?.id ?? '');

const driverTrips = computed<Trip[]>(() => tripsStore.trips);

interface StatusAction {
  label: string;
  nextStatus: TripStatus;
}

const statusActionMap: Record<string, StatusAction[]> = {
  [TripStatus.Assigned]: [{ label: 'Start Trip', nextStatus: TripStatus.Started }],
  [TripStatus.Started]: [{ label: 'Mark In Progress', nextStatus: TripStatus.InProgress }],
  [TripStatus.InProgress]: [{ label: 'Complete Trip', nextStatus: TripStatus.Completed }],
};

const statusBadgeVariants: Record<string, string> = {
  [TripStatus.Assigned]: 'badge--assigned',
  [TripStatus.Started]: 'badge--started',
  [TripStatus.InProgress]: 'badge--inprogress',
  [TripStatus.Completed]: 'badge--completed',
};

function getBadgeClass(status: string): string {
  return statusBadgeVariants[status] ?? '';
}

function getActions(status: string): StatusAction[] {
  return statusActionMap[status] ?? [];
}

function formatEta(eta?: string): string {
  if (!eta) {
    return 'N/A';
  }
  try {
    return new Date(eta).toLocaleString();
  } catch {
    return eta;
  }
}

onMounted(async () => {
  if (!driverId.value) {
    return;
  }
  loading.value = true;
  error.value = null;
  try {
    const trips = await getDriverTrips(driverId.value);
    trips.forEach((trip) => {
      tripsStore.handleTripUpdate(trip);
    });
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to load trips';
    error.value = message;
  } finally {
    loading.value = false;
  }
});

async function handleStatusUpdate(tripId: string, nextStatus: TripStatus): Promise<void> {
  if (!driverId.value) {
    return;
  }
  error.value = null;
  successMessage.value = null;
  updatingTripId.value = tripId;
  try {
    const updated = await updateDriverTripStatus(driverId.value, tripId, nextStatus);
    tripsStore.handleTripUpdate(updated);
    successMessage.value = `Trip updated to ${nextStatus}.`;
    setTimeout(() => {
      successMessage.value = null;
    }, 3000);
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to update trip';
    error.value = message;
  } finally {
    updatingTripId.value = null;
  }
}
</script>

<template>
  <div class="driver-view">
    <header class="driver-header">
      <h1 class="driver-greeting">
        <svg
          width="24"
          height="24"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          stroke-width="2"
          stroke-linecap="round"
          stroke-linejoin="round"
          aria-hidden="true"
        >
          <path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2" />
          <circle cx="12" cy="7" r="4" />
        </svg>
        Hello, {{ driverName }}
      </h1>
    </header>

    <div
      v-if="error"
      class="driver-alert driver-alert--error"
      role="alert"
      aria-live="assertive"
    >
      <svg
        width="20"
        height="20"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="2"
        stroke-linecap="round"
        stroke-linejoin="round"
        aria-hidden="true"
      >
        <circle cx="12" cy="12" r="10" />
        <line x1="15" y1="9" x2="9" y2="15" />
        <line x1="9" y1="9" x2="15" y2="15" />
      </svg>
      <span>{{ error }}</span>
    </div>

    <div
      v-if="successMessage"
      class="driver-alert driver-alert--success"
      role="status"
      aria-live="polite"
    >
      <svg
        width="20"
        height="20"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="2"
        stroke-linecap="round"
        stroke-linejoin="round"
        aria-hidden="true"
      >
        <path d="M22 11.08V12a10 10 0 1 1-5.93-9.14" />
        <polyline points="22 4 12 14.01 9 11.01" />
      </svg>
      <span>{{ successMessage }}</span>
    </div>

    <div class="location-toggle">
      <label for="location-sharing" class="toggle-label">
        <input
          id="location-sharing"
          v-model="locationSharing"
          type="checkbox"
          class="toggle-input"
        />
        <span class="toggle-switch" :class="{ 'toggle-switch--active': locationSharing }">
          <span class="toggle-knob" />
        </span>
        <span class="toggle-text">Location Sharing {{ locationSharing ? 'On' : 'Off' }}</span>
      </label>
    </div>

    <div v-if="loading" class="loading-state" role="status" aria-live="polite">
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
      <span>Loading your trips...</span>
    </div>

    <div v-else-if="driverTrips.length === 0" class="empty-state">
      <svg
        width="48"
        height="48"
        viewBox="0 0 24 24"
        fill="none"
        stroke="currentColor"
        stroke-width="1.5"
        stroke-linecap="round"
        stroke-linejoin="round"
        aria-hidden="true"
      >
        <rect x="2" y="7" width="20" height="14" rx="2" ry="2" />
        <path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16" />
      </svg>
      <p>No trips assigned to you yet.</p>
    </div>

    <div v-else class="trip-cards">
      <article
        v-for="trip in driverTrips"
        :key="trip.id"
        class="trip-card"
      >
        <div class="trip-card-header">
          <span class="trip-badge" :class="getBadgeClass(trip.status)" role="status">
            {{ trip.status }}
          </span>
        </div>

        <div class="trip-card-body">
          <div class="trip-route">
            <div class="route-point">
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
                <circle cx="12" cy="12" r="3" />
              </svg>
              <div>
                <span class="route-label">Origin</span>
                <span class="route-value">{{ trip.origin }}</span>
              </div>
            </div>
            <div class="route-line" aria-hidden="true" />
            <div class="route-point">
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
                <path d="M12 22s-8-4.5-8-11.8A8 8 0 0 1 12 2a8 8 0 0 1 8 8.2c0 7.3-8 11.8-8 11.8z" />
                <circle cx="12" cy="10" r="3" />
              </svg>
              <div>
                <span class="route-label">Destination</span>
                <span class="route-value">{{ trip.destination }}</span>
              </div>
            </div>
          </div>

          <div class="trip-meta">
            <div class="meta-item">
              <span class="meta-label">ETA</span>
              <span class="meta-value">{{ formatEta(trip.eta) }}</span>
            </div>
          </div>
        </div>

        <div v-if="getActions(trip.status).length > 0" class="trip-card-actions">
          <button
            v-for="action in getActions(trip.status)"
            :key="action.nextStatus"
            type="button"
            class="action-button"
            :disabled="updatingTripId === trip.id"
            @click="handleStatusUpdate(trip.id, action.nextStatus)"
          >
            <svg
              v-if="updatingTripId === trip.id"
              class="spinner"
              width="16"
              height="16"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              aria-hidden="true"
            >
              <path d="M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83" />
            </svg>
            {{ action.label }}
          </button>
        </div>
      </article>
    </div>
  </div>
</template>

<style scoped>
.driver-view {
  max-width: 480px;
  margin: 0 auto;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.driver-header {
  margin-bottom: 0.25rem;
}

.driver-greeting {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  font-size: 1.25rem;
  font-weight: 700;
  color: var(--color-neutral-900, #0f172a);
  margin: 0;
}

.driver-alert {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1rem;
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
}

.driver-alert--error {
  background: var(--color-error-light, #fef2f2);
  color: var(--color-error, #dc2626);
}

.driver-alert--success {
  background: var(--color-success-light, #dcfce7);
  color: var(--color-success, #16a34a);
}

.location-toggle {
  padding: 0.75rem 1rem;
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
}

.toggle-label {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  cursor: pointer;
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-700, #334155);
}

.toggle-input {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}

.toggle-switch {
  position: relative;
  display: inline-block;
  width: 44px;
  height: 24px;
  background: var(--color-neutral-300, #cbd5e1);
  border-radius: 12px;
  transition: background-color 0.2s ease;
  flex-shrink: 0;
}

.toggle-switch--active {
  background: var(--color-primary-600, #2563eb);
}

.toggle-knob {
  position: absolute;
  top: 2px;
  left: 2px;
  width: 20px;
  height: 20px;
  background: #ffffff;
  border-radius: 50%;
  transition: transform 0.2s ease;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.2);
}

.toggle-switch--active .toggle-knob {
  transform: translateX(20px);
}

.toggle-input:focus-visible + .toggle-switch {
  outline: 2px solid var(--color-primary-500, #3b82f6);
  outline-offset: 2px;
}

.toggle-text {
  user-select: none;
}

.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  padding: 3rem 1rem;
  color: var(--color-neutral-500, #64748b);
  font-size: 0.875rem;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  padding: 3rem 1rem;
  color: var(--color-neutral-500, #64748b);
  text-align: center;
}

.empty-state p {
  margin: 0;
  font-size: 0.875rem;
}

.trip-cards {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.trip-card {
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  overflow: hidden;
  transition: box-shadow 0.2s ease;
}

.trip-card:hover {
  box-shadow: var(--shadow-card-hover, 0 4px 6px rgba(0, 0, 0, 0.1));
}

.trip-card-header {
  padding: 0.75rem 1rem 0;
  display: flex;
  justify-content: flex-end;
}

.trip-badge {
  display: inline-block;
  padding: 0.25rem 0.625rem;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.025em;
}

.badge--assigned {
  background: var(--color-info-light, #dbeafe);
  color: var(--color-info, #2563eb);
}

.badge--started {
  background: var(--color-warning-light, #fffbeb);
  color: var(--color-warning, #d97706);
}

.badge--inprogress {
  background: var(--color-primary-100, #dbeafe);
  color: var(--color-primary-700, #1d4ed8);
}

.badge--completed {
  background: var(--color-success-light, #dcfce7);
  color: var(--color-success, #16a34a);
}

.trip-card-body {
  padding: 0.75rem 1rem 1rem;
}

.trip-route {
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
  margin-bottom: 0.75rem;
}

.route-point {
  display: flex;
  align-items: flex-start;
  gap: 0.5rem;
}

.route-point svg {
  flex-shrink: 0;
  margin-top: 0.125rem;
  color: var(--color-primary-500, #3b82f6);
}

.route-label {
  display: block;
  font-size: 0.6875rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  color: var(--color-neutral-500, #64748b);
}

.route-value {
  display: block;
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-800, #1e293b);
}

.route-line {
  width: 2px;
  height: 16px;
  background: var(--color-neutral-200, #e2e8f0);
  margin-left: 7px;
}

.trip-meta {
  display: flex;
  gap: 1rem;
}

.meta-item {
  display: flex;
  flex-direction: column;
}

.meta-label {
  font-size: 0.6875rem;
  text-transform: uppercase;
  letter-spacing: 0.05em;
  color: var(--color-neutral-500, #64748b);
}

.meta-value {
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-800, #1e293b);
}

.trip-card-actions {
  display: flex;
  gap: 0.5rem;
  padding: 0.75rem 1rem;
  border-top: 1px solid var(--color-neutral-100, #f1f5f9);
}

.action-button {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.375rem;
  flex: 1;
  padding: 0.75rem 1rem;
  background: var(--color-primary-600, #2563eb);
  color: #ffffff;
  border: none;
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.15s ease, box-shadow 0.15s ease;
  min-height: 48px;
}

.action-button:hover:not(:disabled) {
  background: var(--color-primary-700, #1d4ed8);
  box-shadow: var(--shadow-card-hover, 0 4px 6px rgba(0, 0, 0, 0.1));
}

.action-button:focus-visible {
  outline: 2px solid var(--color-primary-500, #3b82f6);
  outline-offset: 2px;
}

.action-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.spinner {
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}
</style>

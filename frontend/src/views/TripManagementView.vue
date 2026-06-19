<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useTripsStore } from '@/stores/trips';
import { useVehiclesStore } from '@/stores/vehicles';
import RoleGuard from '@/components/RoleGuard.vue';
import TripForm from '@/components/TripForm.vue';
import TripList from '@/components/TripList.vue';
import type { Driver, TripCreateRequest } from '@/types';

const tripsStore = useTripsStore();
const vehiclesStore = useVehiclesStore();

const pageError = ref<string | null>(null);
const successMessage = ref<string | null>(null);

const drivers = ref<Driver[]>([]);

const vehicles = computed(() => vehiclesStore.vehicles);
const trips = computed(() => tripsStore.trips);

onMounted(async () => {
  try {
    await vehiclesStore.fetchVehicles();
  } catch {
    // error captured in store
  }
});

async function handleFormSubmit(data: TripCreateRequest): Promise<void> {
  pageError.value = null;
  successMessage.value = null;
  try {
    await tripsStore.createTrip(data);
    successMessage.value = 'Trip created successfully.';
    clearSuccessAfterDelay();
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to create trip';
    pageError.value = message;
  }
}

async function handleStatusUpdate(payload: { tripId: string; status: string }): Promise<void> {
  pageError.value = null;
  successMessage.value = null;
  try {
    await tripsStore.updateTripStatus(payload.tripId, payload.status);
    successMessage.value = 'Trip status updated.';
    clearSuccessAfterDelay();
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to update trip status';
    pageError.value = message;
  }
}

function clearSuccessAfterDelay(): void {
  setTimeout(() => {
    successMessage.value = null;
  }, 3000);
}
</script>

<template>
  <RoleGuard :allowed-roles="['dispatcher', 'manager']">
    <div class="trip-management">
      <header class="page-header">
        <h1 class="page-title">Trip Management</h1>
      </header>

      <div
        v-if="pageError"
        class="page-alert page-alert--error"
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
        <span>{{ pageError }}</span>
      </div>

      <div
        v-if="successMessage"
        class="page-alert page-alert--success"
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

      <div class="trip-layout">
        <section class="trip-form-section">
          <h2 class="section-title">Create Trip</h2>
          <TripForm
            :vehicles="vehicles"
            :drivers="drivers"
            @submit="handleFormSubmit"
          />
        </section>

        <section class="trip-list-section">
          <h2 class="section-title">Trips</h2>
          <TripList
            :trips="trips"
            @update-status="handleStatusUpdate"
          />
        </section>
      </div>
    </div>

    <template #fallback>
      <div class="access-denied">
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
          <rect x="3" y="11" width="18" height="11" rx="2" ry="2" />
          <path d="M7 11V7a5 5 0 0 1 10 0v4" />
        </svg>
        <h2>Access Denied</h2>
        <p>You do not have permission to view this page.</p>
      </div>
    </template>
  </RoleGuard>
</template>

<style scoped>
.trip-management {
  padding: 1.5rem;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.page-title {
  font-size: 1.5rem;
  font-weight: 700;
  color: var(--color-neutral-900, #0f172a);
  margin: 0;
}

.page-alert {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.75rem 1rem;
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
}

.page-alert--error {
  background: var(--color-error-light, #fef2f2);
  color: var(--color-error, #dc2626);
}

.page-alert--success {
  background: var(--color-success-light, #dcfce7);
  color: var(--color-success, #16a34a);
}

.trip-layout {
  display: grid;
  grid-template-columns: 400px 1fr;
  gap: 1.5rem;
  align-items: start;
}

.section-title {
  font-size: 1.125rem;
  font-weight: 600;
  color: var(--color-neutral-800, #1e293b);
  margin: 0 0 1rem;
}

.trip-form-section,
.trip-list-section {
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  padding: 1.5rem;
}

.access-denied {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 4rem 2rem;
  text-align: center;
  color: var(--color-neutral-500, #64748b);
}

.access-denied h2 {
  margin: 1rem 0 0.5rem;
  color: var(--color-neutral-700, #334155);
}

.access-denied p {
  margin: 0;
}

@media (max-width: 900px) {
  .trip-layout {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 640px) {
  .trip-management {
    padding: 1rem;
  }
}
</style>

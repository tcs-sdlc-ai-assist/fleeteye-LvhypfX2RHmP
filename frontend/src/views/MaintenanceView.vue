<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useMaintenanceStore } from '@/stores/maintenance';
import { useVehiclesStore } from '@/stores/vehicles';
import RoleGuard from '@/components/RoleGuard.vue';
import MaintenanceForm from '@/components/MaintenanceForm.vue';
import MaintenanceList from '@/components/MaintenanceList.vue';
import ServiceRecordForm from '@/components/ServiceRecordForm.vue';
import type { MaintenancePlanCreateRequest, ServiceRecordCreateRequest } from '@/types';

const maintenanceStore = useMaintenanceStore();
const vehiclesStore = useVehiclesStore();

const activeTab = ref<'plans' | 'service'>('plans');
const pageError = ref<string | null>(null);
const successMessage = ref<string | null>(null);

const plans = computed(() => maintenanceStore.plans);
const vehicles = computed(() => vehiclesStore.vehicles);

const tabItems: { key: 'plans' | 'service'; label: string }[] = [
  { key: 'plans', label: 'Maintenance Plans' },
  { key: 'service', label: 'Service Records' },
];

onMounted(async () => {
  try {
    await Promise.all([
      maintenanceStore.fetchPlans(),
      vehiclesStore.fetchVehicles(),
    ]);
  } catch {
    // errors captured in stores
  }
});

function switchTab(tab: 'plans' | 'service'): void {
  activeTab.value = tab;
  pageError.value = null;
  successMessage.value = null;
}

function clearSuccessAfterDelay(): void {
  setTimeout(() => {
    successMessage.value = null;
  }, 3000);
}

async function handlePlanSubmit(data: MaintenancePlanCreateRequest): Promise<void> {
  pageError.value = null;
  successMessage.value = null;
  try {
    await maintenanceStore.createPlan(data);
    successMessage.value = 'Maintenance plan created successfully.';
    clearSuccessAfterDelay();
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to create maintenance plan';
    pageError.value = message;
  }
}

async function handleServiceSubmit(data: ServiceRecordCreateRequest): Promise<void> {
  pageError.value = null;
  successMessage.value = null;
  try {
    await maintenanceStore.createServiceRecord(data);
    successMessage.value = 'Service record logged successfully.';
    clearSuccessAfterDelay();
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to log service record';
    pageError.value = message;
  }
}
</script>

<template>
  <RoleGuard :allowed-roles="['manager']">
    <div class="maintenance-page">
      <header class="page-header">
        <h1 class="page-title">Maintenance</h1>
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

      <nav class="tabs" role="tablist" aria-label="Maintenance sections">
        <button
          v-for="tab in tabItems"
          :key="tab.key"
          type="button"
          role="tab"
          class="tab-button"
          :class="{ 'tab-button--active': activeTab === tab.key }"
          :aria-selected="activeTab === tab.key"
          :aria-controls="`panel-${tab.key}`"
          :id="`tab-${tab.key}`"
          @click="switchTab(tab.key)"
        >
          {{ tab.label }}
        </button>
      </nav>

      <div
        v-if="maintenanceStore.loading"
        class="loading-state"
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
        <span>Loading...</span>
      </div>

      <template v-else>
        <div
          v-show="activeTab === 'plans'"
          id="panel-plans"
          role="tabpanel"
          aria-labelledby="tab-plans"
          class="tab-panel"
        >
          <div class="panel-layout">
            <section class="form-section">
              <h2 class="section-title">New Maintenance Plan</h2>
              <MaintenanceForm
                :vehicles="vehicles"
                @submit="handlePlanSubmit"
              />
            </section>

            <section class="list-section">
              <h2 class="section-title">Existing Plans</h2>
              <MaintenanceList :plans="plans" />
            </section>
          </div>
        </div>

        <div
          v-show="activeTab === 'service'"
          id="panel-service"
          role="tabpanel"
          aria-labelledby="tab-service"
          class="tab-panel"
        >
          <section class="form-section form-section--centered">
            <h2 class="section-title">Log Service Record</h2>
            <ServiceRecordForm
              :vehicles="vehicles"
              @submit="handleServiceSubmit"
            />
          </section>
        </div>
      </template>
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
.maintenance-page {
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

.tabs {
  display: flex;
  gap: 0;
  border-bottom: 2px solid var(--color-neutral-200, #e2e8f0);
}

.tab-button {
  padding: 0.75rem 1.25rem;
  background: none;
  border: none;
  border-bottom: 2px solid transparent;
  margin-bottom: -2px;
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-500, #64748b);
  cursor: pointer;
  transition: color 0.15s ease, border-color 0.15s ease;
}

.tab-button:hover {
  color: var(--color-neutral-700, #334155);
}

.tab-button:focus-visible {
  outline: 2px solid var(--color-primary-500, #3b82f6);
  outline-offset: -2px;
}

.tab-button--active {
  color: var(--color-primary-600, #2563eb);
  border-bottom-color: var(--color-primary-600, #2563eb);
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

.tab-panel {
  min-height: 200px;
}

.panel-layout {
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

.form-section,
.list-section {
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  padding: 1.5rem;
}

.form-section--centered {
  max-width: 500px;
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

.spinner {
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}

@media (max-width: 900px) {
  .panel-layout {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 640px) {
  .maintenance-page {
    padding: 1rem;
  }
}
</style>

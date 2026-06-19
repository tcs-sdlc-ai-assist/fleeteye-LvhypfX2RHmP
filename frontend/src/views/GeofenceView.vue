<script setup lang="ts">
import { ref, computed, onMounted } from 'vue';
import { useGeofencesStore } from '@/stores/geofences';
import RoleGuard from '@/components/RoleGuard.vue';
import GeofenceEditor from '@/components/GeofenceEditor.vue';
import GeofenceList from '@/components/GeofenceList.vue';
import type { GeofenceCreateRequest } from '@/types';

const geofencesStore = useGeofencesStore();

const pageError = ref<string | null>(null);
const successMessage = ref<string | null>(null);

const geofences = computed(() => geofencesStore.geofences);

onMounted(async () => {
  try {
    await geofencesStore.fetchGeofences();
  } catch {
    // error captured in store
  }
});

async function handleEditorSubmit(data: GeofenceCreateRequest): Promise<void> {
  pageError.value = null;
  successMessage.value = null;
  try {
    await geofencesStore.createGeofence(data);
    successMessage.value = 'Geofence created successfully.';
    setTimeout(() => {
      successMessage.value = null;
    }, 3000);
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to create geofence';
    pageError.value = message;
  }
}
</script>

<template>
  <RoleGuard :allowed-roles="['manager']">
    <div class="geofence-page">
      <header class="page-header">
        <h1 class="page-title">Geofence Management</h1>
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

      <div
        v-if="geofencesStore.loading"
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
        <span>Loading geofences...</span>
      </div>

      <div v-else class="geofence-layout">
        <section class="editor-section">
          <h2 class="section-title">Create Geofence</h2>
          <GeofenceEditor @submit="handleEditorSubmit" />
        </section>

        <section class="list-section">
          <h2 class="section-title">Geofences</h2>
          <GeofenceList :geofences="geofences" />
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
.geofence-page {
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

.loading-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  padding: 3rem 1rem;
  color: var(--color-neutral-500, #64748b);
  font-size: 0.875rem;
}

.geofence-layout {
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

.editor-section,
.list-section {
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

.spinner {
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}

@media (max-width: 900px) {
  .geofence-layout {
    grid-template-columns: 1fr;
  }
}

@media (max-width: 640px) {
  .geofence-page {
    padding: 1rem;
  }
}
</style>

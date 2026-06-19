<script setup lang="ts">
import { ref, computed } from 'vue';
import { useReportsStore } from '@/stores/reports';
import RoleGuard from '@/components/RoleGuard.vue';
import ReportChart from '@/components/ReportChart.vue';

const reportsStore = useReportsStore();

const selectedDate = ref<string>('');
const pageError = ref<string | null>(null);

const currentReport = computed(() => reportsStore.currentReport);
const loading = computed(() => reportsStore.loading);

function getTodayIso(): string {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

async function handleGenerateReport(): Promise<void> {
  if (!selectedDate.value) {
    pageError.value = 'Please select a date.';
    return;
  }
  pageError.value = null;
  try {
    await reportsStore.fetchReport(selectedDate.value);
  } catch (err: unknown) {
    const message = err instanceof Error ? err.message : 'Failed to generate report';
    pageError.value = message;
  }
}
</script>

<template>
  <RoleGuard :allowed-roles="['manager']">
    <div class="reports-page">
      <header class="page-header">
        <h1 class="page-title">Reports</h1>
      </header>

      <div
        v-if="pageError || reportsStore.error"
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
        <span>{{ pageError || reportsStore.error }}</span>
      </div>

      <div class="controls-card">
        <div class="controls-row">
          <div class="date-field">
            <label for="report-date" class="field-label">
              Report Date
              <span class="required-marker" aria-hidden="true">*</span>
            </label>
            <input
              id="report-date"
              v-model="selectedDate"
              type="date"
              class="date-input"
              :max="getTodayIso()"
              aria-required="true"
              :disabled="loading"
            />
          </div>

          <button
            type="button"
            class="generate-button"
            :disabled="loading || !selectedDate"
            @click="handleGenerateReport"
          >
            <svg
              v-if="loading"
              class="spinner"
              width="20"
              height="20"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
              aria-hidden="true"
            >
              <path d="M12 2v4M12 18v4M4.93 4.93l2.83 2.83M16.24 16.24l2.83 2.83M2 12h4M18 12h4M4.93 19.07l2.83-2.83M16.24 7.76l2.83-2.83" />
            </svg>
            <svg
              v-else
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
              <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z" />
              <polyline points="14 2 14 8 20 8" />
              <line x1="16" y1="13" x2="8" y2="13" />
              <line x1="16" y1="17" x2="8" y2="17" />
              <polyline points="10 9 9 9 8 9" />
            </svg>
            <span>{{ loading ? 'Generating...' : 'Generate Report' }}</span>
          </button>
        </div>
      </div>

      <div v-if="!currentReport && !loading" class="empty-state">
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
          <path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z" />
          <polyline points="14 2 14 8 20 8" />
          <line x1="16" y1="13" x2="8" y2="13" />
          <line x1="16" y1="17" x2="8" y2="17" />
          <polyline points="10 9 9 9 8 9" />
        </svg>
        <p>Select a date and click "Generate Report" to view utilization data.</p>
      </div>

      <div v-if="currentReport" class="report-section">
        <ReportChart :report="currentReport" />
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
.reports-page {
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

.controls-card {
  background: #ffffff;
  border-radius: var(--radius-lg, 0.75rem);
  box-shadow: var(--shadow-card, 0 1px 3px rgba(0, 0, 0, 0.1), 0 1px 2px rgba(0, 0, 0, 0.06));
  padding: 1.5rem;
}

.controls-row {
  display: flex;
  align-items: flex-end;
  gap: 1rem;
  flex-wrap: wrap;
}

.date-field {
  display: flex;
  flex-direction: column;
  gap: 0.375rem;
}

.field-label {
  font-size: 0.875rem;
  font-weight: 500;
  color: var(--color-neutral-700, #334155);
}

.required-marker {
  color: var(--color-error, #dc2626);
  margin-left: 0.125rem;
}

.date-input {
  padding: 0.625rem 0.75rem;
  border: 1px solid var(--color-neutral-300, #cbd5e1);
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  color: var(--color-neutral-900, #0f172a);
  background: #ffffff;
  outline: none;
  transition: border-color 0.15s ease, box-shadow 0.15s ease;
  min-width: 200px;
}

.date-input:focus {
  border-color: var(--color-primary-500, #3b82f6);
  box-shadow: 0 0 0 3px var(--color-primary-100, rgba(59, 130, 246, 0.15));
}

.date-input:disabled {
  background: var(--color-neutral-100, #f1f5f9);
  cursor: not-allowed;
}

.generate-button {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.625rem 1.25rem;
  background: var(--color-primary-600, #2563eb);
  color: #ffffff;
  border: none;
  border-radius: var(--radius-md, 0.5rem);
  font-size: 0.875rem;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.15s ease, box-shadow 0.15s ease;
  outline: none;
  white-space: nowrap;
}

.generate-button:hover:not(:disabled) {
  background: var(--color-primary-700, #1d4ed8);
  box-shadow: var(--shadow-card-hover, 0 4px 6px rgba(0, 0, 0, 0.1));
}

.generate-button:focus-visible {
  box-shadow: 0 0 0 3px var(--color-primary-100, rgba(59, 130, 246, 0.15));
}

.generate-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 0.75rem;
  padding: 4rem 2rem;
  color: var(--color-neutral-500, #64748b);
  text-align: center;
}

.empty-state p {
  margin: 0;
  font-size: 0.875rem;
  max-width: 360px;
}

.report-section {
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

@media (max-width: 640px) {
  .reports-page {
    padding: 1rem;
  }

  .controls-row {
    flex-direction: column;
    align-items: stretch;
  }

  .date-input {
    min-width: unset;
    width: 100%;
  }

  .generate-button {
    justify-content: center;
  }
}
</style>

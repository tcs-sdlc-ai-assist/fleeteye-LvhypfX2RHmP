<script setup lang="ts">
import { ref, watch, nextTick } from 'vue';
import { useAlertsStore } from '@/stores/alerts';

const alertsStore = useAlertsStore();
const scrollContainer = ref<HTMLDivElement | null>(null);

const severityStyles: Record<string, string> = {
  critical: 'severity--critical',
  high: 'severity--high',
  medium: 'severity--medium',
  low: 'severity--low',
  info: 'severity--info',
};

function getSeverityClass(severity: string): string {
  return severityStyles[severity.toLowerCase()] ?? 'severity--info';
}

function formatTimestamp(ts: string): string {
  try {
    return new Date(ts).toLocaleTimeString();
  } catch {
    return ts;
  }
}

watch(
  () => alertsStore.alerts.length,
  async () => {
    await nextTick();
    if (scrollContainer.value) {
      scrollContainer.value.scrollTop = 0;
    }
  },
);
</script>

<template>
  <div class="alert-feed">
    <h2 class="feed-title">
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
        <path d="M18 8A6 6 0 0 0 6 8c0 7-3 9-3 9h18s-3-2-3-9" />
        <path d="M13.73 21a2 2 0 0 1-3.46 0" />
      </svg>
      Alerts
    </h2>
    <div
      ref="scrollContainer"
      class="alert-list"
      aria-live="polite"
      aria-label="Alert feed"
    >
      <p v-if="alertsStore.alerts.length === 0" class="empty-message">
        No alerts at this time.
      </p>
      <div
        v-for="(alert, index) in alertsStore.alerts"
        :key="`${alert.ts}-${index}`"
        class="alert-item"
      >
        <div class="alert-header">
          <span class="alert-type">{{ alert.type }}</span>
          <span
            class="severity-badge"
            :class="getSeverityClass(alert.severity)"
            role="status"
          >
            {{ alert.severity }}
          </span>
        </div>
        <p class="alert-message">{{ alert.message }}</p>
        <time class="alert-time" :datetime="alert.ts">
          {{ formatTimestamp(alert.ts) }}
        </time>
      </div>
    </div>
  </div>
</template>

<style scoped>
.alert-feed {
  background-color: #ffffff;
  border: 1px solid #e2e8f0;
  border-radius: 12px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
  overflow: hidden;
}

.feed-title {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: 0;
  padding: 16px 20px;
  font-size: 1.125rem;
  font-weight: 700;
  color: #1e293b;
  border-bottom: 1px solid #f1f5f9;
}

.alert-list {
  max-height: 400px;
  overflow-y: auto;
  padding: 0;
}

.empty-message {
  padding: 24px 20px;
  text-align: center;
  color: #94a3b8;
  font-style: italic;
  margin: 0;
}

.alert-item {
  padding: 12px 20px;
  border-bottom: 1px solid #f1f5f9;
  transition: background-color 0.15s ease;
}

.alert-item:last-child {
  border-bottom: none;
}

.alert-item:hover {
  background-color: #f8fafc;
}

.alert-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  margin-bottom: 4px;
}

.alert-type {
  font-weight: 600;
  font-size: 0.875rem;
  color: #334155;
}

.severity-badge {
  display: inline-block;
  padding: 2px 8px;
  border-radius: 9999px;
  font-size: 0.6875rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.severity--critical {
  background-color: #fef2f2;
  color: #991b1b;
}

.severity--high {
  background-color: #fff7ed;
  color: #9a3412;
}

.severity--medium {
  background-color: #fef3c7;
  color: #92400e;
}

.severity--low {
  background-color: #f0fdf4;
  color: #166534;
}

.severity--info {
  background-color: #eff6ff;
  color: #1e40af;
}

.alert-message {
  margin: 0 0 4px 0;
  font-size: 0.8125rem;
  color: #475569;
  line-height: 1.4;
}

.alert-time {
  font-size: 0.75rem;
  color: #94a3b8;
}
</style>

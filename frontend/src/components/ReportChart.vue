<script setup lang="ts">
import type { UtilizationReport } from '@/types';

const props = defineProps<{
  report: UtilizationReport | null;
}>();

interface StatCard {
  label: string;
  key: keyof UtilizationReport;
  suffix: string;
  colorClass: string;
}

const statCards: StatCard[] = [
  { label: 'Total Trips', key: 'totalTrips', suffix: '', colorClass: 'card--primary' },
  { label: 'Completed Trips', key: 'completedTrips', suffix: '', colorClass: 'card--success' },
  { label: 'Utilization', key: 'utilizationPercent', suffix: '%', colorClass: 'card--info' },
  { label: 'Incidents', key: 'incidentCount', suffix: '', colorClass: 'card--danger' },
  { label: 'Idle Events', key: 'idleEvents', suffix: '', colorClass: 'card--warning' },
  { label: 'Speeding Events', key: 'speedingEvents', suffix: '', colorClass: 'card--danger' },
];

function getStatValue(report: UtilizationReport, key: keyof UtilizationReport): string | number {
  const value = report[key];
  if (typeof value === 'number') {
    return value;
  }
  return String(value);
}
</script>

<template>
  <div class="report-chart">
    <div v-if="props.report" class="stats-grid">
      <div
        v-for="card in statCards"
        :key="card.key"
        class="stat-card"
        :class="card.colorClass"
      >
        <p class="stat-label">{{ card.label }}</p>
        <p class="stat-value">
          {{ getStatValue(props.report, card.key) }}{{ card.suffix }}
        </p>
      </div>
    </div>
    <div v-else class="empty-state">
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
        <line x1="18" y1="20" x2="18" y2="10" />
        <line x1="12" y1="20" x2="12" y2="4" />
        <line x1="6" y1="20" x2="6" y2="14" />
      </svg>
      <p class="empty-text">No report data</p>
      <p class="empty-hint">Select a date to generate a utilization report.</p>
    </div>
  </div>
</template>

<style scoped>
.report-chart {
  width: 100%;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
  gap: 16px;
}

.stat-card {
  padding: 20px;
  border-radius: 12px;
  border: 1px solid #e2e8f0;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
  transition: box-shadow 0.2s ease, transform 0.15s ease;
}

.stat-card:hover {
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.12);
  transform: translateY(-1px);
}

.stat-label {
  margin: 0 0 4px 0;
  font-size: 0.8125rem;
  font-weight: 500;
  text-transform: uppercase;
  letter-spacing: 0.05em;
}

.stat-value {
  margin: 0;
  font-size: 2rem;
  font-weight: 700;
  line-height: 1.2;
}

.card--primary {
  background-color: #eff6ff;
  border-color: #bfdbfe;
}

.card--primary .stat-label {
  color: #1e40af;
}

.card--primary .stat-value {
  color: #1d4ed8;
}

.card--success {
  background-color: #f0fdf4;
  border-color: #bbf7d0;
}

.card--success .stat-label {
  color: #166534;
}

.card--success .stat-value {
  color: #15803d;
}

.card--info {
  background-color: #f0f9ff;
  border-color: #bae6fd;
}

.card--info .stat-label {
  color: #075985;
}

.card--info .stat-value {
  color: #0369a1;
}

.card--danger {
  background-color: #fef2f2;
  border-color: #fecaca;
}

.card--danger .stat-label {
  color: #991b1b;
}

.card--danger .stat-value {
  color: #dc2626;
}

.card--warning {
  background-color: #fffbeb;
  border-color: #fde68a;
}

.card--warning .stat-label {
  color: #92400e;
}

.card--warning .stat-value {
  color: #d97706;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 48px 24px;
  text-align: center;
  color: #94a3b8;
}

.empty-text {
  margin: 16px 0 4px 0;
  font-size: 1.125rem;
  font-weight: 600;
  color: #64748b;
}

.empty-hint {
  margin: 0;
  font-size: 0.875rem;
  color: #94a3b8;
}
</style>

<script setup lang="ts">
import { computed } from 'vue';
import type { MaintenancePlan } from '@/types';

const props = defineProps<{
  plans: MaintenancePlan[];
}>();

function formatDate(dateStr?: string): string {
  if (!dateStr) {
    return '—';
  }
  try {
    return new Date(dateStr).toLocaleDateString();
  } catch {
    return dateStr;
  }
}

function isOverdue(plan: MaintenancePlan): boolean {
  if (!plan.lastServiceDate) {
    return true;
  }
  const lastService = new Date(plan.lastServiceDate);
  const now = new Date();
  const diffMs = now.getTime() - lastService.getTime();
  const diffDays = Math.floor(diffMs / (1000 * 60 * 60 * 24));
  return diffDays > plan.intervalDays;
}
</script>

<template>
  <div class="maintenance-list-wrapper">
    <div class="table-scroll">
      <table class="maintenance-table" aria-label="Maintenance Plans">
        <thead>
          <tr>
            <th scope="col">Vehicle ID</th>
            <th scope="col">Interval KM</th>
            <th scope="col">Interval Days</th>
            <th scope="col">Last Service Date</th>
            <th scope="col">Status</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="props.plans.length === 0">
            <td colspan="5" class="empty-cell">No maintenance plans found.</td>
          </tr>
          <tr
            v-for="plan in props.plans"
            :key="plan.id"
            :class="{ 'row--overdue': isOverdue(plan) }"
          >
            <td>{{ plan.vehicleId }}</td>
            <td>{{ plan.intervalKm.toLocaleString() }}</td>
            <td>{{ plan.intervalDays }}</td>
            <td>{{ formatDate(plan.lastServiceDate) }}</td>
            <td>
              <span
                v-if="isOverdue(plan)"
                class="overdue-badge"
                role="status"
              >
                Overdue
              </span>
              <span
                v-else
                class="ok-badge"
                role="status"
              >
                OK
              </span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.maintenance-list-wrapper {
  width: 100%;
}

.table-scroll {
  overflow-x: auto;
  -webkit-overflow-scrolling: touch;
}

.maintenance-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.875rem;
  min-width: 600px;
}

.maintenance-table th {
  text-align: left;
  padding: 10px 12px;
  font-weight: 600;
  color: #475569;
  background-color: #f8fafc;
  border-bottom: 2px solid #e2e8f0;
  white-space: nowrap;
}

.maintenance-table td {
  padding: 10px 12px;
  color: #1e293b;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.maintenance-table tbody tr:hover {
  background-color: #f8fafc;
}

.row--overdue {
  background-color: #fef2f2;
}

.row--overdue:hover {
  background-color: #fee2e2;
}

.empty-cell {
  text-align: center;
  color: #94a3b8;
  padding: 24px 12px;
  font-style: italic;
}

.overdue-badge {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  background-color: #fef2f2;
  color: #991b1b;
  border: 1px solid #fecaca;
}

.ok-badge {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  background-color: #f0fdf4;
  color: #166534;
  border: 1px solid #bbf7d0;
}
</style>

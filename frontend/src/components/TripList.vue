<script setup lang="ts">
import type { Trip } from '@/types';
import { TripStatus } from '@/types';

const props = defineProps<{
  trips: Trip[];
}>();

const emit = defineEmits<{
  (e: 'update-status', payload: { tripId: string; status: string }): void;
}>();

const statusBadgeStyles: Record<string, string> = {
  [TripStatus.Assigned]: 'badge--assigned',
  [TripStatus.Started]: 'badge--started',
  [TripStatus.InProgress]: 'badge--inprogress',
  [TripStatus.Completed]: 'badge--completed',
};

function getBadgeClass(status: TripStatus): string {
  return statusBadgeStyles[status] ?? '';
}

interface StatusAction {
  label: string;
  nextStatus: string;
}

const statusActions: Record<string, StatusAction[]> = {
  [TripStatus.Assigned]: [{ label: 'Start', nextStatus: TripStatus.Started }],
  [TripStatus.Started]: [{ label: 'Begin Route', nextStatus: TripStatus.InProgress }],
  [TripStatus.InProgress]: [{ label: 'Complete', nextStatus: TripStatus.Completed }],
  [TripStatus.Completed]: [],
};

function getActions(status: TripStatus): StatusAction[] {
  return statusActions[status] ?? [];
}

function handleAction(tripId: string, nextStatus: string): void {
  emit('update-status', { tripId, status: nextStatus });
}

function formatEta(eta?: string): string {
  if (!eta) {
    return '—';
  }
  try {
    return new Date(eta).toLocaleString();
  } catch {
    return eta;
  }
}
</script>

<template>
  <div class="trip-list-wrapper">
    <div class="table-scroll">
      <table class="trip-table" aria-label="Trips">
        <thead>
          <tr>
            <th scope="col">Origin</th>
            <th scope="col">Destination</th>
            <th scope="col">Status</th>
            <th scope="col">ETA</th>
            <th scope="col">Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="props.trips.length === 0">
            <td colspan="5" class="empty-cell">No trips found.</td>
          </tr>
          <tr v-for="trip in props.trips" :key="trip.id">
            <td>{{ trip.origin }}</td>
            <td>{{ trip.destination }}</td>
            <td>
              <span
                class="status-badge"
                :class="getBadgeClass(trip.status)"
                role="status"
              >
                {{ trip.status }}
              </span>
            </td>
            <td>{{ formatEta(trip.eta) }}</td>
            <td>
              <div class="action-group">
                <button
                  v-for="action in getActions(trip.status)"
                  :key="action.nextStatus"
                  type="button"
                  class="action-btn"
                  @click="handleAction(trip.id, action.nextStatus)"
                >
                  {{ action.label }}
                </button>
                <span
                  v-if="getActions(trip.status).length === 0"
                  class="no-actions"
                >
                  —
                </span>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.trip-list-wrapper {
  width: 100%;
}

.table-scroll {
  overflow-x: auto;
  -webkit-overflow-scrolling: touch;
}

.trip-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.875rem;
  min-width: 600px;
}

.trip-table th {
  text-align: left;
  padding: 10px 12px;
  font-weight: 600;
  color: #475569;
  background-color: #f8fafc;
  border-bottom: 2px solid #e2e8f0;
  white-space: nowrap;
}

.trip-table td {
  padding: 10px 12px;
  color: #1e293b;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.trip-table tbody tr:hover {
  background-color: #f8fafc;
}

.empty-cell {
  text-align: center;
  color: #94a3b8;
  padding: 24px 12px;
  font-style: italic;
}

.status-badge {
  display: inline-block;
  padding: 2px 10px;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.025em;
}

.badge--assigned {
  background-color: #dbeafe;
  color: #1e40af;
}

.badge--started {
  background-color: #fef3c7;
  color: #92400e;
}

.badge--inprogress {
  background-color: #ffedd5;
  color: #9a3412;
}

.badge--completed {
  background-color: #d1fae5;
  color: #065f46;
}

.action-group {
  display: flex;
  gap: 6px;
}

.action-btn {
  padding: 4px 12px;
  font-size: 0.8125rem;
  font-weight: 500;
  color: #3b82f6;
  background-color: #eff6ff;
  border: 1px solid #bfdbfe;
  border-radius: 6px;
  cursor: pointer;
  transition: background-color 0.15s ease, color 0.15s ease;
  white-space: nowrap;
}

.action-btn:hover {
  background-color: #dbeafe;
  color: #2563eb;
}

.action-btn:focus-visible {
  outline: 2px solid #3b82f6;
  outline-offset: 2px;
}

.no-actions {
  color: #94a3b8;
}
</style>

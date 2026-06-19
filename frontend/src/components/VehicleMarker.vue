<script setup lang="ts">
import { computed } from 'vue';
import type { Vehicle, Position } from '@/types';
import { VehicleStatus } from '@/types';

defineProps<{
  vehicle: Vehicle;
  position: Position;
}>();

const statusStyles: Record<string, string> = {
  [VehicleStatus.Idle]: 'status-badge--idle',
  [VehicleStatus.EnRoute]: 'status-badge--enroute',
  [VehicleStatus.Delivering]: 'status-badge--delivering',
  [VehicleStatus.Offline]: 'status-badge--offline',
};

function getStatusClass(status: VehicleStatus): string {
  return statusStyles[status] ?? 'status-badge--offline';
}
</script>

<template>
  <div class="vehicle-marker-popup">
    <p class="vehicle-plate">{{ vehicle.plate }}</p>
    <span
      class="status-badge"
      :class="getStatusClass(vehicle.status)"
      role="status"
    >
      {{ vehicle.status }}
    </span>
    <div class="vehicle-details">
      <span class="detail-item">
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
          <path d="M13 17l5-5-5-5" />
          <path d="M6 17l5-5-5-5" />
        </svg>
        {{ position.speed.toFixed(1) }} km/h
      </span>
      <span class="detail-item">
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
          <circle cx="12" cy="12" r="10" />
          <path d="M12 2v10l4.5 4.5" />
        </svg>
        {{ position.heading.toFixed(0) }}&deg;
      </span>
    </div>
  </div>
</template>

<style scoped>
.vehicle-marker-popup {
  padding: 8px 12px;
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  font-size: 0.875rem;
  min-width: 160px;
}

.vehicle-plate {
  margin: 0 0 6px 0;
  font-weight: 700;
  font-size: 1rem;
  color: #1e293b;
}

.status-badge {
  display: inline-block;
  padding: 2px 8px;
  border-radius: 9999px;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.025em;
}

.status-badge--idle {
  background-color: #fef3c7;
  color: #92400e;
}

.status-badge--enroute {
  background-color: #dbeafe;
  color: #1e40af;
}

.status-badge--delivering {
  background-color: #d1fae5;
  color: #065f46;
}

.status-badge--offline {
  background-color: #f1f5f9;
  color: #64748b;
}

.vehicle-details {
  display: flex;
  gap: 12px;
  margin-top: 8px;
  color: #475569;
}

.detail-item {
  display: flex;
  align-items: center;
  gap: 4px;
  font-size: 0.8125rem;
}
</style>

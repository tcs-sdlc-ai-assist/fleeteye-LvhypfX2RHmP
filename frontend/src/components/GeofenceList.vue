<script setup lang="ts">
import type { Geofence } from '@/types';

const props = defineProps<{
  geofences: Geofence[];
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
</script>

<template>
  <div class="geofence-list-wrapper">
    <div class="table-scroll">
      <table class="geofence-table" aria-label="Geofences">
        <thead>
          <tr>
            <th scope="col">Name</th>
            <th scope="col">Fleet ID</th>
          </tr>
        </thead>
        <tbody>
          <tr v-if="props.geofences.length === 0">
            <td colspan="2" class="empty-cell">No geofences found.</td>
          </tr>
          <tr v-for="geofence in props.geofences" :key="geofence.id">
            <td>{{ geofence.name }}</td>
            <td>{{ geofence.fleetId }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.geofence-list-wrapper {
  width: 100%;
}

.table-scroll {
  overflow-x: auto;
  -webkit-overflow-scrolling: touch;
}

.geofence-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.875rem;
  min-width: 400px;
}

.geofence-table th {
  text-align: left;
  padding: 10px 12px;
  font-weight: 600;
  color: #475569;
  background-color: #f8fafc;
  border-bottom: 2px solid #e2e8f0;
  white-space: nowrap;
}

.geofence-table td {
  padding: 10px 12px;
  color: #1e293b;
  border-bottom: 1px solid #f1f5f9;
  vertical-align: middle;
}

.geofence-table tbody tr:hover {
  background-color: #f8fafc;
}

.empty-cell {
  text-align: center;
  color: #94a3b8;
  padding: 24px 12px;
  font-style: italic;
}
</style>

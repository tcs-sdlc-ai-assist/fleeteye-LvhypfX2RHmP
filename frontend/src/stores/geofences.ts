import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { Geofence, GeofenceCreateRequest } from '@/types';
import { getGeofences, createGeofence as apiCreateGeofence } from '@/api/client';

export const useGeofencesStore = defineStore('geofences', () => {
  const geofences = ref<Geofence[]>([]);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  async function fetchGeofences(): Promise<void> {
    loading.value = true;
    error.value = null;
    try {
      geofences.value = await getGeofences();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to fetch geofences';
      error.value = message;
    } finally {
      loading.value = false;
    }
  }

  async function createGeofence(data: GeofenceCreateRequest): Promise<Geofence> {
    loading.value = true;
    error.value = null;
    try {
      const geofence = await apiCreateGeofence(data);
      geofences.value.push(geofence);
      return geofence;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to create geofence';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  return {
    geofences,
    loading,
    error,
    fetchGeofences,
    createGeofence,
  };
});

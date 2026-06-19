import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { Vehicle, Position } from '@/types';
import { getVehicles } from '@/api/client';

export const useVehiclesStore = defineStore('vehicles', () => {
  const vehicles = ref<Vehicle[]>([]);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  async function fetchVehicles(status?: string): Promise<void> {
    loading.value = true;
    error.value = null;
    try {
      vehicles.value = await getVehicles(status);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to fetch vehicles';
      error.value = message;
    } finally {
      loading.value = false;
    }
  }

  function updateVehiclePosition(vehicleId: string, position: Position): void {
    const index = vehicles.value.findIndex((v) => v.id === vehicleId);
    if (index !== -1) {
      vehicles.value[index] = {
        ...vehicles.value[index],
        lastPositionId: position.id,
      };
    }
  }

  function getVehicleById(id: string): Vehicle | undefined {
    return vehicles.value.find((v) => v.id === id);
  }

  return {
    vehicles,
    loading,
    error,
    fetchVehicles,
    updateVehiclePosition,
    getVehicleById,
  };
});

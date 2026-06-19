import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { Position } from '@/types';

export const usePositionsStore = defineStore('positions', () => {
  const positions = ref<Map<string, Position>>(new Map());
  const loading = ref<boolean>(false);

  function updatePosition(position: Position): void {
    positions.value.set(position.vehicleId, position);
  }

  function getLastPosition(vehicleId: string): Position | undefined {
    return positions.value.get(vehicleId);
  }

  return {
    positions,
    loading,
    updatePosition,
    getLastPosition,
  };
});

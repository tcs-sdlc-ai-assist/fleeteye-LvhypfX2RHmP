import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { Trip, TripCreateRequest } from '@/types';
import { createTrip as apiCreateTrip, updateTripStatus as apiUpdateTripStatus } from '@/api/client';

export const useTripsStore = defineStore('trips', () => {
  const trips = ref<Trip[]>([]);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  function fetchTrips(): void {
    // Trips are populated via vehicles/drivers or SignalR updates.
    // This is a no-op placeholder for consistency.
  }

  async function createTrip(data: TripCreateRequest): Promise<Trip> {
    loading.value = true;
    error.value = null;
    try {
      const trip = await apiCreateTrip(data);
      trips.value.push(trip);
      return trip;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to create trip';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  async function updateTripStatus(id: string, status: string): Promise<Trip> {
    loading.value = true;
    error.value = null;
    try {
      const updated = await apiUpdateTripStatus(id, status);
      const index = trips.value.findIndex((t) => t.id === id);
      if (index !== -1) {
        trips.value[index] = updated;
      } else {
        trips.value.push(updated);
      }
      return updated;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to update trip status';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  function handleTripUpdate(trip: Trip): void {
    const index = trips.value.findIndex((t) => t.id === trip.id);
    if (index !== -1) {
      trips.value[index] = trip;
    } else {
      trips.value.push(trip);
    }
  }

  return {
    trips,
    loading,
    error,
    fetchTrips,
    createTrip,
    updateTripStatus,
    handleTripUpdate,
  };
});

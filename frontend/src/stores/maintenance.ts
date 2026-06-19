import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { MaintenancePlan, ServiceRecord, MaintenancePlanCreateRequest, ServiceRecordCreateRequest } from '@/types';
import {
  getMaintenancePlans,
  createMaintenancePlan as apiCreatePlan,
  createServiceRecord as apiCreateServiceRecord,
} from '@/api/client';

export const useMaintenanceStore = defineStore('maintenance', () => {
  const plans = ref<MaintenancePlan[]>([]);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  async function fetchPlans(vehicleId?: string): Promise<void> {
    loading.value = true;
    error.value = null;
    try {
      plans.value = await getMaintenancePlans(vehicleId);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to fetch maintenance plans';
      error.value = message;
    } finally {
      loading.value = false;
    }
  }

  async function createPlan(data: MaintenancePlanCreateRequest): Promise<MaintenancePlan> {
    loading.value = true;
    error.value = null;
    try {
      const plan = await apiCreatePlan(data);
      plans.value.push(plan);
      return plan;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to create maintenance plan';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  async function createServiceRecord(data: ServiceRecordCreateRequest): Promise<ServiceRecord> {
    loading.value = true;
    error.value = null;
    try {
      const record = await apiCreateServiceRecord(data);
      return record;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to create service record';
      error.value = message;
      throw err;
    } finally {
      loading.value = false;
    }
  }

  return {
    plans,
    loading,
    error,
    fetchPlans,
    createPlan,
    createServiceRecord,
  };
});

import { ref } from 'vue';
import { defineStore } from 'pinia';
import type { UtilizationReport } from '@/types';
import { getUtilizationReport } from '@/api/client';

export const useReportsStore = defineStore('reports', () => {
  const currentReport = ref<UtilizationReport | null>(null);
  const loading = ref<boolean>(false);
  const error = ref<string | null>(null);

  async function fetchReport(date: string): Promise<void> {
    loading.value = true;
    error.value = null;
    try {
      currentReport.value = await getUtilizationReport(date);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Failed to fetch utilization report';
      error.value = message;
    } finally {
      loading.value = false;
    }
  }

  return {
    currentReport,
    loading,
    error,
    fetchReport,
  };
});

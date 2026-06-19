import axios from 'axios';
import type {
  LoginRequest,
  LoginResponse,
  Vehicle,
  Trip,
  Geofence,
  MaintenancePlan,
  ServiceRecord,
  UtilizationReport,
  AuditLog,
  AccessCheckRequest,
  AccessCheckResponse,
  TripCreateRequest,
  GeofenceCreateRequest,
  MaintenancePlanCreateRequest,
  ServiceRecordCreateRequest,
} from '@/types';

const TOKEN_KEY = 'fleeteye_token';

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL || '',
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isAxiosError(error) && error.response?.status === 401) {
      localStorage.removeItem(TOKEN_KEY);
      window.location.href = '/login';
    }
    return Promise.reject(error);
  },
);

export async function login(req: LoginRequest): Promise<LoginResponse> {
  const { data } = await apiClient.post<LoginResponse>('/api/v1/auth/login', req);
  return data;
}

export async function getVehicles(status?: string): Promise<Vehicle[]> {
  const params = status ? { status } : undefined;
  const { data } = await apiClient.get<Vehicle[]>('/api/v1/vehicles', { params });
  return data ?? [];
}

export async function createTrip(payload: TripCreateRequest): Promise<Trip> {
  const { data } = await apiClient.post<Trip>('/api/v1/trips', payload);
  return data;
}

export async function updateTripStatus(id: string, status: string): Promise<Trip> {
  const { data } = await apiClient.patch<Trip>(`/api/v1/trips/${id}/status`, { status });
  return data;
}

export async function ingestPosition(payload: Record<string, unknown>): Promise<void> {
  await apiClient.post('/api/v1/positions', payload);
}

export async function getGeofences(): Promise<Geofence[]> {
  const { data } = await apiClient.get<Geofence[]>('/api/v1/geofences');
  return data ?? [];
}

export async function createGeofence(payload: GeofenceCreateRequest): Promise<Geofence> {
  const { data } = await apiClient.post<Geofence>('/api/v1/geofences', payload);
  return data;
}

export async function getMaintenancePlans(vehicleId?: string): Promise<MaintenancePlan[]> {
  const params = vehicleId ? { vehicleId } : undefined;
  const { data } = await apiClient.get<MaintenancePlan[]>('/api/v1/maintenance/plans', { params });
  return data ?? [];
}

export async function createMaintenancePlan(payload: MaintenancePlanCreateRequest): Promise<MaintenancePlan> {
  const { data } = await apiClient.post<MaintenancePlan>('/api/v1/maintenance/plans', payload);
  return data;
}

export async function createServiceRecord(payload: ServiceRecordCreateRequest): Promise<ServiceRecord> {
  const { data } = await apiClient.post<ServiceRecord>('/api/v1/maintenance/service-records', payload);
  return data;
}

export async function getDriverTrips(driverId: string): Promise<Trip[]> {
  const { data } = await apiClient.get<Trip[]>(`/api/v1/drivers/${driverId}/trips`);
  return data ?? [];
}

export async function updateDriverTripStatus(
  driverId: string,
  tripId: string,
  status: string,
): Promise<Trip> {
  const { data } = await apiClient.patch<Trip>(
    `/api/v1/drivers/${driverId}/trips/${tripId}/status`,
    { status },
  );
  return data;
}

export async function getUtilizationReport(date: string): Promise<UtilizationReport> {
  const { data } = await apiClient.get<UtilizationReport>('/api/v1/reports/utilization', {
    params: { date },
  });
  return data;
}

export async function getAuditLogs(params?: Record<string, unknown>): Promise<AuditLog[]> {
  const { data } = await apiClient.get<AuditLog[]>('/api/v1/audit-logs', { params });
  return data ?? [];
}

export async function checkAccess(payload: AccessCheckRequest): Promise<AccessCheckResponse> {
  const { data } = await apiClient.post<AccessCheckResponse>('/api/v1/rbac/check', payload);
  return data;
}

export default apiClient;

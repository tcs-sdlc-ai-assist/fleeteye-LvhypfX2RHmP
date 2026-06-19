export enum VehicleStatus {
  Idle = 'Idle',
  EnRoute = 'EnRoute',
  Delivering = 'Delivering',
  Offline = 'Offline',
}

export enum TripStatus {
  Assigned = 'Assigned',
  Started = 'Started',
  InProgress = 'InProgress',
  Completed = 'Completed',
}

export enum GeoEventType {
  Enter = 'Enter',
  Exit = 'Exit',
}

export enum VehicleEventType {
  Idle = 'Idle',
  Speeding = 'Speeding',
}

export interface Vehicle {
  id: string;
  plate: string;
  type: string;
  odometer: number;
  status: VehicleStatus;
  fleetId: string;
  lastPositionId?: string;
  createdAt: string;
  updatedAt: string;
}

export interface Driver {
  id: string;
  name: string;
  phone: string;
  license: string;
  currentVehicleId?: string;
  fleetId: string;
}

export interface Trip {
  id: string;
  vehicleId: string;
  driverId: string;
  fleetId: string;
  origin: string;
  destination: string;
  status: TripStatus;
  eta?: string;
  startedAt?: string;
  completedAt?: string;
}

export interface Position {
  id: string;
  vehicleId: string;
  lat: number;
  lng: number;
  speed: number;
  heading: number;
  ts: string;
}

export interface Geofence {
  id: string;
  name: string;
  polygon: string;
  fleetId: string;
}

export interface GeoEvent {
  id: string;
  vehicleId: string;
  geofenceId: string;
  eventType: GeoEventType;
  ts: string;
}

export interface MaintenancePlan {
  id: string;
  vehicleId: string;
  intervalKm: number;
  intervalDays: number;
  lastServiceDate?: string;
}

export interface ServiceRecord {
  id: string;
  vehicleId: string;
  serviceDate: string;
  description: string;
  odometerAtService: number;
}

export interface VehicleEvent {
  id: string;
  vehicleId: string;
  eventType: VehicleEventType;
  value: number;
  ts: string;
}

export interface Alert {
  type: string;
  message: string;
  vehicleId: string;
  ts: string;
  severity: string;
}

export interface UtilizationReport {
  id: string;
  fleetId: string;
  date: string;
  totalTrips: number;
  completedTrips: number;
  utilizationPercent: number;
  incidentCount: number;
  idleEvents: number;
  speedingEvents: number;
}

export interface AuditLog {
  id: string;
  userId: string;
  action: string;
  resource: string;
  timestamp: string;
  details: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
}

export interface AccessCheckRequest {
  userId: string;
  role: string;
  resource: string;
  action: string;
}

export interface AccessCheckResponse {
  allowed: boolean;
  reason: string;
}

export interface ErrorResponse {
  status: number;
  message: string;
}

export interface User {
  id: string;
  email: string;
  role: string;
  fleetId: string;
}

export interface TripCreateRequest {
  origin: string;
  destination: string;
  vehicleId: string;
  driverId: string;
}

export interface GeofenceCreateRequest {
  name: string;
  polygon: string;
}

export interface MaintenancePlanCreateRequest {
  vehicleId: string;
  intervalKm: number;
  intervalDays: number;
  lastServiceDate?: string;
}

export interface ServiceRecordCreateRequest {
  vehicleId: string;
  serviceDate: string;
  description: string;
  odometerAtService: number;
}

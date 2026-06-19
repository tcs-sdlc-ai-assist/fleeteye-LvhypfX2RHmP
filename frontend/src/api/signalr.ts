import {
  HubConnectionBuilder,
  HubConnection,
  LogLevel,
} from '@microsoft/signalr';
import type { Position, Trip, Alert } from '@/types';

const HUB_URL = '/hubs/fleet';

export function createConnection(token: string): HubConnection {
  const connection = new HubConnectionBuilder()
    .withUrl(HUB_URL, {
      accessTokenFactory: () => token,
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .configureLogging(LogLevel.Warning)
    .build();

  return connection;
}

export function onPosition(
  conn: HubConnection,
  callback: (pos: Position) => void,
): void {
  conn.on('PositionUpdate', callback);
}

export function onTripUpdate(
  conn: HubConnection,
  callback: (trip: Trip) => void,
): void {
  conn.on('TripUpdate', callback);
}

export function onAlert(
  conn: HubConnection,
  callback: (alert: Alert) => void,
): void {
  conn.on('Alert', callback);
}

export async function startConnection(conn: HubConnection): Promise<void> {
  try {
    await conn.start();
  } catch (err) {
    console.error('SignalR connection failed:', err);
    throw err;
  }
}

export async function stopConnection(conn: HubConnection): Promise<void> {
  try {
    await conn.stop();
  } catch (err) {
    console.error('SignalR disconnect failed:', err);
    throw err;
  }
}

import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'

let connection = null

export function createSignalRConnection() {
  // In Docker (production), nginx proxies /hubs → api:8080, so use relative URL.
  // In local dev, VITE_API_URL points to localhost:5000.
  const isDev = import.meta.env.DEV
  const baseUrl = isDev
    ? (import.meta.env.VITE_API_URL || 'http://localhost:5000')
    : ''

  connection = new HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/metrics`, {
      accessTokenFactory: () => localStorage.getItem('netsense_token') || ''
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()

  return connection
}

export function getConnection() {
  return connection
}

export async function startConnection() {
  if (!connection) createSignalRConnection()
  try {
    await connection.start()
    console.log('[SignalR] Connected ✓')
  } catch (err) {
    console.error('[SignalR] Connection failed:', err)
    setTimeout(startConnection, 5000)
  }
}

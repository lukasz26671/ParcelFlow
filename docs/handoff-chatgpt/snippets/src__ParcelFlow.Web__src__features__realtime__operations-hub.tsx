import {
  createContext,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react'
import { useQueryClient } from '@tanstack/react-query'
import * as signalR from '@microsoft/signalr'
import { toast } from 'sonner'
import { demoPersonaHeaders, demoSignalRAccessToken } from '@/lib/demo-persona'

export type HubConnectionState = 'connecting' | 'connected' | 'reconnecting' | 'disconnected'

type OperationsHubValue = {
  state: HubConnectionState
}

const OperationsHubContext = createContext<OperationsHubValue>({ state: 'disconnected' })

function hubUrl(): string {
  const configured = import.meta.env.VITE_API_BASE_URL
  if (typeof configured !== 'string' || !configured.trim()) {
    throw new Error('Brak VITE_API_BASE_URL — SignalR nie może połączyć się z hubem.')
  }
  return `${configured.replace(/\/$/, '')}/hubs/operations`
}

export function OperationsHubProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient()
  const [state, setState] = useState<HubConnectionState>('connecting')

  useEffect(() => {
    let connection: signalR.HubConnection
    try {
      connection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl(), {
          // REST-style headers (Long Polling / negotiate). WebSockets ignore these in browsers.
          headers: demoPersonaHeaders(),
          // Browser WebSocket auth: appended as ?access_token= (persona|impersonate).
          accessTokenFactory: () => demoSignalRAccessToken(),
          withCredentials: true,
        })
        .withAutomaticReconnect()
        .configureLogging(signalR.LogLevel.Warning)
        .build()
    } catch (error) {
      console.error('[SignalR] hub URL', error)
      setState('disconnected')
      return
    }

    connection.on('operationsChanged', (payload: { entityType?: string; action?: string }) => {
      void queryClient.invalidateQueries()
      if (payload?.entityType && payload.action === 'Created') {
        toast.message('Lista odświeżona')
      }
    })

    connection.onreconnecting(() => setState('reconnecting'))
    connection.onreconnected(() => setState('connected'))
    connection.onclose(() => setState('disconnected'))

    setState('connecting')
    void connection
      .start()
      .then(() => setState('connected'))
      .catch((error: unknown) => {
        console.error('[SignalR] start failed', error)
        setState('disconnected')
      })

    return () => {
      void connection.stop()
    }
  }, [queryClient])

  const value = useMemo(() => ({ state }), [state])
  return <OperationsHubContext.Provider value={value}>{children}</OperationsHubContext.Provider>
}

export function useOperationsConnectionState(): HubConnectionState {
  return useContext(OperationsHubContext).state
}

/** @deprecated Prefer OperationsHubProvider + useOperationsConnectionState */
export function useOperationsHub(enabled = true) {
  const queryClient = useQueryClient()
  useEffect(() => {
    if (!enabled) return
    void queryClient
  }, [enabled, queryClient])
}

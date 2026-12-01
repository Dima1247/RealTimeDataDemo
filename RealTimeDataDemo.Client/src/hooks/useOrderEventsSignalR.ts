import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr'
import { useCallback, useEffect, useRef, useState } from 'react'
import { useEventBuffer } from './useEventBuffer'
import type { Order, OrderStatistics, OrderStatus } from '../types'

export type SignalRStatus = 'idle' | 'connecting' | 'live'

interface CreatedPayload {
  order: Order
  occurredAt: string
}

interface StatusChangedPayload extends CreatedPayload {
  previousStatus: OrderStatus
  currentStatus: OrderStatus
}

interface StatisticsPayload {
  statisticsModel: OrderStatistics
}

const encoder = new TextEncoder()

// Size of the SignalR JSON invocation message plus the 0x1E record separator.
const frameBytes = (target: string, payload: unknown) =>
  encoder.encode(JSON.stringify({ type: 1, target, arguments: [payload] })).length + 1

export function useOrderEventsSignalR(url = '/hubs/orders') {
  const [status, setStatus] = useState<SignalRStatus>('idle')
  const { events, samples, total, push } = useEventBuffer()
  const [statistics, setStatistics] = useState<OrderStatistics | null>(null)
  const connectionRef = useRef<HubConnection | null>(null)

  const stop = useCallback(async () => {
    const connection = connectionRef.current
    connectionRef.current = null
    setStatus('idle')
    await connection?.stop()
  }, [])

  const start = useCallback(async () => {
    if (connectionRef.current) return

    const connection = new HubConnectionBuilder().withUrl(url).withAutomaticReconnect().build()
    connectionRef.current = connection
    setStatus('connecting')

    connection.on('OrderCreated', (data: CreatedPayload) =>
      push({ kind: 'created', eventId: crypto.randomUUID(), receivedAt: Date.now(), bytes: frameBytes('OrderCreated', data), ...data }),
    )
    connection.on('OrderStatusChanged', (data: StatusChangedPayload) =>
      push({ kind: 'status-changed', eventId: crypto.randomUUID(), receivedAt: Date.now(), bytes: frameBytes('OrderStatusChanged', data), ...data }),
    )
    connection.on('StatisticsUpdated', (data: StatisticsPayload) =>
      setStatistics(data.statisticsModel),
    )
    connection.onreconnecting(() => setStatus('connecting'))
    connection.onreconnected(() => setStatus('live'))
    connection.onclose(() => {
      if (connectionRef.current === connection) {
        connectionRef.current = null
        setStatus('idle')
      }
    })

    try {
      await connection.start()
      setStatus('live')
    } catch {
      if (connectionRef.current === connection) {
        connectionRef.current = null
        setStatus('idle')
      }
    }
  }, [url, push])

  const addOrder = useCallback(async (city: string, amount: number) => {
    const connection = connectionRef.current
    if (connection?.state !== HubConnectionState.Connected) {
      throw new Error('Not connected')
    }
    await connection.invoke<Order>('AddOrder', city, amount)
  }, [])

  useEffect(() => () => void stop(), [stop])

  return { status, events, samples, total, statistics, start, stop, addOrder }
}




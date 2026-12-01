export type OrderStatus =
  | 'Accepted'
  | 'Confirmed'
  | 'Rejected'
  | 'Delivered'
  | 'Completed'
  | 'Failed'

export interface Order {
  id: string
  customerId: string
  city: string
  amount: number
  status: OrderStatus
  rejectionReason: string | null
  failureReason: string | null
  deliveredAt: string | null
  createdAt: string
  updatedAt: string
}

export interface OrderStatistics {
  totalOrders: number
  totalAmount: number
  countByStatus: Record<OrderStatus, number>
}

export type OrderEvent =
  | { kind: 'created'; eventId: string; receivedAt: number; bytes: number; occurredAt: string; order: Order }
  | {
      kind: 'status-changed'
      eventId: string
      receivedAt: number
      bytes: number
      occurredAt: string
      order: Order
      previousStatus: OrderStatus
      currentStatus: OrderStatus
    }

export const ORDER_STATUSES: OrderStatus[] = [
  'Accepted',
  'Confirmed',
  'Rejected',
  'Delivered',
  'Completed',
  'Failed',
]


export interface ServerInfo {
  name: string
  nativeAot: boolean
  runtime: string
  startupMs: number
  memoryMb: number
  threadCount: number
  connections: number
  cpuPercent: number
}



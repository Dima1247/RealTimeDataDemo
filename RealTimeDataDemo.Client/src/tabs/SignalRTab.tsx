import { AddOrderForm } from '../components/AddOrderForm'
import { OrderEventsTable } from '../components/OrderEventsTable'
import { StatisticsPanel } from '../components/StatisticsPanel'
import { useOrderEventsSignalR } from '../hooks/useOrderEventsSignalR'

const STATUS_LABEL = { idle: 'Disconnected', connecting: 'Connecting…', live: 'Live' } as const

export function SignalRTab() {
  const { status, events, statistics, start, stop, addOrder } = useOrderEventsSignalR()
  const live = status === 'live'

  return (
    <>
      <div className="toolbar">
        <button
          type="button"
          className={live ? 'btn danger' : 'btn'}
          disabled={status === 'connecting'}
          onClick={live ? stop : start}
        >
          {live ? 'Disconnect' : 'Connect'}
        </button>
        <span className={live ? 'status live' : 'status'}>{STATUS_LABEL[status]}</span>
      </div>
      <AddOrderForm disabled={!live} onAdd={addOrder} />
      <StatisticsPanel statistics={statistics} />
      <OrderEventsTable events={events} />
    </>
  )
}

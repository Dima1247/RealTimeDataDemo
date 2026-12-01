import { OrderEventsTable } from '../components/OrderEventsTable'
import { StatisticsPanel } from '../components/StatisticsPanel'
import { useOrderEventsSse } from '../hooks/useOrderEventsSse'

const STATUS_LABEL = { idle: 'Disconnected', connecting: 'Connecting…', live: 'Live' } as const

export function ServerSideEventsTab() {
  const { status, events, statistics, start, stop } = useOrderEventsSse()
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
          {live ? 'Stop streaming' : 'Start streaming'}
        </button>
        <span className={live ? 'status live' : 'status'}>{STATUS_LABEL[status]}</span>
      </div>
      <StatisticsPanel statistics={statistics} />
      <OrderEventsTable events={events} />
    </>
  )
}

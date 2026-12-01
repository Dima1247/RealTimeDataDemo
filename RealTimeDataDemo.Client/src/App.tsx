import { useState } from 'react'
import { ComparisonTab } from './tabs/ComparisonTab'
import { SignalRTab } from './tabs/SignalRTab'
import { ServerSideEventsTab } from './tabs/ServerSideEventsTab'
import './App.css'

const TABS = ['Server Side Events', 'SignalR', 'Comparison'] as const
type Tab = (typeof TABS)[number]

function App() {
  const [tab, setTab] = useState<Tab>('Server Side Events')

  return (
    <div className="app">
      <header className="header">
        <h1>
          Real-time <span>Data Demo</span>
        </h1>
        <nav className="tabs" role="tablist">
          {TABS.map((name) => (
            <button
              key={name}
              type="button"
              role="tab"
              aria-selected={tab === name}
              className={tab === name ? 'tab active' : 'tab'}
              onClick={() => setTab(name)}
            >
              {name}
            </button>
          ))}
        </nav>
      </header>

      <main className="content">
        {tab === 'Server Side Events' && <ServerSideEventsTab />}
        {tab === 'SignalR' && <SignalRTab />}
        {tab === 'Comparison' && <ComparisonTab />}
      </main>
    </div>
  )
}

export default App


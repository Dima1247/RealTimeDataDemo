// Opens N idle clients per transport so the Comparison tab's footprint table shows server cost under load.
// Usage: node scripts/load.mjs [clients=200] [sseUrl] [hubUrl]
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'

const clients = Number(process.argv[2] ?? 200)
const sseUrl = process.argv[3] ?? 'http://localhost:5000/sse/events'
const hubUrl = process.argv[4] ?? 'http://localhost:5001/hubs/orders'

let sse = 0
let hub = 0

async function openSse() {
  const response = await fetch(sseUrl)
  sse++
  // Drain the stream so the server keeps sending.
  for await (const chunk of response.body) void chunk
  sse--
}

async function openHub() {
  const connection = new HubConnectionBuilder()
    .withUrl(hubUrl)
    .configureLogging(LogLevel.None)
    .build()
  connection.on('OrderCreated', () => {})
  connection.on('OrderStatusChanged', () => {})
  connection.on('StatisticsUpdated', () => {})
  await connection.start()
  hub++
  connection.onclose(() => hub--)
}

for (let i = 0; i < clients; i++) {
  openSse().catch(() => {})
  openHub().catch(() => {})
  if (i % 20 === 19) await new Promise((r) => setTimeout(r, 100))
}

console.log(`Opening ${clients} clients per transport. Ctrl+C to stop.`)
setInterval(() => console.log(`SSE connected: ${sse}, SignalR connected: ${hub}`), 2000)

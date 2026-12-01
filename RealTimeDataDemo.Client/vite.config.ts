import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/sse': 'http://localhost:5000',
      '/hubs': { target: 'http://localhost:5001', ws: true },
    },
  },
})

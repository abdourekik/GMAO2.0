import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';
import path from 'path';

// Skip proxying HTML navigation requests so React Router handles them via SPA fallback.
// Only XHR/fetch API calls (no text/html Accept header) are forwarded to the gateway.
const apiOnly = (req: any) => {
  if (req.headers['accept']?.includes('text/html')) return req.url;
};

const gw = (target = 'http://localhost:5000') => ({ target, changeOrigin: true, bypass: apiOnly });

export default defineConfig({
  plugins: [react(), tailwindcss()],
  resolve: { alias: { '@': path.resolve(__dirname, './src') } },
  server: {
    port: 3000,
    proxy: {
      '/identity':      gw(),
      '/equipment':     gw(),
      '/workorder':     gw(),
      '/inventory':     gw(),
      '/notifications': gw(),
      '/analytics':     gw(),
      '/planning':      gw(),
      '/document':      gw(),
      '/tenant':        gw(),
      '/audit':         gw(),
      '/integration':   gw(),
      '/ai':            gw(),
      '/signalr': {
        target: 'http://localhost:5281', // Direct to Notification service — avoids double-hop through Gateway
        changeOrigin: true,
        ws: true,  // CRITICAL: enables WebSocket proxying
      },
    },
  },
});

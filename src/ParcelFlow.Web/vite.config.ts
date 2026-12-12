import path from 'node:path'
import { fileURLToPath } from 'node:url'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const rootDir = path.dirname(fileURLToPath(import.meta.url))

export default defineConfig(({ mode }) => {
  // HybridWebView serves wwwroot at https://0.0.0.1/ .
  // Absolute `/` base is required so lazy route chunks keep resolving after
  // client-side navigations (/orders, /work/packing, …). Relative `./` breaks
  // those imports (browser looks under /orders/assets/…).
  const base = mode === 'maui' ? '/' : './'

  return {
    base,
    plugins: [react(), tailwindcss()],
    resolve: {
      alias: {
        '@': path.resolve(rootDir, './src'),
      },
    },
    server: {
      port: 5173,
      strictPort: true,
    },
    build: {
      // Keep hashed assets under assets/ — Maui LogicalName expects wwwroot\assets\…
      assetsDir: 'assets',
      emptyOutDir: true,
    },
  }
})

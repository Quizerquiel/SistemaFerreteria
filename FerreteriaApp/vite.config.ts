import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss()],
  // Tauri necesita rutas relativas y un puerto fijo y predecible.
  base: './',
  server: {
    port: 5173,
    strictPort: true,
  },
  clearScreen: false,
})

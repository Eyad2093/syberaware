import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  // The API puts http://localhost:3000 inside the login link, so the site must run there.
  server: { port: 3000, strictPort: true },
  build: {
    // Same broad tablet/browser targets as the old SyberAware build (older Android Chrome,
    // Samsung Internet, iPad Safari).
    target: ['es2015', 'chrome64', 'safari12'],
    cssTarget: ['chrome64', 'safari12'],
  },
})

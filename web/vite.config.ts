import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // 画面から /api で呼ぶと、API（http://localhost:5080）へ中継する
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})

import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  base: '/issue-tracker/',
  server: {
    port: 5173
  }
});

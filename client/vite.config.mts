import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig(({ mode }) => {
  const { REACT_APP_API_URL, PUBLIC_URL, PORT } = loadEnv(mode, process.cwd(), [
    'REACT_APP_API_URL',
    'PUBLIC_URL',
    'PORT',
  ]);

  return {
    plugins: [react()],
    base: PUBLIC_URL || '/',
    envPrefix: [],
    // Preserve the API setting used by the existing client without bundling process.env.
    define: {
      'process.env.REACT_APP_API_URL': JSON.stringify(REACT_APP_API_URL) ?? 'undefined',
    },
    server: { host: 'localhost', port: Number(PORT) || 3000, strictPort: true },
    build: { outDir: 'build' },
  };
});

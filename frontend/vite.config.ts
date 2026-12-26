import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');
  const apiTarget = env.UNISATCOM_API_PROXY_TARGET;
  return {
    plugins: [react()],
    server: {
      host: 'localhost',
      port: 5173,
      strictPort: true,
      proxy: apiTarget
        ? { '/api': { target: apiTarget, changeOrigin: true, secure: true } }
        : undefined,
    },
    preview: { host: 'localhost', port: 4173, strictPort: true },
  };
});

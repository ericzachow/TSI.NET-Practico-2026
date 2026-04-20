import axios from 'axios';

// ⚠️ Ajusta el puerto según tu API .NET (puede ser 7210, 7001, etc.)
const API_BASE_URL = 'https://localhost:7210/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  // Ignorar errores de certificado SSL para desarrollo
  httpsAgent: undefined,
});

// Interceptor para manejar errores de CORS/SSL en desarrollo
api.interceptors.response.use(
  response => response,
  error => {
    if (error.code === 'ERR_SSL_PROTOCOL_ERROR' || error.message.includes('certificate')) {
      console.warn('⚠️ Problema de certificado SSL - usando fallback');
      // Fallback a HTTP si HTTPS falla en desarrollo
      return axios.create({
        baseURL: 'http://localhost:7210/api',
        headers: { 'Content-Type': 'application/json' }
      })(error.config);
    }
    return Promise.reject(error);
  }
);

export const paisService = {
  getAll: () => api.get('/PaisesApi'),
  search: (nombre) => api.get(`/PaisesApi/buscar?nombre=${encodeURIComponent(nombre)}`),
};

export const confederacionService = {
  getAll: () => api.get('/ConfederacionesApi'),
};

export default api;
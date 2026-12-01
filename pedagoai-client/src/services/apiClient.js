import axios from 'axios';

const resolveApiBaseUrl = () => {
  const configured = (import.meta.env.VITE_API_BASE_URL || '').trim();
  const isLocalTarget = /^https?:\/\/(localhost|127\.0\.0\.1)(:\d+)?(\/|$)/i.test(configured);

  if (import.meta.env.DEV && (!configured || isLocalTarget)) {
    return '/api/v1';
  }

  return configured || '/api/v1';
};

const API_BASE_URL = resolveApiBaseUrl();

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 120000,
});

let storeRef = null;
let logoutActionRef = null;
let addToastActionRef = null;

export const bindApiInterceptors = (store, { logoutAction, addToastAction }) => {
  storeRef = store;
  logoutActionRef = logoutAction;
  addToastActionRef = addToastAction;
};

apiClient.interceptors.request.use(
  (config) => {
    const token = storeRef?.getState()?.auth?.token || localStorage.getItem('pedagoai_token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const status = error?.response?.status;
    const requestUrl = error?.config?.url || '';
    const responseData = error?.response?.data;

    if (requestUrl.includes('/ai/')) {
      console.error('[PedagoAI AI Hatası]', {
        url: requestUrl,
        status: status || 'NETWORK_OR_TIMEOUT',
        errorCode: responseData?.errorCode || error?.code,
        message: responseData?.message || error?.message,
        errors: responseData?.errors || null,
        response: responseData || null,
      });
    }

    if (status === 401 && !requestUrl.includes('/auth/login') && !requestUrl.includes('/auth/register')) {
      if (storeRef && logoutActionRef) {
        storeRef.dispatch(logoutActionRef());
      } else {
        localStorage.removeItem('pedagoai_token');
        localStorage.removeItem('pedagoai_user');
      }
      if (storeRef && addToastActionRef) {
        storeRef.dispatch(
          addToastActionRef({
            type: 'error',
            message: 'Oturumunuzun süresi doldu. Lütfen tekrar giriş yapın.',
          })
        );
      }
    } else if (status === 429 && storeRef && addToastActionRef) {
      storeRef.dispatch(
        addToastActionRef({
          type: 'warning',
          message: 'Çok fazla istek gönderildi. Lütfen kısa bir süre sonra tekrar deneyin.',
        })
      );
    }

    return Promise.reject(error);
  }
);

export default apiClient;

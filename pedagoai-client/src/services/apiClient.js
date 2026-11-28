import axios from 'axios';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5150/api/v1';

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

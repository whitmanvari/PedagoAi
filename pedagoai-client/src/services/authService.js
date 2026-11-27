import apiClient from './apiClient';

export const authService = {
  async register(payload) {
    const response = await apiClient.post('/auth/register', payload);
    return response.data;
  },

  async login(payload) {
    const response = await apiClient.post('/auth/login', payload);
    return response.data;
  },

  async getMe() {
    const response = await apiClient.get('/auth/me');
    return response.data;
  },
};

import apiClient from './apiClient';

export const adminService = {
  async getUsers(params = {}) {
    const response = await apiClient.get('/admin/users', { params });
    return response.data;
  },

  async updateUserStatus(userId, isActive) {
    const response = await apiClient.patch(`/admin/users/${userId}/status`, { isActive });
    return response.data;
  },

  async getAiUsage() {
    const response = await apiClient.get('/admin/ai-usage');
    return response.data;
  },

  async getSecuritySummary() {
    const response = await apiClient.get('/admin/security-summary');
    return response.data;
  },
};

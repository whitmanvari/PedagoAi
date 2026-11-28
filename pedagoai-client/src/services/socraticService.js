import apiClient from './apiClient';

export const socraticService = {
  async startSession(payload) {
    const response = await apiClient.post('/socratic/sessions', payload, { timeout: 120000 });
    return response.data;
  },

  async getSessions(classroomId = null) {
    const params = classroomId ? { classroomId } : {};
    const response = await apiClient.get('/socratic/sessions', { params });
    return response.data;
  },

  async getSessionDetail(sessionId) {
    const response = await apiClient.get(`/socratic/sessions/${sessionId}`);
    return response.data;
  },

  async sendMessage(sessionId, messageText) {
    const response = await apiClient.post(
      `/socratic/sessions/${sessionId}/messages`,
      { messageText },
      { timeout: 120000 }
    );
    return response.data;
  },

  async closeSession(sessionId) {
    const response = await apiClient.post(`/socratic/sessions/${sessionId}/close`);
    return response.data;
  },
};

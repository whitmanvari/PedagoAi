import apiClient from './apiClient';

export const analyticsService = {
  async getClassroomDashboard(classroomId) {
    const response = await apiClient.get(`/analytics/classrooms/${classroomId}/dashboard`);
    return response.data;
  },

  async getStudentProgressForTeacher(classroomId, studentId) {
    const response = await apiClient.get(
      `/analytics/classrooms/${classroomId}/students/${studentId}/progress`
    );
    return response.data;
  },

  async getMyProgress() {
    const response = await apiClient.get('/analytics/my-progress');
    return response.data;
  },

  async generateRecommendations(classroomId) {
    const response = await apiClient.post(
      `/analytics/classrooms/${classroomId}/recommendations/generate`,
      {},
      { timeout: 120000 }
    );
    return response.data;
  },

  async getClassroomRecommendations(classroomId) {
    const response = await apiClient.get(`/analytics/classrooms/${classroomId}/recommendations`);
    return response.data;
  },

  async updateRecommendationStatus(recommendationId, status) {
    const response = await apiClient.patch(`/analytics/recommendations/${recommendationId}/status`, {
      status,
    });
    return response.data;
  },

  async createExitTicket(payload) {
    const response = await apiClient.post('/exit-tickets', payload);
    return response.data;
  },

  async publishExitTicket(exitTicketId) {
    const response = await apiClient.post(`/exit-tickets/${exitTicketId}/publish`);
    return response.data;
  },

  async closeExitTicket(exitTicketId) {
    const response = await apiClient.post(`/exit-tickets/${exitTicketId}/close`);
    return response.data;
  },

  async getClassroomExitTickets(classroomId) {
    const response = await apiClient.get(`/exit-tickets/classroom/${classroomId}`);
    return response.data;
  },

  async getExitTicketDetail(exitTicketId) {
    const response = await apiClient.get(`/exit-tickets/${exitTicketId}`);
    return response.data;
  },

  async submitExitTicketResponse(exitTicketId, payload) {
    const response = await apiClient.post(`/exit-tickets/${exitTicketId}/responses`, payload);
    return response.data;
  },
};

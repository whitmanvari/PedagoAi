import apiClient from './apiClient';

export const classroomService = {
  async getClassrooms(includeArchived = false) {
    const response = await apiClient.get('/classrooms', {
      params: includeArchived ? { includeArchived: true } : undefined,
    });
    return response.data;
  },

  async getClassroomDetail(classroomId) {
    const response = await apiClient.get(`/classrooms/${classroomId}`);
    return response.data;
  },

  async createClassroom(payload) {
    const response = await apiClient.post('/classrooms', payload);
    return response.data;
  },

  async updateClassroom(classroomId, payload) {
    const response = await apiClient.put(`/classrooms/${classroomId}`, payload);
    return response.data;
  },

  async archiveClassroom(classroomId) {
    const response = await apiClient.delete(`/classrooms/${classroomId}`);
    return response.data;
  },

  async regenerateJoinCode(classroomId) {
    const response = await apiClient.post(`/classrooms/${classroomId}/regenerate-join-code`);
    return response.data;
  },

  async getClassroomStudents(classroomId) {
    const response = await apiClient.get(`/classrooms/${classroomId}/students`);
    return response.data;
  },

  async removeStudent(classroomId, studentId) {
    const response = await apiClient.delete(`/classrooms/${classroomId}/students/${studentId}`);
    return response.data;
  },

  async joinClassroom(joinCode) {
    const response = await apiClient.post('/classrooms/join', { joinCode });
    return response.data;
  },
};

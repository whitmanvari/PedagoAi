import apiClient from './apiClient';

export const studioService = {
  async generateLessonPlan(payload) {
    const response = await apiClient.post('/ai/lesson-plan', payload, { timeout: 120000 });
    return response.data;
  },

  async recommendTeachingMethods(payload) {
    const response = await apiClient.post('/ai/teaching-methods', payload, { timeout: 120000 });
    return response.data;
  },

  async generateActivity(payload) {
    const response = await apiClient.post('/ai/activity', payload, { timeout: 120000 });
    return response.data;
  },

  async generateMaterial(payload) {
    const response = await apiClient.post('/ai/material', payload, { timeout: 120000 });
    return response.data;
  },

  async getLessonPlans(status = null) {
    const response = await apiClient.get('/studio/lesson-plans', {
      params: status ? { status } : undefined,
    });
    return response.data;
  },

  async updateLessonPlan(id, payload) {
    const response = await apiClient.put(`/studio/lesson-plans/${id}`, payload);
    return response.data;
  },

  async deleteLessonPlan(id) {
    const response = await apiClient.delete(`/studio/lesson-plans/${id}`);
    return response.data;
  },

  async approveLessonPlan(id) {
    const response = await apiClient.post(`/studio/lesson-plans/${id}/approve`);
    return response.data;
  },

  async publishLessonPlan(id, classroomId) {
    const response = await apiClient.post(`/studio/lesson-plans/${id}/publish`, { classroomId });
    return response.data;
  },

  async getActivities(status = null) {
    const response = await apiClient.get('/studio/activities', {
      params: status ? { status } : undefined,
    });
    return response.data;
  },

  async updateActivity(id, payload) {
    const response = await apiClient.put(`/studio/activities/${id}`, payload);
    return response.data;
  },

  async deleteActivity(id) {
    const response = await apiClient.delete(`/studio/activities/${id}`);
    return response.data;
  },

  async approveActivity(id) {
    const response = await apiClient.post(`/studio/activities/${id}/approve`);
    return response.data;
  },

  async publishActivity(id, classroomId) {
    const response = await apiClient.post(`/studio/activities/${id}/publish`, { classroomId });
    return response.data;
  },

  async getMaterials(status = null) {
    const response = await apiClient.get('/studio/materials', {
      params: status ? { status } : undefined,
    });
    return response.data;
  },

  async updateMaterial(id, payload) {
    const response = await apiClient.put(`/studio/materials/${id}`, payload);
    return response.data;
  },

  async deleteMaterial(id) {
    const response = await apiClient.delete(`/studio/materials/${id}`);
    return response.data;
  },

  async approveMaterial(id) {
    const response = await apiClient.post(`/studio/materials/${id}/approve`);
    return response.data;
  },

  async publishMaterial(id, classroomId) {
    const response = await apiClient.post(`/studio/materials/${id}/publish`, { classroomId });
    return response.data;
  },

  async getPublishedByClassroom(classroomId) {
    const response = await apiClient.get(`/studio/classrooms/${classroomId}/published`);
    return response.data;
  },
};

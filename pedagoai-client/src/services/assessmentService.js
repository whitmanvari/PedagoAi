import apiClient from './apiClient';

export const assessmentService = {
  async generateQuiz(payload) {
    const response = await apiClient.post('/ai/quiz', payload, { timeout: 120000 });
    return response.data;
  },

  async analyzeMisconceptions(submissionId) {
    const response = await apiClient.post(
      '/ai/misconception-analysis',
      { submissionId },
      { timeout: 120000 }
    );
    return response.data;
  },

  async getMyQuizzes(status = null) {
    const response = await apiClient.get('/quizzes', {
      params: status ? { status } : undefined,
    });
    return response.data;
  },

  async getPublishedQuizzesByClassroom(classroomId) {
    const response = await apiClient.get(`/quizzes/classrooms/${classroomId}`);
    return response.data;
  },

  async getQuizDetail(quizId) {
    const response = await apiClient.get(`/quizzes/${quizId}`);
    return response.data;
  },

  async updateQuiz(quizId, payload) {
    const response = await apiClient.put(`/quizzes/${quizId}`, payload);
    return response.data;
  },

  async deleteQuiz(quizId) {
    const response = await apiClient.delete(`/quizzes/${quizId}`);
    return response.data;
  },

  async approveQuiz(quizId) {
    const response = await apiClient.post(`/quizzes/${quizId}/approve`);
    return response.data;
  },

  async publishQuiz(quizId, classroomId) {
    const response = await apiClient.post(`/quizzes/${quizId}/publish`, { classroomId });
    return response.data;
  },

  async submitQuiz(quizId, answers) {
    const response = await apiClient.post(`/quizzes/${quizId}/submit`, { answers });
    return response.data;
  },

  async getMySubmission(quizId) {
    const response = await apiClient.get(`/quizzes/${quizId}/my-submission`);
    return response.data;
  },

  async getQuizSubmissions(quizId) {
    const response = await apiClient.get(`/quizzes/${quizId}/submissions`);
    return response.data;
  },

  async getSubmissionDetail(submissionId) {
    const response = await apiClient.get(`/quizzes/submissions/${submissionId}`);
    return response.data;
  },

  async reviewSubmission(submissionId, payload) {
    const response = await apiClient.post(`/quizzes/submissions/${submissionId}/review`, payload);
    return response.data;
  },

  async approveMisconceptionAnalysis(analysisId) {
    const response = await apiClient.post(`/quizzes/misconceptions/${analysisId}/approve`);
    return response.data;
  },
};

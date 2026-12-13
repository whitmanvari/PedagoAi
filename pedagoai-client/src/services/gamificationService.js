import apiClient from './apiClient';

export const gamificationService = {
  async getMyProfile() {
    const response = await apiClient.get('/gamification/me');
    return response.data;
  },

  async completeOnboarding(payload) {
    const response = await apiClient.post('/gamification/onboarding', payload);
    return response.data;
  },

  async claimQuest(studentQuestId) {
    const response = await apiClient.post(`/gamification/quests/${studentQuestId}/claim`);
    return response.data;
  },

  async unlockReward(rewardItemId) {
    const response = await apiClient.post(`/gamification/rewards/${rewardItemId}/unlock`);
    return response.data;
  },

  async equipReward(rewardItemId) {
    const response = await apiClient.post(`/gamification/rewards/${rewardItemId}/equip`);
    return response.data;
  },

  async getClassroomLeaderboard(classroomId) {
    const response = await apiClient.get(`/gamification/classrooms/${classroomId}/leaderboard`);
    return response.data;
  },

  async awardBonusXp(classroomId, payload) {
    const response = await apiClient.post(`/gamification/classrooms/${classroomId}/award-bonus`, payload);
    return response.data;
  },

  async getClassroomDuels(classroomId) {
    const response = await apiClient.get(`/gamification/classrooms/${classroomId}/duels`);
    return response.data;
  },

  async createDuel(classroomId, payload) {
    const response = await apiClient.post(`/gamification/classrooms/${classroomId}/duels`, payload);
    return response.data;
  },

  async acceptDuel(duelId, payload) {
    const response = await apiClient.post(`/gamification/duels/${duelId}/accept`, payload);
    return response.data;
  },
};

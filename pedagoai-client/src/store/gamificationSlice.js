import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { gamificationService } from '../services/gamificationService';
import { logout } from './authSlice';

const extractError = (error, fallback) => ({
  message: error?.response?.data?.message || fallback,
  errorCode: error?.response?.data?.errorCode || 'REQUEST_FAILED',
  errors: error?.response?.data?.errors || null,
});

const buildCelebrationId = () =>
  `cel-${Date.now()}-${Math.random().toString(36).slice(2, 7)}`;

const detectProfileCelebration = (prevProfile, nextProfile, contextLabel) => {
  if (!prevProfile || !nextProfile) return null;

  const xpGained = Math.max(0, (nextProfile.totalXp || 0) - (prevProfile.totalXp || 0));
  const coinsGained = Math.max(0, (nextProfile.coins || 0) - (prevProfile.coins || 0));
  const leveledUp = (nextProfile.level || 1) > (prevProfile.level || 1);
  const leaguePromoted = Boolean(
    nextProfile.league && prevProfile.league && nextProfile.league !== prevProfile.league
  );

  const prevEarnedBadgeIds = new Set(
    (prevProfile.badges || []).filter((b) => b.isEarned).map((b) => b.badgeId)
  );
  const newlyEarnedBadges = (nextProfile.badges || [])
    .filter((b) => b.isEarned && !prevEarnedBadgeIds.has(b.badgeId))
    .map((b) => b.name);

  const prevCompletedQuestIds = new Set(
    (prevProfile.activeQuests || []).filter((q) => q.isCompleted).map((q) => q.studentQuestId)
  );
  const newlyCompletedQuests = (nextProfile.activeQuests || [])
    .filter((q) => q.isCompleted && !prevCompletedQuestIds.has(q.studentQuestId))
    .map((q) => q.title);

  if (
    xpGained <= 0 &&
    coinsGained <= 0 &&
    !leveledUp &&
    !leaguePromoted &&
    newlyEarnedBadges.length === 0 &&
    newlyCompletedQuests.length === 0
  ) {
    return null;
  }

  let title = contextLabel || 'Harika İlerleme!';
  if (leaguePromoted) {
    title = `${nextProfile.leagueDisplayName} Ligine Yükseldin!`;
  } else if (leveledUp) {
    title = `Seviye ${nextProfile.level} Oldun!`;
  } else if (newlyEarnedBadges.length > 0) {
    title = 'Yeni Rozet Kazandın!';
  } else if (newlyCompletedQuests.length > 0) {
    title = 'Görev Tamamlandı!';
  }

  return {
    id: buildCelebrationId(),
    title,
    subtitle: leveledUp
      ? `Yeni ünvanın: ${nextProfile.title}`
      : newlyCompletedQuests.length > 0
        ? 'Yolculuk & Başarılar ekranından görev ödülünü toplayabilirsin.'
        : 'Öğrenme adımların XP ve PedagoPuan olarak profiline eklendi.',
    xpGained,
    coinsGained,
    leveledUp,
    newLevel: leveledUp ? nextProfile.level : null,
    leaguePromoted,
    newLeagueDisplayName: leaguePromoted ? nextProfile.leagueDisplayName : null,
    badges: newlyEarnedBadges,
    completedQuests: newlyCompletedQuests,
  };
};

export const fetchMyGamificationProfile = createAsyncThunk(
  'gamification/fetchMyProfile',
  async (options = {}, { getState, rejectWithValue }) => {
    try {
      const prevProfile = getState().gamification.profile;
      const response = await gamificationService.getMyProfile();
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Oyunlaştırma profili yüklenemedi.',
        });
      }
      return {
        profile: response.data,
        prevProfile,
        triggerCelebration: Boolean(options?.triggerCelebration),
        contextLabel: options?.contextLabel || '',
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Oyunlaştırma profili alınamadı.'));
    }
  }
);

export const completeGamificationOnboarding = createAsyncThunk(
  'gamification/completeOnboarding',
  async (payload, { getState, rejectWithValue }) => {
    try {
      const prevProfile = getState().gamification.profile;
      const response = await gamificationService.completeOnboarding(payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Öğrenme tercihleri kaydedilemedi.',
          errors: response?.errors || null,
        });
      }
      return {
        result: response.data,
        message: response.message,
        prevProfile,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Karşılama tercihleri kaydedilemedi.'));
    }
  }
);

export const claimStudentQuest = createAsyncThunk(
  'gamification/claimQuest',
  async ({ studentQuestId, questTitle }, { getState, rejectWithValue }) => {
    try {
      const prevProfile = getState().gamification.profile;
      const response = await gamificationService.claimQuest(studentQuestId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Görev ödülü toplanamadı.',
        });
      }
      return {
        result: response.data,
        message: response.message,
        questTitle,
        prevProfile,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Görev ödülü toplanırken hata oluştu.'));
    }
  }
);

export const unlockGamificationReward = createAsyncThunk(
  'gamification/unlockReward',
  async (rewardItemId, { rejectWithValue }) => {
    try {
      const response = await gamificationService.unlockReward(rewardItemId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Ödül açılamadı.',
        });
      }
      return {
        result: response.data,
        message: response.message,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ödül açılırken hata oluştu.'));
    }
  }
);

export const equipGamificationReward = createAsyncThunk(
  'gamification/equipReward',
  async (rewardItemId, { rejectWithValue }) => {
    try {
      const response = await gamificationService.equipReward(rewardItemId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Ödül kuşanılamadı.',
        });
      }
      return {
        result: response.data,
        message: response.message,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ödül kuşanılırken hata oluştu.'));
    }
  }
);

export const fetchClassroomLeaderboard = createAsyncThunk(
  'gamification/fetchClassroomLeaderboard',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await gamificationService.getClassroomLeaderboard(classroomId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Sınıf liderlik tablosu yüklenemedi.',
        });
      }
      return { classroomId, data: response.data };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf liderlik tablosu alınamadı.'));
    }
  }
);

export const awardClassroomBonusXp = createAsyncThunk(
  'gamification/awardBonusXp',
  async ({ classroomId, payload }, { dispatch, rejectWithValue }) => {
    try {
      const response = await gamificationService.awardBonusXp(classroomId, payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Bonus XP gönderilemedi.',
          errors: response?.errors || null,
        });
      }
      dispatch(fetchClassroomLeaderboard(classroomId));
      return {
        data: response.data,
        message: response.message,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Bonus XP gönderilirken hata oluştu.'));
    }
  }
);

export const fetchClassroomDuelArena = createAsyncThunk(
  'gamification/fetchClassroomDuelArena',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await gamificationService.getClassroomDuels(classroomId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Düello arenası yüklenemedi.',
        });
      }
      return { classroomId, data: response.data };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Düello arenası bilgileri alınamadı.'));
    }
  }
);

export const createDuelChallenge = createAsyncThunk(
  'gamification/createDuelChallenge',
  async ({ classroomId, payload }, { dispatch, rejectWithValue }) => {
    try {
      const response = await gamificationService.createDuel(classroomId, payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Meydan okuma gönderilemedi.',
          errors: response?.errors || null,
        });
      }
      dispatch(fetchClassroomDuelArena(classroomId));
      return {
        data: response.data,
        message: response.message,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Düello meydan okuması oluşturulurken hata oluştu.'));
    }
  }
);

export const acceptDuelChallenge = createAsyncThunk(
  'gamification/acceptDuelChallenge',
  async ({ duelId, classroomId, payload }, { dispatch, rejectWithValue }) => {
    try {
      const response = await gamificationService.acceptDuel(duelId, payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Düello sonucu kaydedilemedi.',
          errors: response?.errors || null,
        });
      }
      if (classroomId) {
        dispatch(fetchClassroomDuelArena(classroomId));
        dispatch(fetchClassroomLeaderboard(classroomId));
      }
      dispatch(
        fetchMyGamificationProfile({
          triggerCelebration: true,
          contextLabel: '1v1 Bilgi Düellosu Tamamlandı!',
        })
      );
      return {
        data: response.data,
        message: response.message,
      };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Düello kabul edilirken hata oluştu.'));
    }
  }
);

const initialState = {
  profile: null,
  profileLoading: false,
  profileLoaded: false,
  profileError: null,
  actionLoading: false,
  activeActionId: null,
  leaderboardsByClassroom: {},
  leaderboardLoading: false,
  leaderboardError: null,
  bonusSubmitting: false,
  duelArenasByClassroom: {},
  duelArenaLoading: false,
  duelArenaError: null,
  duelSubmitting: false,
  celebrationQueue: [],
  onboardingDismissed: false,
};

const gamificationSlice = createSlice({
  name: 'gamification',
  initialState,
  reducers: {
    dismissCelebration(state) {
      state.celebrationQueue.shift();
    },
    clearCelebrations(state) {
      state.celebrationQueue = [];
    },
    dismissOnboardingForSession(state) {
      state.onboardingDismissed = true;
    },
    reopenOnboarding(state) {
      state.onboardingDismissed = false;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(logout, () => initialState)
      .addCase(fetchMyGamificationProfile.pending, (state) => {
        state.profileLoading = true;
        state.profileError = null;
      })
      .addCase(fetchMyGamificationProfile.fulfilled, (state, action) => {
        const { profile, prevProfile, triggerCelebration, contextLabel } = action.payload;
        state.profileLoading = false;
        state.profileLoaded = true;
        state.profile = profile;
        state.profileError = null;

        if (triggerCelebration && prevProfile) {
          const celebration = detectProfileCelebration(prevProfile, profile, contextLabel);
          if (celebration) {
            state.celebrationQueue.push(celebration);
          }
        }
      })
      .addCase(fetchMyGamificationProfile.rejected, (state, action) => {
        state.profileLoading = false;
        state.profileError = action.payload?.message || 'Oyunlaştırma profili yüklenemedi.';
      })
      .addCase(completeGamificationOnboarding.pending, (state) => {
        state.actionLoading = true;
        state.activeActionId = 'onboarding';
      })
      .addCase(completeGamificationOnboarding.fulfilled, (state, action) => {
        const { result, prevProfile } = action.payload;
        state.actionLoading = false;
        state.activeActionId = null;
        if (result?.profile) {
          state.profile = result.profile;
          state.profileLoaded = true;
        }
        state.onboardingDismissed = false;

        const nextLevel = result?.profile?.level ?? prevProfile?.level ?? 1;
        const leveledUp = Boolean(prevProfile && nextLevel > (prevProfile.level || 1));
        if (
          (result?.xpGained || 0) > 0 ||
          (result?.coinsGained || 0) > 0 ||
          (result?.newlyEarnedBadges || []).length > 0
        ) {
          state.celebrationQueue.push({
            id: buildCelebrationId(),
            title: 'PedagoAI Yolculuğuna Hoş Geldin!',
            subtitle: 'Öğrenme hedefin ve maskot teman kaydedildi. Hoş geldin ödüllerin hazır!',
            xpGained: result.xpGained || 0,
            coinsGained: result.coinsGained || 0,
            leveledUp,
            newLevel: leveledUp ? nextLevel : null,
            leaguePromoted: false,
            newLeagueDisplayName: null,
            badges: result.newlyEarnedBadges || [],
            completedQuests: [],
          });
        }
      })
      .addCase(completeGamificationOnboarding.rejected, (state) => {
        state.actionLoading = false;
        state.activeActionId = null;
      })
      .addCase(claimStudentQuest.pending, (state, action) => {
        state.actionLoading = true;
        state.activeActionId = action.meta.arg?.studentQuestId || null;
      })
      .addCase(claimStudentQuest.fulfilled, (state, action) => {
        const { result, questTitle, prevProfile } = action.payload;
        state.actionLoading = false;
        state.activeActionId = null;
        if (result?.profile) {
          state.profile = result.profile;
        }

        const nextProfile = result?.profile;
        const leveledUp = Boolean(
          prevProfile && nextProfile && (nextProfile.level || 1) > (prevProfile.level || 1)
        );
        const leaguePromoted = Boolean(
          prevProfile?.league &&
            nextProfile?.league &&
            nextProfile.league !== prevProfile.league
        );

        state.celebrationQueue.push({
          id: buildCelebrationId(),
          title: leaguePromoted
            ? `${nextProfile.leagueDisplayName} Ligine Yükseldin!`
            : leveledUp
              ? `Seviye ${nextProfile.level} Oldun!`
              : 'Görev Ödülü Toplandı!',
          subtitle: questTitle
            ? `"${questTitle}" görevini başarıyla tamamladın.`
            : 'Görev ödüllerin hesabına eklendi.',
          xpGained: result?.xpGained || 0,
          coinsGained: result?.coinsGained || 0,
          leveledUp,
          newLevel: leveledUp ? nextProfile.level : null,
          leaguePromoted,
          newLeagueDisplayName: leaguePromoted ? nextProfile.leagueDisplayName : null,
          badges: result?.newlyEarnedBadges || [],
          completedQuests: [],
        });
      })
      .addCase(claimStudentQuest.rejected, (state) => {
        state.actionLoading = false;
        state.activeActionId = null;
      })
      .addCase(unlockGamificationReward.pending, (state, action) => {
        state.actionLoading = true;
        state.activeActionId = action.meta.arg || null;
      })
      .addCase(unlockGamificationReward.fulfilled, (state, action) => {
        state.actionLoading = false;
        state.activeActionId = null;
        if (action.payload?.result?.profile) {
          state.profile = action.payload.result.profile;
        }
      })
      .addCase(unlockGamificationReward.rejected, (state) => {
        state.actionLoading = false;
        state.activeActionId = null;
      })
      .addCase(equipGamificationReward.pending, (state, action) => {
        state.actionLoading = true;
        state.activeActionId = action.meta.arg || null;
      })
      .addCase(equipGamificationReward.fulfilled, (state, action) => {
        state.actionLoading = false;
        state.activeActionId = null;
        if (action.payload?.result?.profile) {
          state.profile = action.payload.result.profile;
        }
      })
      .addCase(equipGamificationReward.rejected, (state) => {
        state.actionLoading = false;
        state.activeActionId = null;
      })
      .addCase(fetchClassroomLeaderboard.pending, (state) => {
        state.leaderboardLoading = true;
        state.leaderboardError = null;
      })
      .addCase(fetchClassroomLeaderboard.fulfilled, (state, action) => {
        state.leaderboardLoading = false;
        state.leaderboardError = null;
        state.leaderboardsByClassroom[action.payload.classroomId] = action.payload.data;
      })
      .addCase(fetchClassroomLeaderboard.rejected, (state, action) => {
        state.leaderboardLoading = false;
        state.leaderboardError = action.payload?.message || 'Liderlik tablosu yüklenemedi.';
      })
      .addCase(awardClassroomBonusXp.pending, (state) => {
        state.bonusSubmitting = true;
      })
      .addCase(awardClassroomBonusXp.fulfilled, (state) => {
        state.bonusSubmitting = false;
      })
      .addCase(awardClassroomBonusXp.rejected, (state) => {
        state.bonusSubmitting = false;
      })
      .addCase(fetchClassroomDuelArena.pending, (state) => {
        state.duelArenaLoading = true;
        state.duelArenaError = null;
      })
      .addCase(fetchClassroomDuelArena.fulfilled, (state, action) => {
        state.duelArenaLoading = false;
        state.duelArenaError = null;
        state.duelArenasByClassroom[action.payload.classroomId] = action.payload.data;
      })
      .addCase(fetchClassroomDuelArena.rejected, (state, action) => {
        state.duelArenaLoading = false;
        state.duelArenaError = action.payload?.message || 'Düello arenası yüklenemedi.';
      })
      .addCase(createDuelChallenge.pending, (state) => {
        state.duelSubmitting = true;
      })
      .addCase(createDuelChallenge.fulfilled, (state) => {
        state.duelSubmitting = false;
      })
      .addCase(createDuelChallenge.rejected, (state) => {
        state.duelSubmitting = false;
      })
      .addCase(acceptDuelChallenge.pending, (state) => {
        state.duelSubmitting = true;
      })
      .addCase(acceptDuelChallenge.fulfilled, (state) => {
        state.duelSubmitting = false;
      })
      .addCase(acceptDuelChallenge.rejected, (state) => {
        state.duelSubmitting = false;
      });
  },
});

export const {
  dismissCelebration,
  clearCelebrations,
  dismissOnboardingForSession,
  reopenOnboarding,
} = gamificationSlice.actions;

export default gamificationSlice.reducer;

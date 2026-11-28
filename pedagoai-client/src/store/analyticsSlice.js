import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { analyticsService } from '../services/analyticsService';

const extractError = (error, fallbackMessage) => {
  const data = error?.response?.data;
  return {
    message: data?.message || fallbackMessage,
    errorCode: data?.errorCode || 'REQUEST_FAILED',
    errors: data?.errors || null,
  };
};

export const fetchClassroomDashboard = createAsyncThunk(
  'analytics/fetchClassroomDashboard',
  async (classroomId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.getClassroomDashboard(classroomId);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf analitik verileri yüklenemedi.'));
    }
  }
);

export const fetchClassroomExitTickets = createAsyncThunk(
  'analytics/fetchClassroomExitTickets',
  async (classroomId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.getClassroomExitTickets(classroomId);
      return res.data || [];
    } catch (error) {
      return rejectWithValue(extractError(error, 'Exit Ticket listesi yüklenemedi.'));
    }
  }
);

export const createExitTicket = createAsyncThunk(
  'analytics/createExitTicket',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await analyticsService.createExitTicket(payload);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Exit Ticket oluşturulamadı.'));
    }
  }
);

export const publishExitTicket = createAsyncThunk(
  'analytics/publishExitTicket',
  async (exitTicketId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.publishExitTicket(exitTicketId);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Exit Ticket yayınlanamadı.'));
    }
  }
);

export const closeExitTicket = createAsyncThunk(
  'analytics/closeExitTicket',
  async (exitTicketId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.closeExitTicket(exitTicketId);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Exit Ticket kapatılamadı.'));
    }
  }
);

export const fetchClassroomRecommendations = createAsyncThunk(
  'analytics/fetchClassroomRecommendations',
  async (classroomId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.getClassroomRecommendations(classroomId);
      return res.data || [];
    } catch (error) {
      return rejectWithValue(extractError(error, 'Pedagojik öneriler yüklenemedi.'));
    }
  }
);

export const generatePedagogicalRecommendations = createAsyncThunk(
  'analytics/generateRecommendations',
  async (classroomId, { rejectWithValue }) => {
    try {
      const res = await analyticsService.generateRecommendations(classroomId);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'AI pedagojik önerisi üretilemedi.'));
    }
  }
);

export const updateRecommendationStatus = createAsyncThunk(
  'analytics/updateRecommendationStatus',
  async ({ recommendationId, status }, { rejectWithValue }) => {
    try {
      const res = await analyticsService.updateRecommendationStatus(recommendationId, status);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Öneri durumu güncellenemedi.'));
    }
  }
);

export const fetchStudentProgressForTeacher = createAsyncThunk(
  'analytics/fetchStudentProgressForTeacher',
  async ({ classroomId, studentId }, { rejectWithValue }) => {
    try {
      const res = await analyticsService.getStudentProgressForTeacher(classroomId, studentId);
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Öğrenci gelişim verileri yüklenemedi.'));
    }
  }
);

export const fetchMyProgress = createAsyncThunk(
  'analytics/fetchMyProgress',
  async (_, { rejectWithValue }) => {
    try {
      const res = await analyticsService.getMyProgress();
      return res.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Kişisel gelişim verilerin yüklenemedi.'));
    }
  }
);

const initialState = {
  dashboard: null,
  exitTickets: [],
  recommendations: [],
  studentProgress: null,
  myProgress: null,
  dashboardLoading: false,
  exitTicketsLoading: false,
  recommendationsLoading: false,
  generatingRecommendation: false,
  progressLoading: false,
  savingTicket: false,
  error: null,
};

const analyticsSlice = createSlice({
  name: 'analytics',
  initialState,
  reducers: {
    clearAnalyticsError(state) {
      state.error = null;
    },
    clearClassroomAnalytics(state) {
      state.dashboard = null;
      state.exitTickets = [];
      state.recommendations = [];
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(fetchClassroomDashboard.pending, (state) => {
        state.dashboardLoading = true;
        state.error = null;
      })
      .addCase(fetchClassroomDashboard.fulfilled, (state, action) => {
        state.dashboardLoading = false;
        state.dashboard = action.payload;
      })
      .addCase(fetchClassroomDashboard.rejected, (state, action) => {
        state.dashboardLoading = false;
        state.error = action.payload?.message || 'Analitik paneli yüklenemedi.';
      })
      .addCase(fetchClassroomExitTickets.pending, (state) => {
        state.exitTicketsLoading = true;
      })
      .addCase(fetchClassroomExitTickets.fulfilled, (state, action) => {
        state.exitTicketsLoading = false;
        state.exitTickets = action.payload;
      })
      .addCase(fetchClassroomExitTickets.rejected, (state) => {
        state.exitTicketsLoading = false;
      })
      .addCase(createExitTicket.pending, (state) => {
        state.savingTicket = true;
      })
      .addCase(createExitTicket.fulfilled, (state, action) => {
        state.savingTicket = false;
        state.exitTickets = [action.payload, ...state.exitTickets];
      })
      .addCase(createExitTicket.rejected, (state) => {
        state.savingTicket = false;
      })
      .addCase(publishExitTicket.pending, (state) => {
        state.savingTicket = true;
      })
      .addCase(publishExitTicket.fulfilled, (state, action) => {
        state.savingTicket = false;
        state.exitTickets = state.exitTickets.map((t) =>
          t.id === action.payload.id ? action.payload : t
        );
      })
      .addCase(publishExitTicket.rejected, (state) => {
        state.savingTicket = false;
      })
      .addCase(closeExitTicket.pending, (state) => {
        state.savingTicket = true;
      })
      .addCase(closeExitTicket.fulfilled, (state, action) => {
        state.savingTicket = false;
        state.exitTickets = state.exitTickets.map((t) =>
          t.id === action.payload.id ? action.payload : t
        );
      })
      .addCase(closeExitTicket.rejected, (state) => {
        state.savingTicket = false;
      })
      .addCase(fetchClassroomRecommendations.pending, (state) => {
        state.recommendationsLoading = true;
      })
      .addCase(fetchClassroomRecommendations.fulfilled, (state, action) => {
        state.recommendationsLoading = false;
        state.recommendations = action.payload;
      })
      .addCase(fetchClassroomRecommendations.rejected, (state) => {
        state.recommendationsLoading = false;
      })
      .addCase(generatePedagogicalRecommendations.pending, (state) => {
        state.generatingRecommendation = true;
      })
      .addCase(generatePedagogicalRecommendations.fulfilled, (state, action) => {
        state.generatingRecommendation = false;
        state.recommendations = [action.payload, ...state.recommendations];
      })
      .addCase(generatePedagogicalRecommendations.rejected, (state) => {
        state.generatingRecommendation = false;
      })
      .addCase(updateRecommendationStatus.fulfilled, (state, action) => {
        state.recommendations = state.recommendations.map((r) =>
          r.id === action.payload.id ? action.payload : r
        );
      })
      .addCase(fetchStudentProgressForTeacher.pending, (state) => {
        state.progressLoading = true;
        state.error = null;
      })
      .addCase(fetchStudentProgressForTeacher.fulfilled, (state, action) => {
        state.progressLoading = false;
        state.studentProgress = action.payload;
      })
      .addCase(fetchStudentProgressForTeacher.rejected, (state, action) => {
        state.progressLoading = false;
        state.error = action.payload?.message || 'Öğrenci gelişim verisi yüklenemedi.';
      })
      .addCase(fetchMyProgress.pending, (state) => {
        state.progressLoading = true;
        state.error = null;
      })
      .addCase(fetchMyProgress.fulfilled, (state, action) => {
        state.progressLoading = false;
        state.myProgress = action.payload;
      })
      .addCase(fetchMyProgress.rejected, (state, action) => {
        state.progressLoading = false;
        state.error = action.payload?.message || 'Gelişim verilerin yüklenemedi.';
      });
  },
});

export const { clearAnalyticsError, clearClassroomAnalytics } = analyticsSlice.actions;
export default analyticsSlice.reducer;

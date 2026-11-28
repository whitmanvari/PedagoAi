import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { assessmentService } from '../services/assessmentService';
import { logout } from './authSlice';

const extractError = (error, fallbackMessage) => {
  const data = error?.response?.data;
  return {
    message: data?.message || fallbackMessage,
    errorCode: data?.errorCode || 'REQUEST_FAILED',
    errors: data?.errors || null,
  };
};

export const fetchTeacherQuizzes = createAsyncThunk(
  'assessment/fetchTeacherQuizzes',
  async (status = null, { rejectWithValue }) => {
    try {
      const res = await assessmentService.getMyQuizzes(status);
      return res?.success ? res.data || [] : rejectWithValue({ message: res?.message || 'Quizler yüklenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quizler yüklenirken bir hata oluştu.'));
    }
  }
);

export const generateAiQuiz = createAsyncThunk(
  'assessment/generateAiQuiz',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await assessmentService.generateQuiz(payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Quiz üretilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quiz üretilirken bir hata oluştu.'));
    }
  }
);

export const updateTeacherQuiz = createAsyncThunk(
  'assessment/updateQuiz',
  async ({ quizId, payload }, { rejectWithValue }) => {
    try {
      const res = await assessmentService.updateQuiz(quizId, payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Quiz güncellenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quiz güncellenirken bir hata oluştu.'));
    }
  }
);

export const deleteTeacherQuiz = createAsyncThunk(
  'assessment/deleteQuiz',
  async (quizId, { rejectWithValue }) => {
    try {
      const res = await assessmentService.deleteQuiz(quizId);
      return res?.success ? quizId : rejectWithValue({ message: res?.message || 'Quiz silinemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quiz silinirken bir hata oluştu.'));
    }
  }
);

export const approveTeacherQuiz = createAsyncThunk(
  'assessment/approveQuiz',
  async (quizId, { rejectWithValue }) => {
    try {
      const res = await assessmentService.approveQuiz(quizId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Quiz onaylanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quiz onaylanırken bir hata oluştu.'));
    }
  }
);

export const publishTeacherQuiz = createAsyncThunk(
  'assessment/publishQuiz',
  async ({ quizId, classroomId }, { rejectWithValue }) => {
    try {
      const res = await assessmentService.publishQuiz(quizId, classroomId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Quiz yayınlanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Quiz yayınlanırken bir hata oluştu.'));
    }
  }
);

export const fetchQuizSubmissions = createAsyncThunk(
  'assessment/fetchQuizSubmissions',
  async (quizId, { rejectWithValue }) => {
    try {
      const res = await assessmentService.getQuizSubmissions(quizId);
      return res?.success ? res.data || [] : rejectWithValue({ message: res?.message || 'Gönderimler yüklenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Gönderimler yüklenirken bir hata oluştu.'));
    }
  }
);

export const reviewStudentSubmission = createAsyncThunk(
  'assessment/reviewSubmission',
  async ({ submissionId, payload }, { rejectWithValue }) => {
    try {
      const res = await assessmentService.reviewSubmission(submissionId, payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Değerlendirme kaydedilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Değerlendirme onaylanırken bir hata oluştu.'));
    }
  }
);

export const runMisconceptionAnalysis = createAsyncThunk(
  'assessment/runMisconceptionAnalysis',
  async (submissionId, { rejectWithValue }) => {
    try {
      const res = await assessmentService.analyzeMisconceptions(submissionId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Kavram yanılgısı analizi üretilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Kavram yanılgısı analizi sırasında bir hata oluştu.'));
    }
  }
);

export const approveMisconceptionFeedback = createAsyncThunk(
  'assessment/approveMisconceptionFeedback',
  async (analysisId, { rejectWithValue }) => {
    try {
      const res = await assessmentService.approveMisconceptionAnalysis(analysisId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Analiz onaylanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Analiz onaylanırken bir hata oluştu.'));
    }
  }
);

const initialState = {
  quizzes: [],
  submissions: [],
  loadingList: false,
  submissionsLoading: false,
  generating: false,
  analyzing: false,
  saving: false,
  error: null,
  submissionsError: null,
};

const replaceById = (list, updated) => list.map((item) => (item.id === updated.id ? updated : item));

const assessmentSlice = createSlice({
  name: 'assessment',
  initialState,
  reducers: {
    clearAssessmentErrors(state) {
      state.error = null;
      state.submissionsError = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(logout, () => initialState)

      .addCase(fetchTeacherQuizzes.pending, (state) => {
        state.loadingList = true;
        state.error = null;
      })
      .addCase(fetchTeacherQuizzes.fulfilled, (state, action) => {
        state.loadingList = false;
        state.quizzes = action.payload;
      })
      .addCase(fetchTeacherQuizzes.rejected, (state, action) => {
        state.loadingList = false;
        state.error = action.payload?.message || 'Quizler yüklenemedi.';
      })

      .addCase(generateAiQuiz.pending, (state) => {
        state.generating = true;
        state.error = null;
      })
      .addCase(generateAiQuiz.fulfilled, (state, action) => {
        state.generating = false;
        state.quizzes = [action.payload, ...state.quizzes];
      })
      .addCase(generateAiQuiz.rejected, (state, action) => {
        state.generating = false;
        state.error = action.payload?.message || 'Quiz üretilemedi.';
      })

      .addCase(updateTeacherQuiz.pending, (state) => { state.saving = true; })
      .addCase(updateTeacherQuiz.fulfilled, (state, action) => {
        state.saving = false;
        state.quizzes = replaceById(state.quizzes, action.payload);
      })
      .addCase(updateTeacherQuiz.rejected, (state) => { state.saving = false; })

      .addCase(deleteTeacherQuiz.pending, (state) => { state.saving = true; })
      .addCase(deleteTeacherQuiz.fulfilled, (state, action) => {
        state.saving = false;
        state.quizzes = state.quizzes.filter((q) => q.id !== action.payload);
      })
      .addCase(deleteTeacherQuiz.rejected, (state) => { state.saving = false; })

      .addCase(approveTeacherQuiz.pending, (state) => { state.saving = true; })
      .addCase(approveTeacherQuiz.fulfilled, (state, action) => {
        state.saving = false;
        state.quizzes = replaceById(state.quizzes, action.payload);
      })
      .addCase(approveTeacherQuiz.rejected, (state) => { state.saving = false; })

      .addCase(publishTeacherQuiz.pending, (state) => { state.saving = true; })
      .addCase(publishTeacherQuiz.fulfilled, (state, action) => {
        state.saving = false;
        state.quizzes = replaceById(state.quizzes, action.payload);
      })
      .addCase(publishTeacherQuiz.rejected, (state) => { state.saving = false; })

      .addCase(fetchQuizSubmissions.pending, (state) => {
        state.submissionsLoading = true;
        state.submissionsError = null;
      })
      .addCase(fetchQuizSubmissions.fulfilled, (state, action) => {
        state.submissionsLoading = false;
        state.submissions = action.payload;
      })
      .addCase(fetchQuizSubmissions.rejected, (state, action) => {
        state.submissionsLoading = false;
        state.submissionsError = action.payload?.message || 'Gönderimler yüklenemedi.';
      })

      .addCase(reviewStudentSubmission.pending, (state) => { state.saving = true; })
      .addCase(reviewStudentSubmission.fulfilled, (state, action) => {
        state.saving = false;
        state.submissions = replaceById(state.submissions, action.payload);
      })
      .addCase(reviewStudentSubmission.rejected, (state) => { state.saving = false; })

      .addCase(runMisconceptionAnalysis.pending, (state) => {
        state.analyzing = true;
      })
      .addCase(runMisconceptionAnalysis.fulfilled, (state, action) => {
        state.analyzing = false;
        const analysis = action.payload;
        state.submissions = state.submissions.map((sub) =>
          sub.id === analysis.quizSubmissionId
            ? { ...sub, latestMisconceptionAnalysis: analysis }
            : sub
        );
      })
      .addCase(runMisconceptionAnalysis.rejected, (state) => {
        state.analyzing = false;
      })

      .addCase(approveMisconceptionFeedback.pending, (state) => { state.saving = true; })
      .addCase(approveMisconceptionFeedback.fulfilled, (state, action) => {
        state.saving = false;
        const updatedAnalysis = action.payload;
        state.submissions = state.submissions.map((sub) =>
          sub.id === updatedAnalysis.quizSubmissionId
            ? { ...sub, latestMisconceptionAnalysis: updatedAnalysis }
            : sub
        );
      })
      .addCase(approveMisconceptionFeedback.rejected, (state) => { state.saving = false; });
  },
});

export const { clearAssessmentErrors } = assessmentSlice.actions;
export default assessmentSlice.reducer;

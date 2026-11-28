import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { studioService } from '../services/studioService';
import { logout } from './authSlice';

const extractError = (error, fallbackMessage) => {
  const data = error?.response?.data;
  return {
    message: data?.message || fallbackMessage,
    errorCode: data?.errorCode || 'REQUEST_FAILED',
    errors: data?.errors || null,
  };
};

export const fetchLessonPlans = createAsyncThunk(
  'studio/fetchLessonPlans',
  async (status = null, { rejectWithValue }) => {
    try {
      const res = await studioService.getLessonPlans(status);
      return res?.success ? res.data || [] : rejectWithValue({ message: res?.message || 'Ders planları yüklenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planları yüklenirken bir hata oluştu.'));
    }
  }
);

export const generateLessonPlan = createAsyncThunk(
  'studio/generateLessonPlan',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await studioService.generateLessonPlan(payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Ders planı üretilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planı üretilirken bir hata oluştu.'));
    }
  }
);

export const updateLessonPlan = createAsyncThunk(
  'studio/updateLessonPlan',
  async ({ id, payload }, { rejectWithValue }) => {
    try {
      const res = await studioService.updateLessonPlan(id, payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Ders planı güncellenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planı güncellenirken bir hata oluştu.'));
    }
  }
);

export const deleteLessonPlan = createAsyncThunk(
  'studio/deleteLessonPlan',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.deleteLessonPlan(id);
      return res?.success ? id : rejectWithValue({ message: res?.message || 'Ders planı silinemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planı silinirken bir hata oluştu.'));
    }
  }
);

export const approveLessonPlan = createAsyncThunk(
  'studio/approveLessonPlan',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.approveLessonPlan(id);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Ders planı onaylanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planı onaylanırken bir hata oluştu.'));
    }
  }
);

export const publishLessonPlan = createAsyncThunk(
  'studio/publishLessonPlan',
  async ({ id, classroomId }, { rejectWithValue }) => {
    try {
      const res = await studioService.publishLessonPlan(id, classroomId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Ders planı yayınlanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Ders planı yayınlanırken bir hata oluştu.'));
    }
  }
);

export const recommendTeachingMethods = createAsyncThunk(
  'studio/recommendTeachingMethods',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await studioService.recommendTeachingMethods(payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Yöntem önerisi alınamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Öğretim yöntemi önerisi alınırken bir hata oluştu.'));
    }
  }
);

export const fetchActivities = createAsyncThunk(
  'studio/fetchActivities',
  async (status = null, { rejectWithValue }) => {
    try {
      const res = await studioService.getActivities(status);
      return res?.success ? res.data || [] : rejectWithValue({ message: res?.message || 'Etkinlikler yüklenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlikler yüklenirken bir hata oluştu.'));
    }
  }
);

export const generateActivity = createAsyncThunk(
  'studio/generateActivity',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await studioService.generateActivity(payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Etkinlik üretilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlik üretilirken bir hata oluştu.'));
    }
  }
);

export const updateActivity = createAsyncThunk(
  'studio/updateActivity',
  async ({ id, payload }, { rejectWithValue }) => {
    try {
      const res = await studioService.updateActivity(id, payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Etkinlik güncellenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlik güncellenirken bir hata oluştu.'));
    }
  }
);

export const deleteActivity = createAsyncThunk(
  'studio/deleteActivity',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.deleteActivity(id);
      return res?.success ? id : rejectWithValue({ message: res?.message || 'Etkinlik silinemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlik silinirken bir hata oluştu.'));
    }
  }
);

export const approveActivity = createAsyncThunk(
  'studio/approveActivity',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.approveActivity(id);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Etkinlik onaylanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlik onaylanırken bir hata oluştu.'));
    }
  }
);

export const publishActivity = createAsyncThunk(
  'studio/publishActivity',
  async ({ id, classroomId }, { rejectWithValue }) => {
    try {
      const res = await studioService.publishActivity(id, classroomId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Etkinlik yayınlanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Etkinlik yayınlanırken bir hata oluştu.'));
    }
  }
);

export const fetchMaterials = createAsyncThunk(
  'studio/fetchMaterials',
  async (status = null, { rejectWithValue }) => {
    try {
      const res = await studioService.getMaterials(status);
      return res?.success ? res.data || [] : rejectWithValue({ message: res?.message || 'Materyaller yüklenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyaller yüklenirken bir hata oluştu.'));
    }
  }
);

export const generateMaterial = createAsyncThunk(
  'studio/generateMaterial',
  async (payload, { rejectWithValue }) => {
    try {
      const res = await studioService.generateMaterial(payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Materyal üretilemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyal üretilirken bir hata oluştu.'));
    }
  }
);

export const updateMaterial = createAsyncThunk(
  'studio/updateMaterial',
  async ({ id, payload }, { rejectWithValue }) => {
    try {
      const res = await studioService.updateMaterial(id, payload);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Materyal güncellenemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyal güncellenirken bir hata oluştu.'));
    }
  }
);

export const deleteMaterial = createAsyncThunk(
  'studio/deleteMaterial',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.deleteMaterial(id);
      return res?.success ? id : rejectWithValue({ message: res?.message || 'Materyal silinemedi.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyal silinirken bir hata oluştu.'));
    }
  }
);

export const approveMaterial = createAsyncThunk(
  'studio/approveMaterial',
  async (id, { rejectWithValue }) => {
    try {
      const res = await studioService.approveMaterial(id);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Materyal onaylanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyal onaylanırken bir hata oluştu.'));
    }
  }
);

export const publishMaterial = createAsyncThunk(
  'studio/publishMaterial',
  async ({ id, classroomId }, { rejectWithValue }) => {
    try {
      const res = await studioService.publishMaterial(id, classroomId);
      return res?.success && res?.data ? res.data : rejectWithValue({ message: res?.message || 'Materyal yayınlanamadı.' });
    } catch (error) {
      return rejectWithValue(extractError(error, 'Materyal yayınlanırken bir hata oluştu.'));
    }
  }
);

const initialState = {
  lessonPlans: [],
  activities: [],
  materials: [],
  methodRecommendations: null,
  loadingList: false,
  generating: false,
  saving: false,
  error: null,
};

const replaceInList = (list, updated) => list.map((item) => (item.id === updated.id ? updated : item));

const studioSlice = createSlice({
  name: 'studio',
  initialState,
  reducers: {
    clearStudioError(state) {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(logout, () => initialState)

      .addCase(fetchLessonPlans.pending, (state) => {
        state.loadingList = true;
        state.error = null;
      })
      .addCase(fetchLessonPlans.fulfilled, (state, action) => {
        state.loadingList = false;
        state.lessonPlans = action.payload;
      })
      .addCase(fetchLessonPlans.rejected, (state, action) => {
        state.loadingList = false;
        state.error = action.payload?.message || 'Ders planları yüklenemedi.';
      })
      .addCase(generateLessonPlan.pending, (state) => {
        state.generating = true;
        state.error = null;
      })
      .addCase(generateLessonPlan.fulfilled, (state, action) => {
        state.generating = false;
        state.lessonPlans = [action.payload, ...state.lessonPlans];
      })
      .addCase(generateLessonPlan.rejected, (state, action) => {
        state.generating = false;
        state.error = action.payload?.message || 'Ders planı üretilemedi.';
      })
      .addCase(updateLessonPlan.pending, (state) => { state.saving = true; })
      .addCase(updateLessonPlan.fulfilled, (state, action) => {
        state.saving = false;
        state.lessonPlans = replaceInList(state.lessonPlans, action.payload);
      })
      .addCase(updateLessonPlan.rejected, (state) => { state.saving = false; })
      .addCase(deleteLessonPlan.pending, (state) => { state.saving = true; })
      .addCase(deleteLessonPlan.fulfilled, (state, action) => {
        state.saving = false;
        state.lessonPlans = state.lessonPlans.filter((x) => x.id !== action.payload);
      })
      .addCase(deleteLessonPlan.rejected, (state) => { state.saving = false; })
      .addCase(approveLessonPlan.pending, (state) => { state.saving = true; })
      .addCase(approveLessonPlan.fulfilled, (state, action) => {
        state.saving = false;
        state.lessonPlans = replaceInList(state.lessonPlans, action.payload);
      })
      .addCase(approveLessonPlan.rejected, (state) => { state.saving = false; })
      .addCase(publishLessonPlan.pending, (state) => { state.saving = true; })
      .addCase(publishLessonPlan.fulfilled, (state, action) => {
        state.saving = false;
        state.lessonPlans = replaceInList(state.lessonPlans, action.payload);
      })
      .addCase(publishLessonPlan.rejected, (state) => { state.saving = false; })

      .addCase(recommendTeachingMethods.pending, (state) => {
        state.generating = true;
        state.error = null;
      })
      .addCase(recommendTeachingMethods.fulfilled, (state, action) => {
        state.generating = false;
        state.methodRecommendations = action.payload;
      })
      .addCase(recommendTeachingMethods.rejected, (state, action) => {
        state.generating = false;
        state.error = action.payload?.message || 'Öğretim yöntemi önerisi alınamadı.';
      })

      .addCase(fetchActivities.pending, (state) => {
        state.loadingList = true;
        state.error = null;
      })
      .addCase(fetchActivities.fulfilled, (state, action) => {
        state.loadingList = false;
        state.activities = action.payload;
      })
      .addCase(fetchActivities.rejected, (state, action) => {
        state.loadingList = false;
        state.error = action.payload?.message || 'Etkinlikler yüklenemedi.';
      })
      .addCase(generateActivity.pending, (state) => {
        state.generating = true;
        state.error = null;
      })
      .addCase(generateActivity.fulfilled, (state, action) => {
        state.generating = false;
        state.activities = [action.payload, ...state.activities];
      })
      .addCase(generateActivity.rejected, (state, action) => {
        state.generating = false;
        state.error = action.payload?.message || 'Etkinlik üretilemedi.';
      })
      .addCase(updateActivity.pending, (state) => { state.saving = true; })
      .addCase(updateActivity.fulfilled, (state, action) => {
        state.saving = false;
        state.activities = replaceInList(state.activities, action.payload);
      })
      .addCase(updateActivity.rejected, (state) => { state.saving = false; })
      .addCase(deleteActivity.pending, (state) => { state.saving = true; })
      .addCase(deleteActivity.fulfilled, (state, action) => {
        state.saving = false;
        state.activities = state.activities.filter((x) => x.id !== action.payload);
      })
      .addCase(deleteActivity.rejected, (state) => { state.saving = false; })
      .addCase(approveActivity.pending, (state) => { state.saving = true; })
      .addCase(approveActivity.fulfilled, (state, action) => {
        state.saving = false;
        state.activities = replaceInList(state.activities, action.payload);
      })
      .addCase(approveActivity.rejected, (state) => { state.saving = false; })
      .addCase(publishActivity.pending, (state) => { state.saving = true; })
      .addCase(publishActivity.fulfilled, (state, action) => {
        state.saving = false;
        state.activities = replaceInList(state.activities, action.payload);
      })
      .addCase(publishActivity.rejected, (state) => { state.saving = false; })

      .addCase(fetchMaterials.pending, (state) => {
        state.loadingList = true;
        state.error = null;
      })
      .addCase(fetchMaterials.fulfilled, (state, action) => {
        state.loadingList = false;
        state.materials = action.payload;
      })
      .addCase(fetchMaterials.rejected, (state, action) => {
        state.loadingList = false;
        state.error = action.payload?.message || 'Materyaller yüklenemedi.';
      })
      .addCase(generateMaterial.pending, (state) => {
        state.generating = true;
        state.error = null;
      })
      .addCase(generateMaterial.fulfilled, (state, action) => {
        state.generating = false;
        state.materials = [action.payload, ...state.materials];
      })
      .addCase(generateMaterial.rejected, (state, action) => {
        state.generating = false;
        state.error = action.payload?.message || 'Materyal üretilemedi.';
      })
      .addCase(updateMaterial.pending, (state) => { state.saving = true; })
      .addCase(updateMaterial.fulfilled, (state, action) => {
        state.saving = false;
        state.materials = replaceInList(state.materials, action.payload);
      })
      .addCase(updateMaterial.rejected, (state) => { state.saving = false; })
      .addCase(deleteMaterial.pending, (state) => { state.saving = true; })
      .addCase(deleteMaterial.fulfilled, (state, action) => {
        state.saving = false;
        state.materials = state.materials.filter((x) => x.id !== action.payload);
      })
      .addCase(deleteMaterial.rejected, (state) => { state.saving = false; })
      .addCase(approveMaterial.pending, (state) => { state.saving = true; })
      .addCase(approveMaterial.fulfilled, (state, action) => {
        state.saving = false;
        state.materials = replaceInList(state.materials, action.payload);
      })
      .addCase(approveMaterial.rejected, (state) => { state.saving = false; })
      .addCase(publishMaterial.pending, (state) => { state.saving = true; })
      .addCase(publishMaterial.fulfilled, (state, action) => {
        state.saving = false;
        state.materials = replaceInList(state.materials, action.payload);
      })
      .addCase(publishMaterial.rejected, (state) => { state.saving = false; });
  },
});

export const { clearStudioError } = studioSlice.actions;
export default studioSlice.reducer;

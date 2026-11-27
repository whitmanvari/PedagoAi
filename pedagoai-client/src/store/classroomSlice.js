import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { classroomService } from '../services/classroomService';
import { logout } from './authSlice';

const extractError = (error, fallbackMessage) => {
  const data = error?.response?.data;
  return {
    message: data?.message || fallbackMessage,
    errorCode: data?.errorCode || 'REQUEST_FAILED',
    errors: data?.errors || null,
  };
};

export const fetchClassrooms = createAsyncThunk(
  'classrooms/fetchAll',
  async (includeArchived = false, { rejectWithValue }) => {
    try {
      const response = await classroomService.getClassrooms(includeArchived);
      if (!response?.success) {
        return rejectWithValue({ message: response?.message || 'Sınıflar yüklenemedi.' });
      }
      return response.data || [];
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıflar yüklenirken bir hata oluştu.'));
    }
  }
);

export const fetchClassroomDetail = createAsyncThunk(
  'classrooms/fetchDetail',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await classroomService.getClassroomDetail(classroomId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({ message: response?.message || 'Sınıf detayı yüklenemedi.' });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf detayı yüklenirken bir hata oluştu.'));
    }
  }
);

export const createClassroom = createAsyncThunk(
  'classrooms/create',
  async (payload, { rejectWithValue }) => {
    try {
      const response = await classroomService.createClassroom(payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Sınıf oluşturulamadı.',
          errors: response?.errors || null,
        });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf oluşturulurken bir hata oluştu.'));
    }
  }
);

export const updateClassroom = createAsyncThunk(
  'classrooms/update',
  async ({ classroomId, payload }, { rejectWithValue }) => {
    try {
      const response = await classroomService.updateClassroom(classroomId, payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Sınıf güncellenemedi.',
          errors: response?.errors || null,
        });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf güncellenirken bir hata oluştu.'));
    }
  }
);

export const archiveClassroom = createAsyncThunk(
  'classrooms/archive',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await classroomService.archiveClassroom(classroomId);
      if (!response?.success) {
        return rejectWithValue({ message: response?.message || 'Sınıf arşivlenemedi.' });
      }
      return classroomId;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıf arşivlenirken bir hata oluştu.'));
    }
  }
);

export const regenerateJoinCode = createAsyncThunk(
  'classrooms/regenerateJoinCode',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await classroomService.regenerateJoinCode(classroomId);
      if (!response?.success || !response?.data) {
        return rejectWithValue({ message: response?.message || 'Katılım kodu yenilenemedi.' });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Katılım kodu yenilenirken bir hata oluştu.'));
    }
  }
);

export const fetchClassroomStudents = createAsyncThunk(
  'classrooms/fetchStudents',
  async (classroomId, { rejectWithValue }) => {
    try {
      const response = await classroomService.getClassroomStudents(classroomId);
      if (!response?.success) {
        return rejectWithValue({ message: response?.message || 'Öğrenci listesi yüklenemedi.' });
      }
      return response.data || [];
    } catch (error) {
      return rejectWithValue(extractError(error, 'Öğrenci listesi yüklenirken bir hata oluştu.'));
    }
  }
);

export const removeClassroomStudent = createAsyncThunk(
  'classrooms/removeStudent',
  async ({ classroomId, studentId }, { rejectWithValue }) => {
    try {
      const response = await classroomService.removeStudent(classroomId, studentId);
      if (!response?.success) {
        return rejectWithValue({ message: response?.message || 'Öğrenci sınıftan çıkarılamadı.' });
      }
      return { classroomId, studentId };
    } catch (error) {
      return rejectWithValue(extractError(error, 'Öğrenci çıkarılırken bir hata oluştu.'));
    }
  }
);

export const joinClassroomByCode = createAsyncThunk(
  'classrooms/joinByCode',
  async (joinCode, { rejectWithValue }) => {
    try {
      const response = await classroomService.joinClassroom(joinCode);
      if (!response?.success || !response?.data) {
        return rejectWithValue({ message: response?.message || 'Sınıfa katılınamadı.' });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractError(error, 'Sınıfa katılırken bir hata oluştu.'));
    }
  }
);

const initialState = {
  items: [],
  selectedClassroom: null,
  students: [],
  loading: false,
  detailLoading: false,
  studentsLoading: false,
  submitting: false,
  error: null,
  detailError: null,
  studentsError: null,
};

const classroomSlice = createSlice({
  name: 'classrooms',
  initialState,
  reducers: {
    clearSelectedClassroom(state) {
      state.selectedClassroom = null;
      state.students = [];
      state.detailError = null;
      state.studentsError = null;
    },
    clearClassroomErrors(state) {
      state.error = null;
      state.detailError = null;
      state.studentsError = null;
    },
  },
  extraReducers: (builder) => {
    builder
      .addCase(logout, () => initialState)
      .addCase(fetchClassrooms.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(fetchClassrooms.fulfilled, (state, action) => {
        state.loading = false;
        state.items = action.payload;
      })
      .addCase(fetchClassrooms.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload?.message || 'Sınıflar yüklenemedi.';
      })
      .addCase(fetchClassroomDetail.pending, (state) => {
        state.detailLoading = true;
        state.detailError = null;
      })
      .addCase(fetchClassroomDetail.fulfilled, (state, action) => {
        state.detailLoading = false;
        state.selectedClassroom = action.payload;
      })
      .addCase(fetchClassroomDetail.rejected, (state, action) => {
        state.detailLoading = false;
        state.detailError = action.payload?.message || 'Sınıf detayı yüklenemedi.';
      })
      .addCase(createClassroom.pending, (state) => {
        state.submitting = true;
      })
      .addCase(createClassroom.fulfilled, (state, action) => {
        state.submitting = false;
        state.items = [action.payload, ...state.items];
      })
      .addCase(createClassroom.rejected, (state) => {
        state.submitting = false;
      })
      .addCase(updateClassroom.pending, (state) => {
        state.submitting = true;
      })
      .addCase(updateClassroom.fulfilled, (state, action) => {
        state.submitting = false;
        state.selectedClassroom = action.payload;
        state.items = state.items.map((item) =>
          item.id === action.payload.id ? { ...item, ...action.payload } : item
        );
      })
      .addCase(updateClassroom.rejected, (state) => {
        state.submitting = false;
      })
      .addCase(archiveClassroom.pending, (state) => {
        state.submitting = true;
      })
      .addCase(archiveClassroom.fulfilled, (state, action) => {
        state.submitting = false;
        const archivedId = action.payload;
        if (state.selectedClassroom?.id === archivedId) {
          state.selectedClassroom = { ...state.selectedClassroom, isArchived: true };
        }
        state.items = state.items.map((item) =>
          item.id === archivedId ? { ...item, isArchived: true } : item
        );
      })
      .addCase(archiveClassroom.rejected, (state) => {
        state.submitting = false;
      })
      .addCase(regenerateJoinCode.pending, (state) => {
        state.submitting = true;
      })
      .addCase(regenerateJoinCode.fulfilled, (state, action) => {
        state.submitting = false;
        const { classroomId, joinCode } = action.payload;
        if (state.selectedClassroom?.id === classroomId) {
          state.selectedClassroom = { ...state.selectedClassroom, joinCode };
        }
        state.items = state.items.map((item) =>
          item.id === classroomId ? { ...item, joinCode } : item
        );
      })
      .addCase(regenerateJoinCode.rejected, (state) => {
        state.submitting = false;
      })
      .addCase(fetchClassroomStudents.pending, (state) => {
        state.studentsLoading = true;
        state.studentsError = null;
      })
      .addCase(fetchClassroomStudents.fulfilled, (state, action) => {
        state.studentsLoading = false;
        state.students = action.payload;
      })
      .addCase(fetchClassroomStudents.rejected, (state, action) => {
        state.studentsLoading = false;
        state.studentsError = action.payload?.message || 'Öğrenciler yüklenemedi.';
      })
      .addCase(removeClassroomStudent.pending, (state) => {
        state.submitting = true;
      })
      .addCase(removeClassroomStudent.fulfilled, (state, action) => {
        state.submitting = false;
        const { classroomId, studentId } = action.payload;
        state.students = state.students.filter((s) => s.studentId !== studentId);
        if (state.selectedClassroom?.id === classroomId) {
          state.selectedClassroom = {
            ...state.selectedClassroom,
            studentCount: Math.max(0, (state.selectedClassroom.studentCount || 1) - 1),
          };
        }
        state.items = state.items.map((item) =>
          item.id === classroomId
            ? { ...item, studentCount: Math.max(0, (item.studentCount || 1) - 1) }
            : item
        );
      })
      .addCase(removeClassroomStudent.rejected, (state) => {
        state.submitting = false;
      })
      .addCase(joinClassroomByCode.pending, (state) => {
        state.submitting = true;
      })
      .addCase(joinClassroomByCode.fulfilled, (state, action) => {
        state.submitting = false;
        const exists = state.items.some((item) => item.id === action.payload.id);
        if (!exists) {
          state.items = [action.payload, ...state.items];
        }
      })
      .addCase(joinClassroomByCode.rejected, (state) => {
        state.submitting = false;
      });
  },
});

export const { clearSelectedClassroom, clearClassroomErrors } = classroomSlice.actions;
export default classroomSlice.reducer;

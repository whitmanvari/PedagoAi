import { createAsyncThunk, createSlice } from '@reduxjs/toolkit';
import { authService } from '../services/authService';

const TOKEN_KEY = 'pedagoai_token';
const USER_KEY = 'pedagoai_user';

const loadStoredUser = () => {
  try {
    const raw = localStorage.getItem(USER_KEY);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
};

const extractApiError = (error, fallbackMessage) => {
  const data = error?.response?.data;
  return {
    message: data?.message || fallbackMessage,
    errorCode: data?.errorCode || 'REQUEST_FAILED',
    errors: data?.errors || null,
  };
};

export const loginUser = createAsyncThunk(
  'auth/login',
  async (credentials, { rejectWithValue }) => {
    try {
      const response = await authService.login(credentials);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Giriş başarısız.',
          errorCode: response?.errorCode || 'LOGIN_FAILED',
          errors: response?.errors || null,
        });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractApiError(error, 'Sunucuya bağlanılamadı.'));
    }
  }
);

export const registerUser = createAsyncThunk(
  'auth/register',
  async (payload, { rejectWithValue }) => {
    try {
      const response = await authService.register(payload);
      if (!response?.success || !response?.data) {
        return rejectWithValue({
          message: response?.message || 'Kayıt başarısız.',
          errorCode: response?.errorCode || 'REGISTER_FAILED',
          errors: response?.errors || null,
        });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractApiError(error, 'Kayıt sırasında sunucu hatası oluştu.'));
    }
  }
);

export const fetchCurrentUser = createAsyncThunk(
  'auth/fetchCurrentUser',
  async (_, { rejectWithValue }) => {
    try {
      const response = await authService.getMe();
      if (!response?.success || !response?.data) {
        return rejectWithValue({ message: response?.message || 'Kullanıcı oturumu doğrulanamadı.' });
      }
      return response.data;
    } catch (error) {
      return rejectWithValue(extractApiError(error, 'Oturum doğrulanamadı.'));
    }
  }
);

const storedToken = localStorage.getItem(TOKEN_KEY);
const storedUser = loadStoredUser();

const authSlice = createSlice({
  name: 'auth',
  initialState: {
    token: storedToken || null,
    user: storedUser,
    role: storedUser?.role || null,
    isAuthenticated: Boolean(storedToken && storedUser),
    loading: false,
    initializing: Boolean(storedToken),
    error: null,
    fieldErrors: null,
  },
  reducers: {
    logout(state) {
      state.token = null;
      state.user = null;
      state.role = null;
      state.isAuthenticated = false;
      state.loading = false;
      state.initializing = false;
      state.error = null;
      state.fieldErrors = null;
      localStorage.removeItem(TOKEN_KEY);
      localStorage.removeItem(USER_KEY);
    },
    clearAuthError(state) {
      state.error = null;
      state.fieldErrors = null;
    },
  },
  extraReducers: (builder) => {
    const handleAuthSuccess = (state, action) => {
      const { accessToken, user } = action.payload;
      state.loading = false;
      state.initializing = false;
      state.token = accessToken;
      state.user = user;
      state.role = user?.role || null;
      state.isAuthenticated = true;
      state.error = null;
      state.fieldErrors = null;
      localStorage.setItem(TOKEN_KEY, accessToken);
      localStorage.setItem(USER_KEY, JSON.stringify(user));
    };

    const handleAuthFailure = (state, action) => {
      state.loading = false;
      state.error = action.payload?.message || 'İşlem başarısız.';
      state.fieldErrors = action.payload?.errors || null;
    };

    builder
      .addCase(loginUser.pending, (state) => {
        state.loading = true;
        state.error = null;
        state.fieldErrors = null;
      })
      .addCase(loginUser.fulfilled, handleAuthSuccess)
      .addCase(loginUser.rejected, handleAuthFailure)
      .addCase(registerUser.pending, (state) => {
        state.loading = true;
        state.error = null;
        state.fieldErrors = null;
      })
      .addCase(registerUser.fulfilled, handleAuthSuccess)
      .addCase(registerUser.rejected, handleAuthFailure)
      .addCase(fetchCurrentUser.pending, (state) => {
        state.initializing = true;
      })
      .addCase(fetchCurrentUser.fulfilled, (state, action) => {
        state.initializing = false;
        state.user = action.payload;
        state.role = action.payload?.role || null;
        state.isAuthenticated = true;
        localStorage.setItem(USER_KEY, JSON.stringify(action.payload));
      })
      .addCase(fetchCurrentUser.rejected, (state) => {
        state.initializing = false;
        state.token = null;
        state.user = null;
        state.role = null;
        state.isAuthenticated = false;
        localStorage.removeItem(TOKEN_KEY);
        localStorage.removeItem(USER_KEY);
      });
  },
});

export const { logout, clearAuthError } = authSlice.actions;
export default authSlice.reducer;

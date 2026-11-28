import { configureStore } from '@reduxjs/toolkit';
import authReducer, { logout } from '../store/authSlice';
import classroomReducer from '../store/classroomSlice';
import studioReducer from '../store/studioSlice';
import assessmentReducer from '../store/assessmentSlice';
import analyticsReducer from '../store/analyticsSlice';
import uiReducer, { addToast } from '../store/uiSlice';
import { bindApiInterceptors } from '../services/apiClient';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    classrooms: classroomReducer,
    studio: studioReducer,
    assessment: assessmentReducer,
    analytics: analyticsReducer,
    ui: uiReducer,
  },
});

bindApiInterceptors(store, {
  logoutAction: logout,
  addToastAction: addToast,
});

export default store;

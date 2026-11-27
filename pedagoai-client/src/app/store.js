import { configureStore } from '@reduxjs/toolkit';
import authReducer, { logout } from '../store/authSlice';
import classroomReducer from '../store/classroomSlice';
import uiReducer, { addToast } from '../store/uiSlice';
import { bindApiInterceptors } from '../services/apiClient';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    classrooms: classroomReducer,
    ui: uiReducer,
  },
});

bindApiInterceptors(store, {
  logoutAction: logout,
  addToastAction: addToast,
});

export default store;

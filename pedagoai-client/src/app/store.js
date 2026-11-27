import { configureStore } from '@reduxjs/toolkit';
import authReducer, { logout } from '../store/authSlice';
import uiReducer, { addToast } from '../store/uiSlice';
import { bindApiInterceptors } from '../services/apiClient';

export const store = configureStore({
  reducer: {
    auth: authReducer,
    ui: uiReducer,
  },
});

bindApiInterceptors(store, {
  logoutAction: logout,
  addToastAction: addToast,
});

export default store;

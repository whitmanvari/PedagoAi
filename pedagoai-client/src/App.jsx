import { useEffect } from 'react';
import { RouterProvider } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import { router } from './app/router';
import { fetchCurrentUser } from './store/authSlice';
import ToastContainer from './components/common/ToastContainer';

export default function App() {
  const dispatch = useDispatch();
  const { token } = useSelector((state) => state.auth);

  useEffect(() => {
    if (token) {
      dispatch(fetchCurrentUser());
    }
  }, [dispatch, token]);

  return (
    <>
      <RouterProvider router={router} />
      <ToastContainer />
    </>
  );
}

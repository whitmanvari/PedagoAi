import { Navigate, Outlet } from 'react-router-dom';
import { useSelector } from 'react-redux';
import LoadingSpinner from '../common/LoadingSpinner';

export const getHomeRouteByRole = (role) => {
  if (role === 'Teacher') return '/teacher/dashboard';
  if (role === 'Student') return '/student/workspace';
  if (role === 'Admin') return '/admin/dashboard';
  return '/login';
};

export default function GuestRoute() {
  const { isAuthenticated, role, initializing } = useSelector((state) => state.auth);

  if (initializing) {
    return <LoadingSpinner fullScreen message="Yönlendiriliyor..." />;
  }

  if (isAuthenticated && role) {
    return <Navigate to={getHomeRouteByRole(role)} replace />;
  }

  return <Outlet />;
}

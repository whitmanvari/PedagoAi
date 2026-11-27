import { createBrowserRouter, Navigate } from 'react-router-dom';
import { useSelector } from 'react-redux';
import AppShell from '../components/layout/AppShell';
import GuestRoute, { getHomeRouteByRole } from '../components/guards/GuestRoute';
import ProtectedRoute from '../components/guards/ProtectedRoute';
import RoleRoute from '../components/guards/RoleRoute';
import LoginPage from '../pages/auth/LoginPage';
import RegisterPage from '../pages/auth/RegisterPage';
import TeacherDashboardPage from '../pages/teacher/TeacherDashboardPage';
import ClassroomsPage from '../pages/teacher/ClassroomsPage';
import ClassroomDetailPage from '../pages/teacher/ClassroomDetailPage';
import StudentWorkspacePage from '../pages/student/StudentWorkspacePage';
import StudentClassroomsPage from '../pages/student/StudentClassroomsPage';
import StudentClassroomDetailPage from '../pages/student/StudentClassroomDetailPage';
import AdminDashboardPage from '../pages/admin/AdminDashboardPage';
import ForbiddenPage from '../pages/shared/ForbiddenPage';
import NotFoundPage from '../pages/shared/NotFoundPage';

function RootRedirect() {
  const { isAuthenticated, role } = useSelector((state) => state.auth);
  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }
  return <Navigate to={getHomeRouteByRole(role)} replace />;
}

export const router = createBrowserRouter([
  {
    path: '/',
    element: <RootRedirect />,
  },
  {
    element: <GuestRoute />,
    children: [
      { path: '/login', element: <LoginPage /> },
      { path: '/register', element: <RegisterPage /> },
    ],
  },
  {
    element: <ProtectedRoute />,
    children: [
      {
        element: <AppShell />,
        children: [
          {
            element: <RoleRoute allowedRoles={['Teacher']} />,
            children: [
              { path: '/teacher/dashboard', element: <TeacherDashboardPage /> },
              { path: '/teacher/classrooms', element: <ClassroomsPage /> },
              { path: '/teacher/classrooms/:classroomId', element: <ClassroomDetailPage /> },
            ],
          },
          {
            element: <RoleRoute allowedRoles={['Student']} />,
            children: [
              { path: '/student/workspace', element: <StudentWorkspacePage /> },
              { path: '/student/classrooms', element: <StudentClassroomsPage /> },
              { path: '/student/classrooms/:classroomId', element: <StudentClassroomDetailPage /> },
            ],
          },
          {
            element: <RoleRoute allowedRoles={['Admin']} />,
            children: [
              { path: '/admin/dashboard', element: <AdminDashboardPage /> },
            ],
          },
        ],
      },
    ],
  },
  { path: '/forbidden', element: <ForbiddenPage /> },
  { path: '*', element: <NotFoundPage /> },
]);

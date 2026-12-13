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
import LessonPlannerPage from '../pages/teacher/LessonPlannerPage';
import TeachingMethodsPage from '../pages/teacher/TeachingMethodsPage';
import ActivityGeneratorPage from '../pages/teacher/ActivityGeneratorPage';
import LearningMaterialsPage from '../pages/teacher/LearningMaterialsPage';
import AssessmentStudioPage from '../pages/teacher/AssessmentStudioPage';
import QuizSubmissionsPage from '../pages/teacher/QuizSubmissionsPage';
import AnalyticsDashboardPage from '../pages/teacher/AnalyticsDashboardPage';
import StudentProgressDetailPage from '../pages/teacher/StudentProgressDetailPage';
import StudentWorkspacePage from '../pages/student/StudentWorkspacePage';
import StudentClassroomsPage from '../pages/student/StudentClassroomsPage';
import StudentClassroomDetailPage from '../pages/student/StudentClassroomDetailPage';
import StudentQuizTakePage from '../pages/student/StudentQuizTakePage';
import StudentExitTicketPage from '../pages/student/StudentExitTicketPage';
import StudentProgressPage from '../pages/student/StudentProgressPage';
import StudentGamificationPage from '../pages/student/StudentGamificationPage';
import StudentMiniGamePage from '../pages/student/StudentMiniGamePage';
import StudentDuelArenaPage from '../pages/student/StudentDuelArenaPage';
import StudentSocraticAssistantPage from '../pages/student/StudentSocraticAssistantPage';
import AdminDashboardPage from '../pages/admin/AdminDashboardPage';
import AdminUsersPage from '../pages/admin/AdminUsersPage';
import AdminAiUsagePage from '../pages/admin/AdminAiUsagePage';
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
              { path: '/teacher/studio', element: <Navigate to="/teacher/studio/lesson-plans" replace /> },
              { path: '/teacher/studio/lesson-plans', element: <LessonPlannerPage /> },
              { path: '/teacher/studio/teaching-methods', element: <TeachingMethodsPage /> },
              { path: '/teacher/studio/activities', element: <ActivityGeneratorPage /> },
              { path: '/teacher/studio/materials', element: <LearningMaterialsPage /> },
              { path: '/teacher/assessments', element: <AssessmentStudioPage /> },
              { path: '/teacher/assessments/:quizId/submissions', element: <QuizSubmissionsPage /> },
              { path: '/teacher/analytics', element: <AnalyticsDashboardPage /> },
              { path: '/teacher/analytics/:classroomId', element: <AnalyticsDashboardPage /> },
              {
                path: '/teacher/analytics/:classroomId/students/:studentId',
                element: <StudentProgressDetailPage />,
              },
            ],
          },
          {
            element: <RoleRoute allowedRoles={['Student']} />,
            children: [
              { path: '/student/workspace', element: <StudentWorkspacePage /> },
              { path: '/student/classrooms', element: <StudentClassroomsPage /> },
              { path: '/student/classrooms/:classroomId', element: <StudentClassroomDetailPage /> },
              { path: '/student/quizzes/:quizId', element: <StudentQuizTakePage /> },
              { path: '/student/exit-tickets/:exitTicketId', element: <StudentExitTicketPage /> },
              { path: '/student/progress', element: <StudentProgressPage /> },
              { path: '/student/journey', element: <StudentGamificationPage /> },
              { path: '/student/game', element: <StudentMiniGamePage /> },
              { path: '/student/duels', element: <StudentDuelArenaPage /> },
              { path: '/student/socratic', element: <StudentSocraticAssistantPage /> },
              {
                path: '/student/classrooms/:classroomId/socratic',
                element: <StudentSocraticAssistantPage />,
              },
            ],
          },
          {
            element: <RoleRoute allowedRoles={['Admin']} />,
            children: [
              { path: '/admin/dashboard', element: <AdminDashboardPage /> },
              { path: '/admin/users', element: <AdminUsersPage /> },
              { path: '/admin/ai-usage', element: <AdminAiUsagePage /> },
            ],
          },
        ],
      },
    ],
  },
  { path: '/forbidden', element: <ForbiddenPage /> },
  { path: '*', element: <NotFoundPage /> },
]);

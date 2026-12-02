import { useEffect } from 'react';
import { Outlet } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import Sidebar from './Sidebar';
import Topbar from './Topbar';
import PedagoFooter from './PedagoFooter';
import { fetchMyGamificationProfile } from '../../store/gamificationSlice';
import GamificationOnboardingModal from '../../features/gamification/GamificationOnboardingModal';
import GamificationCelebrationModal from '../../features/gamification/GamificationCelebrationModal';

export default function AppShell() {
  const dispatch = useDispatch();
  const { isAuthenticated, role } = useSelector((state) => state.auth);
  const { profileLoaded, profileLoading, profileError } = useSelector(
    (state) => state.gamification
  );

  useEffect(() => {
    if (
      isAuthenticated &&
      role === 'Student' &&
      !profileLoaded &&
      !profileLoading &&
      !profileError
    ) {
      dispatch(fetchMyGamificationProfile());
    }
  }, [dispatch, isAuthenticated, role, profileLoaded, profileLoading, profileError]);

  return (
    <div className="pedago-atmosphere flex min-h-screen">
      <Sidebar />
      <div className="flex min-w-0 flex-1 flex-col">
        <Topbar />
        <main className="mx-auto w-full max-w-7xl flex-1 p-4 sm:p-6 lg:p-8">
          <Outlet />
        </main>
        <PedagoFooter />
      </div>
      {role === 'Student' && (
        <>
          <GamificationOnboardingModal />
          <GamificationCelebrationModal />
        </>
      )}
    </div>
  );
}

import { LogOut, Menu } from 'lucide-react';
import { useDispatch, useSelector } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { logout } from '../../store/authSlice';
import { addToast, toggleSidebar } from '../../store/uiSlice';
import RoleBadge from '../common/RoleBadge';
import StudentGamificationHud from '../../features/gamification/StudentGamificationHud';

export default function Topbar() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const { user, role } = useSelector((state) => state.auth);

  const handleLogout = () => {
    dispatch(logout());
    dispatch(addToast({ type: 'info', message: 'Oturumunuz güvenle kapatıldı.' }));
    navigate('/login', { replace: true });
  };

  const fullName = user ? `${user.firstName} ${user.lastName}` : 'Kullanıcı';
  const initials = user
    ? `${user.firstName?.[0] || ''}${user.lastName?.[0] || ''}`.toUpperCase()
    : 'PA';

  return (
    <header className="sticky top-0 z-20 flex h-16 items-center justify-between border-b border-stone-200/75 bg-[#FDFCF9]/80 px-4 backdrop-blur-md sm:px-6">
      <div className="flex items-center gap-3">
        <button
          type="button"
          onClick={() => dispatch(toggleSidebar())}
          className="rounded-xl p-2 text-slate-600 hover:bg-stone-100 lg:hidden"
          aria-label="Menüyü aç"
        >
          <Menu className="h-5 w-5" />
        </button>
        <div className="hidden sm:block">
          <p className="text-[11px] font-semibold uppercase tracking-widest text-slate-400">
            PedagoAI
          </p>
          <p className="font-serif text-sm font-semibold text-slate-800">
            Öğretim Tasarımı ve Öğrenme Analitiği
          </p>
        </div>
      </div>

      <div className="flex items-center gap-2.5 sm:gap-3.5">
        <StudentGamificationHud />

        <div className="flex items-center gap-3">
          <div className="hidden text-right sm:block">
            <p className="text-sm font-semibold text-slate-900">{fullName}</p>
            <div className="mt-0.5 flex items-center justify-end gap-1.5">
              <RoleBadge role={role} />
            </div>
          </div>
          <div className="flex h-9 w-9 items-center justify-center rounded-full bg-indigo-100 text-xs font-bold text-indigo-700 ring-2 ring-white shadow-2xs">
            {initials}
          </div>
        </div>

        <button
          type="button"
          onClick={handleLogout}
          className="inline-flex items-center gap-1.5 rounded-xl border border-stone-200 bg-white/90 px-3 py-1.5 text-xs font-semibold text-slate-700 transition-colors hover:border-rose-200 hover:bg-rose-50 hover:text-rose-700"
        >
          <LogOut className="h-3.5 w-3.5" />
          <span className="hidden sm:inline">Çıkış Yap</span>
        </button>
      </div>
    </header>
  );
}

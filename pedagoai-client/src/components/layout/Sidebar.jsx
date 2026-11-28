import { NavLink } from 'react-router-dom';
import {
  BarChart3,
  BookOpen,
  ClipboardCheck,
  Compass,
  FileText,
  GraduationCap,
  LayoutDashboard,
  Puzzle,
  ShieldCheck,
  Sparkles,
  Users,
  X,
} from 'lucide-react';
import { useDispatch, useSelector } from 'react-redux';
import { closeSidebar } from '../../store/uiSlice';

const NAV_BY_ROLE = {
  Teacher: [
    { label: 'Öğretmen Paneli', to: '/teacher/dashboard', icon: LayoutDashboard },
    { label: 'Sınıflarım', to: '/teacher/classrooms', icon: Users },
    { label: 'Ders Planlayıcı', to: '/teacher/studio/lesson-plans', icon: BookOpen },
    { label: 'Öğretim Yöntemleri', to: '/teacher/studio/teaching-methods', icon: Compass },
    { label: 'Etkinlik Üretici', to: '/teacher/studio/activities', icon: Puzzle },
    { label: 'Öğrenme Materyalleri', to: '/teacher/studio/materials', icon: FileText },
    { label: 'Ölçme & Değerlendirme', to: '/teacher/assessments', icon: ClipboardCheck },
    { label: 'Öğrenme Analitiği', to: null, icon: BarChart3, badge: 'Yakında' },
  ],
  Student: [
    { label: 'Çalışma Alanım', to: '/student/workspace', icon: BookOpen },
    { label: 'Sınıflarım', to: '/student/classrooms', icon: Users },
    { label: 'Sokratik Asistan & Quiz', to: null, icon: Sparkles, badge: 'Yakında' },
    { label: 'Gelişim Takibim', to: null, icon: BarChart3, badge: 'Yakında' },
  ],
  Admin: [
    { label: 'Yönetici Paneli', to: '/admin/dashboard', icon: ShieldCheck },
    { label: 'Kullanıcı Yönetimi', to: null, icon: Users, badge: 'Yakında' },
    { label: 'AI Kullanım & Denetim', to: null, icon: BarChart3, badge: 'Yakında' },
  ],
};

export default function Sidebar() {
  const dispatch = useDispatch();
  const { role } = useSelector((state) => state.auth);
  const { sidebarOpen } = useSelector((state) => state.ui);
  const items = NAV_BY_ROLE[role] || [];

  return (
    <>
      {sidebarOpen && (
        <div
          className="fixed inset-0 z-30 bg-slate-900/40 backdrop-blur-xs lg:hidden"
          onClick={() => dispatch(closeSidebar())}
        />
      )}

      <aside
        className={`fixed inset-y-0 left-0 z-40 flex w-72 flex-col border-r border-slate-200 bg-white transition-transform duration-200 lg:static lg:translate-x-0 ${
          sidebarOpen ? 'translate-x-0' : '-translate-x-full'
        }`}
      >
        <div className="flex h-16 items-center justify-between border-b border-slate-200 px-6">
          <div className="flex items-center gap-2.5">
            <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-indigo-600 text-white shadow-sm">
              <GraduationCap className="h-5 w-5" />
            </div>
            <span className="text-lg font-bold tracking-tight text-slate-900">PedagoAI</span>
          </div>
          <button
            type="button"
            onClick={() => dispatch(closeSidebar())}
            className="rounded-lg p-1.5 text-slate-500 hover:bg-slate-100 lg:hidden"
            aria-label="Menüyü kapat"
          >
            <X className="h-5 w-5" />
          </button>
        </div>

        <nav className="flex-1 space-y-1.5 overflow-y-auto px-4 py-5">
          {items.map((item) => {
            const Icon = item.icon;
            if (!item.to) {
              return (
                <div
                  key={item.label}
                  className="flex cursor-not-allowed items-center justify-between rounded-xl px-3.5 py-2.5 text-sm font-medium text-slate-400"
                  title="Yakında kullanıma açılacak"
                >
                  <span className="flex items-center gap-3">
                    <Icon className="h-4 w-4" />
                    {item.label}
                  </span>
                  {item.badge && (
                    <span className="rounded-full bg-slate-100 px-2 py-0.5 text-[10px] font-semibold text-slate-500">
                      {item.badge}
                    </span>
                  )}
                </div>
              );
            }

            return (
              <NavLink
                key={item.to}
                to={item.to}
                onClick={() => dispatch(closeSidebar())}
                className={({ isActive }) =>
                  `flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-semibold transition-colors ${
                    isActive
                      ? 'bg-indigo-50 text-indigo-700'
                      : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                  }`
                }
              >
                <Icon className="h-4 w-4" />
                {item.label}
              </NavLink>
            );
          })}
        </nav>

        <div className="border-t border-slate-200 p-4">
          <div className="rounded-xl bg-slate-50 p-3.5 text-xs text-slate-600">
            <p className="font-semibold text-slate-800">KVKK & Öğretmen Kontrolü</p>
            <p className="mt-1 leading-relaxed">
              Tüm AI çıktıları öğretmen onayıyla yayınlanır; dış AI servislerine kişisel veri (PII)
              gönderilmez.
            </p>
          </div>
        </div>
      </aside>
    </>
  );
}

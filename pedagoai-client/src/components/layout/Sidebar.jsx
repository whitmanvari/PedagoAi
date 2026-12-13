import { NavLink } from 'react-router-dom';
import {
  BarChart3,
  BookOpen,
  ClipboardCheck,
  Compass,
  FileText,
  Gamepad2,
  GraduationCap,
  LayoutDashboard,
  Puzzle,
  ShieldCheck,
  Sparkles,
  Swords,
  Trophy,
  Users,
  X,
} from 'lucide-react';
import { useDispatch, useSelector } from 'react-redux';
import { closeSidebar } from '../../store/uiSlice';

const NAV_GROUPS_BY_ROLE = {
  Teacher: [
    {
      heading: 'Çalışma Alanı',
      items: [
        {
          label: 'Öğretmen Paneli',
          to: '/teacher/dashboard',
          icon: LayoutDashboard,
          iconTone: 'bg-indigo-100 text-indigo-700',
        },
        {
          label: 'Sınıflarım',
          to: '/teacher/classrooms',
          icon: Users,
          iconTone: 'bg-emerald-100 text-emerald-700',
        },
      ],
    },
    {
      heading: 'AI Teaching Studio',
      items: [
        {
          label: 'Ders Planlayıcı',
          to: '/teacher/studio/lesson-plans',
          icon: BookOpen,
          iconTone: 'bg-amber-100 text-amber-700',
        },
        {
          label: 'Öğretim Yöntemleri',
          to: '/teacher/studio/teaching-methods',
          icon: Compass,
          iconTone: 'bg-sky-100 text-sky-700',
        },
        {
          label: 'Etkinlik Üretici',
          to: '/teacher/studio/activities',
          icon: Puzzle,
          iconTone: 'bg-orange-100 text-orange-700',
        },
        {
          label: 'Öğrenme Materyalleri',
          to: '/teacher/studio/materials',
          icon: FileText,
          iconTone: 'bg-rose-100 text-rose-700',
        },
      ],
    },
    {
      heading: 'Ölçme & Analitik',
      items: [
        {
          label: 'Ölçme & Değerlendirme',
          to: '/teacher/assessments',
          icon: ClipboardCheck,
          iconTone: 'bg-violet-100 text-violet-700',
        },
        {
          label: 'Öğrenme Analitiği',
          to: '/teacher/analytics',
          icon: BarChart3,
          iconTone: 'bg-teal-100 text-teal-700',
        },
      ],
    },
  ],
  Student: [
    {
      heading: 'Öğrenme Alanım',
      items: [
        {
          label: 'Çalışma Alanım',
          to: '/student/workspace',
          icon: BookOpen,
          iconTone: 'bg-emerald-100 text-emerald-700',
        },
        {
          label: 'Sınıflarım',
          to: '/student/classrooms',
          icon: Users,
          iconTone: 'bg-sky-100 text-sky-700',
        },
        {
          label: 'Sokratik Asistan',
          to: '/student/socratic',
          icon: Sparkles,
          iconTone: 'bg-violet-100 text-violet-700',
        },
        {
          label: 'Gelişim Takibim',
          to: '/student/progress',
          icon: BarChart3,
          iconTone: 'bg-amber-100 text-amber-700',
        },
        {
          label: 'Yolculuk & Başarılar',
          to: '/student/journey',
          icon: Trophy,
          iconTone: 'bg-indigo-100 text-indigo-700',
          showQuestBadge: true,
        },
        {
          label: 'Oyun Alanı',
          to: '/student/game',
          icon: Gamepad2,
          iconTone: 'bg-rose-100 text-rose-700',
        },
        {
          label: 'Bilgi Düellosu',
          to: '/student/duels',
          icon: Swords,
          iconTone: 'bg-orange-100 text-orange-700',
        },
      ],
    },
  ],
  Admin: [
    {
      heading: 'Yönetim & Denetim',
      items: [
        {
          label: 'Yönetici Paneli',
          to: '/admin/dashboard',
          icon: ShieldCheck,
          iconTone: 'bg-amber-100 text-amber-800',
        },
        {
          label: 'Kullanıcı Yönetimi',
          to: '/admin/users',
          icon: Users,
          iconTone: 'bg-indigo-100 text-indigo-700',
        },
        {
          label: 'AI Kullanım & Denetim',
          to: '/admin/ai-usage',
          icon: BarChart3,
          iconTone: 'bg-emerald-100 text-emerald-700',
        },
      ],
    },
  ],
};

export default function Sidebar() {
  const dispatch = useDispatch();
  const { role } = useSelector((state) => state.auth);
  const { sidebarOpen } = useSelector((state) => state.ui);
  const gamificationProfile = useSelector((state) => state.gamification.profile);
  const claimableQuestCount =
    role === 'Student' && gamificationProfile?.activeQuests
      ? gamificationProfile.activeQuests.filter((q) => q.isCompleted && !q.isClaimed).length
      : 0;
  const groups = NAV_GROUPS_BY_ROLE[role] || [];

  return (
    <>
      {sidebarOpen && (
        <div
          className="fixed inset-0 z-30 bg-slate-900/35 backdrop-blur-xs lg:hidden"
          onClick={() => dispatch(closeSidebar())}
        />
      )}

      <aside
        className={`fixed inset-y-0 left-0 z-40 flex w-72 flex-col border-r border-stone-200/80 bg-[#FDFCF9]/95 backdrop-blur-md transition-transform duration-200 lg:static lg:translate-x-0 ${
          sidebarOpen ? 'translate-x-0' : '-translate-x-full'
        }`}
      >
        <div className="flex h-16 items-center justify-between border-b border-stone-200/75 px-5">
          <div className="flex items-center gap-2.5">
            <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-slate-900 text-amber-200 shadow-xs">
              <GraduationCap className="h-5 w-5" />
            </div>
            <div>
              <span className="font-serif text-lg font-semibold tracking-tight text-slate-900">
                PedagoAI
              </span>
              <p className="text-[10px] font-medium uppercase tracking-widest text-slate-400">
                Çalışma Alanı
              </p>
            </div>
          </div>
          <button
            type="button"
            onClick={() => dispatch(closeSidebar())}
            className="rounded-lg p-1.5 text-slate-500 hover:bg-stone-100 lg:hidden"
            aria-label="Menüyü kapat"
          >
            <X className="h-5 w-5" />
          </button>
        </div>

        <nav className="flex-1 space-y-5 overflow-y-auto px-3.5 py-5">
          {groups.map((group) => (
            <div key={group.heading} className="space-y-1">
              <p className="px-2.5 pb-1 text-[11px] font-semibold uppercase tracking-wider text-slate-400">
                {group.heading}
              </p>
              {group.items.map((item) => {
                const Icon = item.icon;
                return (
                  <NavLink
                    key={item.to}
                    to={item.to}
                    onClick={() => dispatch(closeSidebar())}
                    className={({ isActive }) =>
                      `group flex items-center gap-3 rounded-xl px-2.5 py-2 text-sm font-medium transition-all duration-150 ${
                        isActive
                          ? 'bg-stone-200/70 font-semibold text-slate-900 shadow-2xs'
                          : 'text-slate-600 hover:bg-stone-100/90 hover:text-slate-900'
                      }`
                    }
                  >
                    <span
                      className={`flex h-7 w-7 shrink-0 items-center justify-center rounded-lg transition-transform duration-150 group-hover:scale-105 ${item.iconTone}`}
                    >
                      <Icon className="h-3.5 w-3.5" />
                    </span>
                    <span className="flex-1 truncate">{item.label}</span>
                    {item.showQuestBadge && claimableQuestCount > 0 && (
                      <span className="rounded-full bg-emerald-600 px-1.5 py-0.5 text-[10px] font-bold text-white">
                        {claimableQuestCount}
                      </span>
                    )}
                  </NavLink>
                );
              })}
            </div>
          ))}
        </nav>

        <div className="border-t border-stone-200/75 p-4">
          <div className="rounded-2xl border border-stone-200/80 bg-[#FAF8F4] p-3.5 text-xs text-slate-600">
            <p className="font-semibold text-slate-800">KVKK &amp; Öğretmen Kontrolü</p>
            <p className="mt-1 leading-relaxed text-slate-500">
              Tüm AI çıktıları öğretmen onayıyla yayınlanır; dış AI servislerine kişisel veri (PII)
              gönderilmez.
            </p>
          </div>
        </div>
      </aside>
    </>
  );
}

import { NavLink } from 'react-router-dom';
import { BookOpen, Compass, FileText, Puzzle } from 'lucide-react';

const STUDIO_TABS = [
  { label: 'Ders Planlayıcı', to: '/teacher/studio/lesson-plans', icon: BookOpen },
  { label: 'Öğretim Yöntemleri', to: '/teacher/studio/teaching-methods', icon: Compass },
  { label: 'Etkinlik Üretici', to: '/teacher/studio/activities', icon: Puzzle },
  { label: 'Öğrenme Materyalleri', to: '/teacher/studio/materials', icon: FileText },
];

export default function StudioNavigationTabs() {
  return (
    <div className="flex flex-wrap gap-2 border-b border-slate-200 pb-3">
      {STUDIO_TABS.map((tab) => {
        const Icon = tab.icon;
        return (
          <NavLink
            key={tab.to}
            to={tab.to}
            className={({ isActive }) =>
              `inline-flex items-center gap-2 rounded-xl px-4 py-2 text-sm font-semibold transition-colors ${
                isActive
                  ? 'bg-indigo-600 text-white shadow-sm'
                  : 'bg-white text-slate-600 ring-1 ring-inset ring-slate-200 hover:bg-slate-50 hover:text-slate-900'
              }`
            }
          >
            <Icon className="h-4 w-4" />
            {tab.label}
          </NavLink>
        );
      })}
    </div>
  );
}

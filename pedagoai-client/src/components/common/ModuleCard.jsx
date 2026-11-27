import { Link } from 'react-router-dom';
import { ArrowRight } from 'lucide-react';

export default function ModuleCard({
  icon: Icon,
  title,
  badge = 'Yakında',
  description,
  to = null,
  actionLabel = 'Modüle Git',
}) {
  const isActive = Boolean(to);

  const content = (
    <div
      className={`flex h-full flex-col justify-between rounded-2xl border bg-white p-6 shadow-sm transition-all ${
        isActive
          ? 'border-indigo-200 hover:-translate-y-0.5 hover:border-indigo-300 hover:shadow-md'
          : 'border-slate-200 hover:shadow-md'
      }`}
    >
      <div>
        <div className="mb-4 flex items-center justify-between">
          <div
            className={`flex h-11 w-11 items-center justify-center rounded-xl ${
              isActive ? 'bg-indigo-600 text-white' : 'bg-indigo-50 text-indigo-600'
            }`}
          >
            {Icon && <Icon className="h-5 w-5" />}
          </div>
          {badge && (
            <span
              className={`rounded-full px-2.5 py-1 text-xs font-semibold ${
                isActive ? 'bg-emerald-50 text-emerald-700' : 'bg-slate-100 text-slate-600'
              }`}
            >
              {badge}
            </span>
          )}
        </div>
        <h3 className="text-base font-semibold text-slate-900">{title}</h3>
        <p className="mt-1.5 text-sm leading-relaxed text-slate-600">{description}</p>
      </div>

      {isActive && (
        <div className="mt-5 inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600">
          {actionLabel}
          <ArrowRight className="h-4 w-4" />
        </div>
      )}
    </div>
  );

  if (isActive) {
    return (
      <Link to={to} className="block h-full">
        {content}
      </Link>
    );
  }

  return content;
}

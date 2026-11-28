import { Link } from 'react-router-dom';
import { ArrowUpRight } from 'lucide-react';

const TONE_STYLES = {
  lavender: {
    card: 'bg-[#EDE9FE]/90 border-violet-200/80 hover:border-violet-300',
    preview: 'from-violet-200/70 via-indigo-100/70 to-white/70',
    icon: 'bg-indigo-600 text-white',
    badge: 'bg-white/90 text-indigo-800',
    arrow: 'bg-indigo-900/10 text-indigo-900 group-hover:bg-indigo-700 group-hover:text-white',
    dot: 'rgba(99, 102, 241, 0.22)',
  },
  mint: {
    card: 'bg-[#DEF7EC]/90 border-emerald-200/80 hover:border-emerald-300',
    preview: 'from-emerald-200/70 via-teal-100/70 to-white/70',
    icon: 'bg-emerald-600 text-white',
    badge: 'bg-white/90 text-emerald-800',
    arrow: 'bg-emerald-900/10 text-emerald-900 group-hover:bg-emerald-700 group-hover:text-white',
    dot: 'rgba(5, 150, 105, 0.22)',
  },
  butter: {
    card: 'bg-[#FEF7D6]/95 border-amber-200/80 hover:border-amber-300',
    preview: 'from-amber-200/70 via-yellow-100/70 to-white/70',
    icon: 'bg-amber-500 text-white',
    badge: 'bg-white/90 text-amber-900',
    arrow: 'bg-amber-900/10 text-amber-950 group-hover:bg-amber-700 group-hover:text-white',
    dot: 'rgba(217, 119, 6, 0.22)',
  },
  peach: {
    card: 'bg-[#FFE8DC]/90 border-orange-200/80 hover:border-orange-300',
    preview: 'from-orange-200/70 via-rose-100/70 to-white/70',
    icon: 'bg-orange-500 text-white',
    badge: 'bg-white/90 text-orange-900',
    arrow: 'bg-orange-900/10 text-orange-950 group-hover:bg-orange-600 group-hover:text-white',
    dot: 'rgba(234, 88, 12, 0.22)',
  },
  sky: {
    card: 'bg-[#E0F2FE]/90 border-sky-200/80 hover:border-sky-300',
    preview: 'from-sky-200/70 via-cyan-100/70 to-white/70',
    icon: 'bg-sky-600 text-white',
    badge: 'bg-white/90 text-sky-900',
    arrow: 'bg-sky-900/10 text-sky-950 group-hover:bg-sky-700 group-hover:text-white',
    dot: 'rgba(2, 132, 199, 0.22)',
  },
};

export default function ModuleCard({
  icon: Icon,
  title,
  badge = 'Aktif',
  description,
  to = null,
  actionLabel = 'Modüle Git',
  tone = 'lavender',
  previewTags = [],
}) {
  const isActive = Boolean(to);
  const style = TONE_STYLES[tone] || TONE_STYLES.lavender;

  const content = (
    <div
      className={`group flex h-full flex-col justify-between overflow-hidden rounded-3xl border p-5 shadow-xs transition-all duration-200 ${style.card} ${
        isActive ? 'hover:-translate-y-1 hover:shadow-md' : 'opacity-90'
      }`}
    >
      <div>
        <div
          className={`relative mb-4 flex h-24 items-center justify-between overflow-hidden rounded-2xl bg-gradient-to-br p-4 ${style.preview}`}
          style={{
            backgroundImage: `radial-gradient(${style.dot} 1.2px, transparent 1.2px)`,
            backgroundSize: '14px 14px',
          }}
        >
          <div className={`flex h-12 w-12 items-center justify-center rounded-2xl shadow-sm ${style.icon}`}>
            {Icon && <Icon className="h-6 w-6" />}
          </div>

          <div className="flex flex-col items-end gap-1.5">
            {badge && (
              <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold shadow-2xs ${style.badge}`}>
                {badge}
              </span>
            )}
            {previewTags.length > 0 && (
              <div className="flex flex-wrap justify-end gap-1">
                {previewTags.slice(0, 2).map((tag) => (
                  <span
                    key={tag}
                    className="rounded-md bg-white/75 px-2 py-0.5 text-[10px] font-medium text-slate-700"
                  >
                    {tag}
                  </span>
                ))}
              </div>
            )}
          </div>
        </div>

        <h3 className="font-serif text-lg font-semibold text-slate-900">{title}</h3>
        <p className="mt-1.5 text-sm leading-relaxed text-slate-700">{description}</p>
      </div>

      <div className="mt-5 flex items-center justify-between pt-2">
        <span className="text-xs font-semibold text-slate-700">{actionLabel}</span>
        <span
          className={`flex h-9 w-9 items-center justify-center rounded-full transition-all duration-200 ${style.arrow}`}
        >
          <ArrowUpRight className="h-4 w-4 transition-transform duration-200 group-hover:translate-x-0.5 group-hover:-translate-y-0.5" />
        </span>
      </div>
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

const STATUS_CONFIG = {
  Draft: {
    label: 'Taslak',
    classes: 'bg-amber-50 text-amber-800 ring-1 ring-inset ring-amber-600/20',
  },
  Approved: {
    label: 'Onaylı',
    classes: 'bg-indigo-50 text-indigo-700 ring-1 ring-inset ring-indigo-600/20',
  },
  Published: {
    label: 'Yayında',
    classes: 'bg-emerald-50 text-emerald-700 ring-1 ring-inset ring-emerald-600/20',
  },
};

export default function ContentStatusBadge({ status }) {
  const cfg = STATUS_CONFIG[status] || STATUS_CONFIG.Draft;
  return (
    <span className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${cfg.classes}`}>
      {cfg.label}
    </span>
  );
}

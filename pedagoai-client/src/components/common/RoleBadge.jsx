const ROLE_STYLES = {
  Teacher: {
    label: 'Öğretmen',
    classes: 'bg-indigo-50 text-indigo-700 ring-1 ring-inset ring-indigo-600/20',
  },
  Student: {
    label: 'Öğrenci',
    classes: 'bg-emerald-50 text-emerald-700 ring-1 ring-inset ring-emerald-600/20',
  },
  Admin: {
    label: 'Yönetici',
    classes: 'bg-amber-50 text-amber-800 ring-1 ring-inset ring-amber-600/20',
  },
};

export default function RoleBadge({ role }) {
  const style = ROLE_STYLES[role] || {
    label: role || 'Kullanıcı',
    classes: 'bg-slate-100 text-slate-700 ring-1 ring-inset ring-slate-300',
  };

  return (
    <span
      className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-semibold ${style.classes}`}
    >
      {style.label}
    </span>
  );
}

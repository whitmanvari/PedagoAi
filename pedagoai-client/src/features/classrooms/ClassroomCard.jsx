import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Archive, ArrowUpRight, Check, Copy, Sparkles, Users } from 'lucide-react';
import { useDispatch } from 'react-redux';
import { addToast } from '../../store/uiSlice';
import { resolveSubjectVisual } from './classroomTheme';

export default function ClassroomCard({ classroom, role }) {
  const dispatch = useDispatch();
  const [copied, setCopied] = useState(false);

  const isTeacher = role === 'Teacher';
  const detailPath = isTeacher
    ? `/teacher/classrooms/${classroom.id}`
    : `/student/classrooms/${classroom.id}`;

  const { Icon: SubjectIcon, theme } = resolveSubjectVisual(classroom.subject, classroom.id);

  const handleCopyCode = async (event) => {
    event.preventDefault();
    event.stopPropagation();
    if (!classroom.joinCode) return;

    try {
      await navigator.clipboard.writeText(classroom.joinCode);
      setCopied(true);
      dispatch(addToast({ type: 'success', message: `Katılım kodu kopyalandı: ${classroom.joinCode}` }));
      setTimeout(() => setCopied(false), 2000);
    } catch {
      dispatch(addToast({ type: 'error', message: 'Katılım kodu kopyalanamadı.' }));
    }
  };

  return (
    <div
      className={`group flex flex-col justify-between overflow-hidden rounded-3xl border p-5 shadow-xs transition-all duration-200 hover:-translate-y-1 hover:shadow-md ${
        classroom.isArchived
          ? 'border-stone-200 bg-stone-100/80 opacity-85'
          : theme.card
      }`}
    >
      <div>
        <div
          className={`relative mb-4 flex h-24 items-center justify-between overflow-hidden rounded-2xl bg-gradient-to-br p-4 ${
            classroom.isArchived ? 'from-stone-200/70 to-white/60' : theme.preview
          }`}
          style={{
            backgroundImage: classroom.isArchived
              ? undefined
              : `radial-gradient(${theme.patternDot} 1.25px, transparent 1.25px)`,
            backgroundSize: '14px 14px',
          }}
        >
          <div
            className={`flex h-12 w-12 items-center justify-center rounded-2xl shadow-sm ${
              classroom.isArchived ? 'bg-slate-500 text-white' : theme.iconBg
            }`}
          >
            <SubjectIcon className="h-6 w-6" />
          </div>

          <div className="flex flex-col items-end gap-1.5">
            <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold shadow-2xs ${theme.pill}`}>
              {classroom.subject}
            </span>
            <div className="flex items-center gap-1.5">
              <span className="rounded-full bg-white/80 px-2 py-0.5 text-[11px] font-medium text-slate-700">
                {classroom.gradeLevel}
              </span>
              {classroom.isArchived && (
                <span className="inline-flex items-center gap-1 rounded-full bg-amber-100 px-2 py-0.5 text-[11px] font-semibold text-amber-800">
                  <Archive className="h-3 w-3" />
                  Arşivli
                </span>
              )}
            </div>
          </div>
        </div>

        <Link to={detailPath} className="block">
          <h3 className="font-serif text-lg font-semibold leading-snug text-slate-900 transition-colors group-hover:text-indigo-800">
            {classroom.name}
          </h3>
        </Link>

        {classroom.description ? (
          <p className="mt-1.5 line-clamp-2 text-sm text-slate-700/90">{classroom.description}</p>
        ) : (
          <p className="mt-1.5 text-sm italic text-slate-500">Açıklama eklenmemiş.</p>
        )}

        {!isTeacher && classroom.teacherName && (
          <p className="mt-3 text-xs font-medium text-slate-600">
            Öğretmen: <span className="font-semibold text-slate-800">{classroom.teacherName}</span>
          </p>
        )}
      </div>

      <div className="mt-5 space-y-3 border-t border-black/5 pt-4">
        {isTeacher && classroom.joinCode && (
          <div className="flex items-center justify-between rounded-2xl bg-white/80 px-3.5 py-2 backdrop-blur-xs">
            <div>
              <p className="text-[10px] font-semibold uppercase tracking-wider text-slate-500">
                Katılım Kodu
              </p>
              <p className="font-mono text-sm font-bold tracking-wider text-slate-900">
                {classroom.joinCode}
              </p>
            </div>
            <button
              type="button"
              onClick={handleCopyCode}
              className="inline-flex items-center gap-1 rounded-xl border border-stone-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 transition-colors hover:bg-indigo-50 hover:text-indigo-700"
            >
              {copied ? <Check className="h-3.5 w-3.5 text-emerald-600" /> : <Copy className="h-3.5 w-3.5" />}
              {copied ? 'Kopyalandı' : 'Kopyala'}
            </button>
          </div>
        )}

        <div className="flex items-center justify-between text-xs text-slate-600">
          <div className="flex flex-wrap items-center gap-2.5">
            <span className="inline-flex items-center gap-1 rounded-full bg-white/75 px-2.5 py-1 font-semibold text-slate-700">
              <Users className="h-3.5 w-3.5 text-slate-500" />
              {classroom.studentCount} öğrenci
            </span>
            {classroom.isSocraticAssistantEnabled && (
              <span className="inline-flex items-center gap-1 rounded-full bg-white/80 px-2.5 py-1 font-semibold text-emerald-800">
                <Sparkles className="h-3.5 w-3.5 text-emerald-600" />
                Sokratik Açık
              </span>
            )}
          </div>

          <Link
            to={detailPath}
            aria-label={`${classroom.name} sınıfına git`}
            className={`flex h-9 w-9 shrink-0 items-center justify-center rounded-full transition-all duration-200 ${theme.arrow}`}
          >
            <ArrowUpRight className="h-4 w-4 transition-transform duration-200 group-hover:translate-x-0.5 group-hover:-translate-y-0.5" />
          </Link>
        </div>
      </div>
    </div>
  );
}

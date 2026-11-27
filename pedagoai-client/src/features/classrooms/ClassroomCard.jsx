import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Archive, ArrowRight, BookOpen, Check, Copy, Sparkles, Users } from 'lucide-react';
import { useDispatch } from 'react-redux';
import { addToast } from '../../store/uiSlice';

export default function ClassroomCard({ classroom, role }) {
  const dispatch = useDispatch();
  const [copied, setCopied] = useState(false);

  const isTeacher = role === 'Teacher';
  const detailPath = isTeacher
    ? `/teacher/classrooms/${classroom.id}`
    : `/student/classrooms/${classroom.id}`;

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
      className={`flex flex-col justify-between rounded-2xl border bg-white p-5 shadow-sm transition-all hover:shadow-md ${
        classroom.isArchived ? 'border-slate-200 bg-slate-50/70 opacity-85' : 'border-slate-200 hover:border-indigo-200'
      }`}
    >
      <div>
        <div className="flex items-start justify-between gap-3">
          <div className="flex flex-wrap items-center gap-2">
            <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
              <BookOpen className="h-3 w-3" />
              {classroom.subject}
            </span>
            <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
              {classroom.gradeLevel}
            </span>
          </div>
          {classroom.isArchived && (
            <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-700">
              <Archive className="h-3 w-3" />
              Arşivli
            </span>
          )}
        </div>

        <Link to={detailPath} className="mt-3 block group">
          <h3 className="text-lg font-bold text-slate-900 transition-colors group-hover:text-indigo-600">
            {classroom.name}
          </h3>
        </Link>

        {classroom.description ? (
          <p className="mt-1.5 line-clamp-2 text-sm text-slate-600">{classroom.description}</p>
        ) : (
          <p className="mt-1.5 text-sm italic text-slate-400">Açıklama eklenmemiş.</p>
        )}

        {!isTeacher && classroom.teacherName && (
          <p className="mt-3 text-xs font-medium text-slate-500">
            Öğretmen: <span className="text-slate-700">{classroom.teacherName}</span>
          </p>
        )}
      </div>

      <div className="mt-5 space-y-3 border-t border-slate-100 pt-4">
        {isTeacher && classroom.joinCode && (
          <div className="flex items-center justify-between rounded-xl bg-slate-50 px-3 py-2">
            <div>
              <p className="text-[11px] font-medium uppercase tracking-wide text-slate-400">
                Katılım Kodu
              </p>
              <p className="font-mono text-sm font-bold tracking-wider text-slate-900">
                {classroom.joinCode}
              </p>
            </div>
            <button
              type="button"
              onClick={handleCopyCode}
              className="inline-flex items-center gap-1 rounded-lg border border-slate-200 bg-white px-2.5 py-1.5 text-xs font-semibold text-slate-700 transition-colors hover:bg-indigo-50 hover:text-indigo-700"
            >
              {copied ? <Check className="h-3.5 w-3.5 text-emerald-600" /> : <Copy className="h-3.5 w-3.5" />}
              {copied ? 'Kopyalandı' : 'Kopyala'}
            </button>
          </div>
        )}

        <div className="flex items-center justify-between text-xs text-slate-500">
          <div className="flex items-center gap-3">
            <span className="inline-flex items-center gap-1 font-medium text-slate-600">
              <Users className="h-3.5 w-3.5 text-slate-400" />
              {classroom.studentCount} öğrenci
            </span>
            {classroom.isSocraticAssistantEnabled && (
              <span className="inline-flex items-center gap-1 font-medium text-emerald-700">
                <Sparkles className="h-3.5 w-3.5" />
                Sokratik Açık
              </span>
            )}
          </div>

          <Link
            to={detailPath}
            className="inline-flex items-center gap-1 font-semibold text-indigo-600 hover:text-indigo-700"
          >
            Detay
            <ArrowRight className="h-3.5 w-3.5" />
          </Link>
        </div>
      </div>
    </div>
  );
}

import { useEffect } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  BookOpen,
  ClipboardCheck,
  GraduationCap,
  RefreshCw,
  Sparkles,
  Users,
} from 'lucide-react';
import { clearSelectedClassroom, fetchClassroomDetail } from '../../store/classroomSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';

export default function StudentClassroomDetailPage() {
  const { classroomId } = useParams();
  const dispatch = useDispatch();
  const {
    selectedClassroom: classroom,
    detailLoading,
    detailError,
  } = useSelector((state) => state.classrooms);

  useEffect(() => {
    if (classroomId) {
      dispatch(fetchClassroomDetail(classroomId));
    }
    return () => {
      dispatch(clearSelectedClassroom());
    };
  }, [dispatch, classroomId]);

  if (detailLoading) {
    return <LoadingSpinner message="Sınıf bilgileri yükleniyor..." />;
  }

  if (detailError || !classroom) {
    return (
      <div className="space-y-4">
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
        <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-6 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h2 className="text-base font-semibold text-rose-900">Sınıf görüntülenemedi</h2>
              <p className="mt-1 text-sm text-rose-700">
                {detailError || 'Bu sınıfa erişim yetkin bulunmuyor.'}
              </p>
            </div>
          </div>
          <Button variant="secondary" onClick={() => dispatch(fetchClassroomDetail(classroomId))}>
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      <div>
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center gap-2">
          <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
            <BookOpen className="h-3 w-3" />
            {classroom.subject}
          </span>
          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
            {classroom.gradeLevel}
          </span>
          {classroom.isSocraticAssistantEnabled && (
            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
              <Sparkles className="h-3 w-3" />
              Sokratik Asistan Destekli
            </span>
          )}
        </div>

        <h1 className="mt-3 text-2xl font-bold tracking-tight text-slate-900">{classroom.name}</h1>

        {classroom.description && (
          <p className="mt-2 max-w-3xl text-sm leading-relaxed text-slate-600">
            {classroom.description}
          </p>
        )}

        <div className="mt-4 flex flex-wrap items-center gap-5 text-xs font-medium text-slate-500">
          {classroom.teacherName && (
            <span className="inline-flex items-center gap-1.5">
              <GraduationCap className="h-4 w-4 text-slate-400" />
              Öğretmen: {classroom.teacherName}
            </span>
          )}
          <span className="inline-flex items-center gap-1.5">
            <Users className="h-4 w-4 text-slate-400" />
            {classroom.studentCount} öğrenci
          </span>
        </div>
      </div>

      <EmptyState
        icon={ClipboardCheck}
        title="Henüz yayınlanmış bir içerik yok"
        description="Öğretmenin ders materyali, etkinlik veya quiz yayınladığında bu sınıfta görünecektir."
      />
    </div>
  );
}

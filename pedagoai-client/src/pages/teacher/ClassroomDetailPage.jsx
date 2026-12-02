import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  Archive,
  ArrowLeft,
  BarChart3,
  BookOpen,
  Calendar,
  Pencil,
  RefreshCw,
  Sparkles,
  TrendingUp,
  UserMinus,
  Users,
} from 'lucide-react';
import {
  archiveClassroom,
  clearSelectedClassroom,
  fetchClassroomDetail,
  fetchClassroomStudents,
  regenerateJoinCode,
  removeClassroomStudent,
  updateClassroom,
} from '../../store/classroomSlice';
import { addToast } from '../../store/uiSlice';
import { fetchClassroomLeaderboard } from '../../store/gamificationSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ConfirmDialog from '../../components/common/ConfirmDialog';
import ClassroomFormModal from '../../features/classrooms/ClassroomFormModal';
import JoinCodeBanner from '../../features/classrooms/JoinCodeBanner';
import ClassroomLeaderboardPanel from '../../features/gamification/ClassroomLeaderboardPanel';

const formatDate = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
};

export default function ClassroomDetailPage() {
  const { classroomId } = useParams();
  const dispatch = useDispatch();
  const {
    selectedClassroom: classroom,
    students,
    detailLoading,
    studentsLoading,
    submitting,
    detailError,
    studentsError,
  } = useSelector((state) => state.classrooms);

  const [editModalOpen, setEditModalOpen] = useState(false);
  const [archiveConfirmOpen, setArchiveConfirmOpen] = useState(false);
  const [studentToRemove, setStudentToRemove] = useState(null);

  useEffect(() => {
    if (classroomId) {
      dispatch(fetchClassroomDetail(classroomId));
      dispatch(fetchClassroomStudents(classroomId));
    }
    return () => {
      dispatch(clearSelectedClassroom());
    };
  }, [dispatch, classroomId]);

  const handleUpdate = async (payload) => {
    const result = await dispatch(updateClassroom({ classroomId, payload }));
    if (updateClassroom.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Sınıf bilgileri güncellendi.' }));
      setEditModalOpen(false);
      return null;
    }
    return result.payload?.message || 'Sınıf güncellenemedi.';
  };

  const handleArchive = async () => {
    const result = await dispatch(archiveClassroom(classroomId));
    if (archiveClassroom.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Sınıf arşivlendi.' }));
      setArchiveConfirmOpen(false);
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Sınıf arşivlenemedi.' }));
    }
  };

  const handleRegenerateCode = async () => {
    const result = await dispatch(regenerateJoinCode(classroomId));
    if (regenerateJoinCode.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Yeni katılım kodu oluşturuldu.' }));
    } else {
      dispatch(
        addToast({ type: 'error', message: result.payload?.message || 'Katılım kodu yenilenemedi.' })
      );
    }
  };

  const handleRemoveStudent = async () => {
    if (!studentToRemove) return;
    const result = await dispatch(
      removeClassroomStudent({ classroomId, studentId: studentToRemove.studentId })
    );
    if (removeClassroomStudent.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: `${studentToRemove.firstName} ${studentToRemove.lastName} sınıftan çıkarıldı.`,
        })
      );
      dispatch(fetchClassroomLeaderboard(classroomId));
      setStudentToRemove(null);
    } else {
      dispatch(
        addToast({
          type: 'error',
          message: result.payload?.message || 'Öğrenci sınıftan çıkarılamadı.',
        })
      );
    }
  };

  if (detailLoading) {
    return <LoadingSpinner message="Sınıf detayları yükleniyor..." />;
  }

  if (detailError || !classroom) {
    return (
      <div className="space-y-4">
        <Link
          to="/teacher/classrooms"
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
                {detailError || 'Sınıf bulunamadı veya bu sınıfa erişim yetkiniz yok.'}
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
          to="/teacher/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:justify-between">
          <div>
            <div className="flex flex-wrap items-center gap-2">
              <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
                <BookOpen className="h-3 w-3" />
                {classroom.subject}
              </span>
              <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
                {classroom.gradeLevel}
              </span>
              {classroom.isSocraticAssistantEnabled ? (
                <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                  <Sparkles className="h-3 w-3" />
                  Sokratik Asistan Açık
                </span>
              ) : (
                <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-500">
                  Sokratik Asistan Kapalı
                </span>
              )}
              {classroom.isArchived && (
                <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-700">
                  <Archive className="h-3 w-3" />
                  Arşivlenmiş Sınıf
                </span>
              )}
            </div>

            <h1 className="mt-3 text-2xl font-bold tracking-tight text-slate-900">
              {classroom.name}
            </h1>
            {classroom.description && (
              <p className="mt-2 max-w-3xl text-sm leading-relaxed text-slate-600">
                {classroom.description}
              </p>
            )}

            <div className="mt-4 flex flex-wrap items-center gap-4 text-xs text-slate-500">
              <span className="inline-flex items-center gap-1.5">
                <Users className="h-4 w-4 text-slate-400" />
                {classroom.studentCount} kayıtlı öğrenci
              </span>
              <span className="inline-flex items-center gap-1.5">
                <Calendar className="h-4 w-4 text-slate-400" />
                Oluşturulma: {formatDate(classroom.createdAt)}
              </span>
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <Link to={`/teacher/analytics/${classroomId}`}>
              <Button variant="primary">
                <BarChart3 className="h-4 w-4" />
                Sınıf Analitiği
              </Button>
            </Link>
            {!classroom.isArchived && (
              <>
                <Button variant="secondary" onClick={() => setEditModalOpen(true)}>
                  <Pencil className="h-4 w-4" />
                  Düzenle
                </Button>
                <Button variant="danger" onClick={() => setArchiveConfirmOpen(true)}>
                  <Archive className="h-4 w-4" />
                  Arşivle
                </Button>
              </>
            )}
          </div>
        </div>
      </div>

      {classroom.joinCode && (
        <JoinCodeBanner
          joinCode={classroom.joinCode}
          isArchived={classroom.isArchived}
          onRegenerate={handleRegenerateCode}
          loading={submitting}
        />
      )}

      <ClassroomLeaderboardPanel
        classroomId={classroomId}
        variant="teacher"
        isArchived={classroom.isArchived}
      />

      <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
          <div>
            <h2 className="text-base font-bold text-slate-900">Kayıtlı Öğrenciler</h2>
            <p className="text-xs text-slate-500">
              Katılım koduyla sınıfa kaydolan aktif öğrenciler burada listelenir.
            </p>
          </div>
          <span className="rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
            {students.length} öğrenci
          </span>
        </div>

        <div className="p-6">
          {studentsLoading && <LoadingSpinner message="Öğrenci listesi yükleniyor..." />}

          {!studentsLoading && studentsError && (
            <div className="flex items-center justify-between rounded-xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm text-rose-800">
              <span>{studentsError}</span>
              <Button
                variant="secondary"
                onClick={() => dispatch(fetchClassroomStudents(classroomId))}
              >
                Tekrar Dene
              </Button>
            </div>
          )}

          {!studentsLoading && !studentsError && students.length === 0 && (
            <EmptyState
              icon={Users}
              title="Henüz kayıtlı öğrenci yok"
              description="Yukarıdaki katılım kodunu öğrencilerinizle paylaştığınızda sınıfa katılanlar burada görünecektir."
            />
          )}

          {!studentsLoading && !studentsError && students.length > 0 && (
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-slate-200 text-left text-sm">
                <thead>
                  <tr className="text-xs font-semibold uppercase tracking-wider text-slate-500">
                    <th className="pb-3 pr-4">Öğrenci</th>
                    <th className="pb-3 pr-4">E-posta</th>
                    <th className="pb-3 pr-4">Katılım Tarihi</th>
                    <th className="pb-3 text-right">İşlem</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {students.map((student) => (
                    <tr key={student.studentId} className="hover:bg-slate-50/80">
                      <td className="py-3.5 pr-4 font-semibold text-slate-900">
                        <div className="flex items-center gap-3">
                          <div className="flex h-8 w-8 items-center justify-center rounded-full bg-emerald-100 text-xs font-bold text-emerald-700">
                            {`${student.firstName?.[0] || ''}${student.lastName?.[0] || ''}`.toUpperCase()}
                          </div>
                          <span>
                            {student.firstName} {student.lastName}
                          </span>
                        </div>
                      </td>
                      <td className="py-3.5 pr-4 text-slate-600">{student.email}</td>
                      <td className="py-3.5 pr-4 text-slate-500">
                        {formatDate(student.enrolledAt)}
                      </td>
                      <td className="py-3.5 text-right">
                        <div className="inline-flex items-center gap-2">
                          <Link
                            to={`/teacher/analytics/${classroomId}/students/${student.studentId}`}
                            className="inline-flex items-center gap-1.5 rounded-lg border border-indigo-200 bg-indigo-50 px-2.5 py-1.5 text-xs font-semibold text-indigo-700 transition-colors hover:bg-indigo-100"
                          >
                            <TrendingUp className="h-3.5 w-3.5" />
                            Gelişim
                          </Link>
                          <button
                            type="button"
                            onClick={() => setStudentToRemove(student)}
                            className="inline-flex items-center gap-1.5 rounded-lg border border-slate-200 px-2.5 py-1.5 text-xs font-semibold text-slate-600 transition-colors hover:border-rose-200 hover:bg-rose-50 hover:text-rose-700"
                          >
                            <UserMinus className="h-3.5 w-3.5" />
                            Çıkar
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>

      <ClassroomFormModal
        isOpen={editModalOpen}
        onClose={() => setEditModalOpen(false)}
        onSubmitForm={handleUpdate}
        initialValues={classroom}
        loading={submitting}
      />

      <ConfirmDialog
        isOpen={archiveConfirmOpen}
        onClose={() => setArchiveConfirmOpen(false)}
        onConfirm={handleArchive}
        title="Sınıfı Arşivle"
        message={`"${classroom.name}" sınıfını arşivlemek istediğinize emin misiniz? Arşivlenen sınıflara yeni öğrenci kaydı yapılamaz.`}
        confirmLabel="Sınıfı Arşivle"
        loading={submitting}
      />

      <ConfirmDialog
        isOpen={Boolean(studentToRemove)}
        onClose={() => setStudentToRemove(null)}
        onConfirm={handleRemoveStudent}
        title="Öğrenciyi Sınıftan Çıkar"
        message={
          studentToRemove
            ? `${studentToRemove.firstName} ${studentToRemove.lastName} adlı öğrenciyi bu sınıftan çıkarmak istediğinize emin misiniz?`
            : ''
        }
        confirmLabel="Sınıftan Çıkar"
        loading={submitting}
      />
    </div>
  );
}

import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { AlertCircle, Archive, Plus, RefreshCw, Users } from 'lucide-react';
import { createClassroom, fetchClassrooms } from '../../store/classroomSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ClassroomCard from '../../features/classrooms/ClassroomCard';
import ClassroomFormModal from '../../features/classrooms/ClassroomFormModal';

export default function ClassroomsPage() {
  const dispatch = useDispatch();
  const { items, loading, submitting, error } = useSelector((state) => state.classrooms);
  const { role } = useSelector((state) => state.auth);
  const [includeArchived, setIncludeArchived] = useState(false);
  const [createModalOpen, setCreateModalOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchClassrooms(includeArchived));
  }, [dispatch, includeArchived]);

  const handleCreateClassroom = async (payload) => {
    const result = await dispatch(createClassroom(payload));
    if (createClassroom.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Yeni sınıf başarıyla oluşturuldu.' }));
      setCreateModalOpen(false);
      return null;
    }
    return result.payload?.message || 'Sınıf oluşturulamadı.';
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold tracking-tight text-slate-900">Sınıflarım</h1>
          <p className="mt-1 text-sm text-slate-600">
            Sınıflarınızı yönetin, katılım kodlarını paylaşın ve kayıtlı öğrencileri takip edin.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          <label className="inline-flex cursor-pointer items-center gap-2 rounded-lg border border-slate-200 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50">
            <input
              type="checkbox"
              checked={includeArchived}
              onChange={(event) => setIncludeArchived(event.target.checked)}
              className="h-3.5 w-3.5 rounded border-slate-300 text-indigo-600 focus:ring-indigo-500"
            />
            <Archive className="h-3.5 w-3.5 text-slate-500" />
            Arşivlenenleri Göster
          </label>

          <Button onClick={() => setCreateModalOpen(true)}>
            <Plus className="h-4 w-4" />
            Yeni Sınıf Oluştur
          </Button>
        </div>
      </div>

      {loading && <LoadingSpinner message="Sınıflar yükleniyor..." />}

      {!loading && error && (
        <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-5 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h3 className="text-sm font-semibold text-rose-900">Sınıflar yüklenemedi</h3>
              <p className="mt-0.5 text-sm text-rose-700">{error}</p>
            </div>
          </div>
          <Button variant="secondary" onClick={() => dispatch(fetchClassrooms(includeArchived))}>
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      )}

      {!loading && !error && items.length === 0 && (
        <EmptyState
          icon={Users}
          title={includeArchived ? 'Henüz hiç sınıfınız yok' : 'Henüz aktif bir sınıfınız yok'}
          description="İlk sınıfınızı oluşturup katılım kodunu öğrencilerinizle paylaşarak hemen başlayabilirsiniz."
          action={
            <Button onClick={() => setCreateModalOpen(true)}>
              <Plus className="h-4 w-4" />
              İlk Sınıfı Oluştur
            </Button>
          }
        />
      )}

      {!loading && !error && items.length > 0 && (
        <div className="grid grid-cols-1 gap-5 md:grid-cols-2 xl:grid-cols-3">
          {items.map((classroom) => (
            <ClassroomCard key={classroom.id} classroom={classroom} role={role} />
          ))}
        </div>
      )}

      <ClassroomFormModal
        isOpen={createModalOpen}
        onClose={() => setCreateModalOpen(false)}
        onSubmitForm={handleCreateClassroom}
        loading={submitting}
      />
    </div>
  );
}

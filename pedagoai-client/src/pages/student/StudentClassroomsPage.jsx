import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { AlertCircle, BookOpen, RefreshCw } from 'lucide-react';
import { fetchClassrooms, joinClassroomByCode } from '../../store/classroomSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ClassroomCard from '../../features/classrooms/ClassroomCard';
import JoinClassroomCard from '../../features/classrooms/JoinClassroomCard';

export default function StudentClassroomsPage() {
  const dispatch = useDispatch();
  const { items, loading, submitting, error } = useSelector((state) => state.classrooms);
  const { role } = useSelector((state) => state.auth);

  useEffect(() => {
    dispatch(fetchClassrooms(false));
  }, [dispatch]);

  const handleJoin = async (joinCode) => {
    const result = await dispatch(joinClassroomByCode(joinCode));
    if (joinClassroomByCode.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: `"${result.payload.name}" sınıfına başarıyla katıldın!`,
        })
      );
      return null;
    }
    return result.payload?.message || 'Sınıfa katılınamadı.';
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">Sınıflarım</h1>
        <p className="mt-1 text-sm text-slate-600">
          Katılım koduyla yeni bir sınıfa katıl veya kayıtlı olduğun derslere eriş.
        </p>
      </div>

      <JoinClassroomCard onJoin={handleJoin} loading={submitting} />

      {loading && <LoadingSpinner message="Kayıtlı sınıfların yükleniyor..." />}

      {!loading && error && (
        <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-5 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h3 className="text-sm font-semibold text-rose-900">Sınıflar yüklenemedi</h3>
              <p className="mt-0.5 text-sm text-rose-700">{error}</p>
            </div>
          </div>
          <Button variant="secondary" onClick={() => dispatch(fetchClassrooms(false))}>
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      )}

      {!loading && !error && items.length === 0 && (
        <EmptyState
          icon={BookOpen}
          title="Henüz bir sınıfa kayıtlı değilsin"
          description="Öğretmeninin paylaştığı katılım kodunu yukarıdaki alana girerek ilk sınıfına katılabilirsin."
        />
      )}

      {!loading && !error && items.length > 0 && (
        <div className="grid grid-cols-1 gap-5 md:grid-cols-2 xl:grid-cols-3">
          {items.map((classroom) => (
            <ClassroomCard key={classroom.id} classroom={classroom} role={role} />
          ))}
        </div>
      )}
    </div>
  );
}

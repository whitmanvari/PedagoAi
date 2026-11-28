import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { AlertCircle, Send } from 'lucide-react';
import { fetchClassrooms } from '../../store/classroomSlice';
import Modal from '../../components/common/Modal';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';

export default function PublishContentModal({
  isOpen,
  onClose,
  onPublish,
  contentTitle,
  loading = false,
}) {
  const dispatch = useDispatch();
  const { items: classrooms, loading: classroomsLoading } = useSelector((state) => state.classrooms);
  const [selectedClassroomId, setSelectedClassroomId] = useState('');
  const [error, setError] = useState(null);

  const activeClassrooms = classrooms.filter((c) => !c.isArchived);

  useEffect(() => {
    if (isOpen) {
      setError(null);
      dispatch(fetchClassrooms(false));
    }
  }, [isOpen, dispatch]);

  useEffect(() => {
    if (activeClassrooms.length > 0 && !selectedClassroomId) {
      setSelectedClassroomId(activeClassrooms[0].id);
    }
  }, [activeClassrooms, selectedClassroomId]);

  const handleConfirm = async () => {
    if (!selectedClassroomId) {
      setError('Lütfen yayınlamak için bir sınıf seçin.');
      return;
    }
    setError(null);
    const errorMsg = await onPublish(selectedClassroomId);
    if (errorMsg) {
      setError(errorMsg);
    }
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title="Sınıfta Yayınla"
      subtitle={`"${contentTitle}" içeriğini seçeceğiniz sınıfta öğrencilerin erişimine açın.`}
      maxWidth="max-w-md"
    >
      {classroomsLoading ? (
        <LoadingSpinner message="Sınıflarınız yükleniyor..." />
      ) : activeClassrooms.length === 0 ? (
        <div className="rounded-xl border border-amber-200 bg-amber-50 p-4 text-sm text-amber-800">
          Yayınlama yapabilmek için önce en az bir aktif sınıf oluşturmanız gerekiyor.
        </div>
      ) : (
        <div className="space-y-4">
          {error && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{error}</span>
            </div>
          )}

          <div className="space-y-1.5">
            <label htmlFor="publish-classroom" className="block text-sm font-medium text-slate-700">
              Hedef Sınıf
            </label>
            <select
              id="publish-classroom"
              value={selectedClassroomId}
              onChange={(event) => setSelectedClassroomId(event.target.value)}
              className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            >
              {activeClassrooms.map((c) => (
                <option key={c.id} value={c.id}>
                  {c.name} ({c.subject} — {c.gradeLevel})
                </option>
              ))}
            </select>
          </div>

          <div className="flex items-center justify-end gap-3 pt-2">
            <Button variant="secondary" onClick={onClose} disabled={loading}>
              Vazgeç
            </Button>
            <Button onClick={handleConfirm} loading={loading}>
              <Send className="h-4 w-4" />
              Yayınla
            </Button>
          </div>
        </div>
      )}
    </Modal>
  );
}

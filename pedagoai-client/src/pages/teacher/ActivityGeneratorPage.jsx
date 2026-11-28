import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  CheckCircle2,
  Clock,
  Info,
  Puzzle,
  Save,
  Send,
  Sparkles,
  Trash2,
} from 'lucide-react';
import {
  approveActivity,
  deleteActivity,
  fetchActivities,
  fetchLessonPlans,
  generateActivity,
  publishActivity,
  updateActivity,
} from '../../store/studioSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ConfirmDialog from '../../components/common/ConfirmDialog';
import InteractiveStepDeck from '../../components/common/InteractiveStepDeck';
import StudioNavigationTabs from '../../features/studio/StudioNavigationTabs';
import ContentStatusBadge from '../../features/studio/ContentStatusBadge';
import PublishContentModal from '../../features/studio/PublishContentModal';

const ACTIVITY_TYPES = [
  'Grup Çalışması',
  'Vaka Analizi',
  'İstasyon Tekniği',
  'Tartışma / Münazara',
  'Uygulamalı Deney / Atölye',
  'Eğitsel Oyun',
];

const toLines = (arr) => (Array.isArray(arr) ? arr.join('\n') : '');
const fromLines = (text) =>
  String(text || '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);

export default function ActivityGeneratorPage() {
  const dispatch = useDispatch();
  const { activities, lessonPlans, loadingList, generating, saving, error } = useSelector(
    (state) => state.studio
  );

  const [form, setForm] = useState({
    lessonPlanId: '',
    subject: '',
    gradeLevel: '',
    topic: '',
    activityType: ACTIVITY_TYPES[0],
    durationMinutes: 20,
    additionalInstructions: '',
  });
  const [formError, setFormError] = useState(null);
  const [selectedId, setSelectedId] = useState(null);
  const [draft, setDraft] = useState(null);
  const [publishOpen, setPublishOpen] = useState(false);
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchActivities());
    dispatch(fetchLessonPlans());
  }, [dispatch]);

  useEffect(() => {
    if (!selectedId && activities.length > 0) {
      setSelectedId(activities[0].id);
    } else if (selectedId && !activities.some((a) => a.id === selectedId)) {
      setSelectedId(activities[0]?.id || null);
    }
  }, [activities, selectedId]);

  const selectedActivity = activities.find((a) => a.id === selectedId) || null;

  useEffect(() => {
    if (!selectedActivity) {
      setDraft(null);
      return;
    }
    setDraft({
      title: selectedActivity.title || '',
      activityType: selectedActivity.activityType || '',
      durationMinutes: selectedActivity.durationMinutes || 20,
      objective: selectedActivity.content?.objective || '',
      groupStructure: selectedActivity.content?.groupStructure || '',
      instructionsText: toLines(selectedActivity.content?.instructions),
      materialsText: toLines(selectedActivity.content?.materialsNeeded),
      assessmentCheck: selectedActivity.content?.assessmentCheck || '',
    });
  }, [selectedActivity]);

  const handleGenerate = async (event) => {
    event.preventDefault();
    if (!form.subject.trim() || !form.gradeLevel.trim() || !form.topic.trim()) {
      setFormError('Ders, sınıf düzeyi ve konu alanları zorunludur.');
      return;
    }
    setFormError(null);

    const result = await dispatch(
      generateActivity({
        lessonPlanId: form.lessonPlanId || null,
        subject: form.subject,
        gradeLevel: form.gradeLevel,
        topic: form.topic,
        activityType: form.activityType,
        durationMinutes: Number(form.durationMinutes) || 20,
        additionalInstructions: form.additionalInstructions.trim() || null,
      })
    );

    if (generateActivity.fulfilled.match(result)) {
      setSelectedId(result.payload.id);
      dispatch(addToast({ type: 'success', message: 'Etkinlik taslağı oluşturuldu.' }));
    } else {
      setFormError(result.payload?.message || 'Etkinlik üretilemedi.');
    }
  };

  const handleSave = async () => {
    if (!selectedActivity || !draft) return;
    const payload = {
      title: draft.title.trim(),
      activityType: draft.activityType.trim(),
      durationMinutes: Number(draft.durationMinutes) || 20,
      content: {
        objective: draft.objective.trim(),
        groupStructure: draft.groupStructure.trim(),
        instructions: fromLines(draft.instructionsText),
        materialsNeeded: fromLines(draft.materialsText),
        assessmentCheck: draft.assessmentCheck.trim(),
      },
    };

    const result = await dispatch(updateActivity({ id: selectedActivity.id, payload }));
    if (updateActivity.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Etkinlik güncellendi.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Kaydedilemedi.' }));
    }
  };

  const handleApprove = async () => {
    if (!selectedActivity) return;
    const result = await dispatch(approveActivity(selectedActivity.id));
    if (approveActivity.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Etkinlik onaylandı.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Onaylanamadı.' }));
    }
  };

  const handlePublish = async (classroomId) => {
    if (!selectedActivity) return 'Seçili etkinlik bulunamadı.';
    const result = await dispatch(publishActivity({ id: selectedActivity.id, classroomId }));
    if (publishActivity.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Etkinlik seçilen sınıfta yayınlandı.' }));
      setPublishOpen(false);
      return null;
    }
    return result.payload?.message || 'Yayınlanamadı.';
  };

  const handleDelete = async () => {
    if (!selectedActivity) return;
    const result = await dispatch(deleteActivity(selectedActivity.id));
    if (deleteActivity.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Etkinlik silindi.' }));
      setDeleteConfirmOpen(false);
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Silinemedi.' }));
    }
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">AI Teaching Studio</h1>
        <p className="mt-1 text-sm text-slate-600">
          Etkileşimli sınıf içi etkinlik taslakları üretin, düzenleyin ve sınıflarınızda paylaşın.
        </p>
      </div>

      <StudioNavigationTabs />

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">Yeni Etkinlik Taslağı Üret</h2>
        <form onSubmit={handleGenerate} className="mt-4 space-y-4">
          {formError && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 md:grid-cols-4">
            <Input
              id="act-subject"
              label="Ders"
              placeholder="Örn. Tarih"
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
            <Input
              id="act-grade"
              label="Sınıf Düzeyi"
              placeholder="Örn. 10. Sınıf"
              value={form.gradeLevel}
              onChange={(e) => setForm({ ...form, gradeLevel: e.target.value })}
            />
            <Input
              id="act-topic"
              label="Konu"
              placeholder="Örn. Coğrafi Keşifler"
              value={form.topic}
              onChange={(e) => setForm({ ...form, topic: e.target.value })}
            />
            <Input
              id="act-duration"
              type="number"
              min={5}
              max={180}
              label="Süre (Dakika)"
              value={form.durationMinutes}
              onChange={(e) => setForm({ ...form, durationMinutes: e.target.value })}
            />
          </div>

          <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
            <div className="space-y-1.5">
              <label htmlFor="act-type" className="block text-sm font-medium text-slate-700">
                Etkinlik Türü
              </label>
              <select
                id="act-type"
                value={form.activityType}
                onChange={(e) => setForm({ ...form, activityType: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              >
                {ACTIVITY_TYPES.map((type) => (
                  <option key={type} value={type}>
                    {type}
                  </option>
                ))}
              </select>
            </div>

            <div className="space-y-1.5">
              <label htmlFor="act-lp" className="block text-sm font-medium text-slate-700">
                Bağlı Ders Planı (Opsiyonel)
              </label>
              <select
                id="act-lp"
                value={form.lessonPlanId}
                onChange={(e) => setForm({ ...form, lessonPlanId: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              >
                <option value="">Bağımsız etkinlik</option>
                {lessonPlans.map((lp) => (
                  <option key={lp.id} value={lp.id}>
                    {lp.title}
                  </option>
                ))}
              </select>
            </div>

            <Input
              id="act-notes"
              label="Ek Yönerge (Opsiyonel)"
              placeholder="Örn. Akıllı tahta olmadan uygulanabilsin"
              value={form.additionalInstructions}
              onChange={(e) => setForm({ ...form, additionalInstructions: e.target.value })}
            />
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={generating}>
              <Sparkles className="h-4 w-4" />
              Yapay Zeka ile Etkinlik Üret
            </Button>
          </div>
        </form>
      </div>

      {generating && (
        <LoadingSpinner ai message="PedagoAI sınıf içi etkileşimli etkinlik adımlarını hazırlıyor..." />
      )}

      {loadingList ? (
        <LoadingSpinner message="Etkinlikleriniz yükleniyor..." />
      ) : error && activities.length === 0 ? (
        <div className="rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          {error}
        </div>
      ) : activities.length === 0 ? (
        <EmptyState
          icon={Puzzle}
          title="Henüz etkinlik taslağınız yok"
          description="Yukarıdaki formdan konu ve etkinlik türünü seçerek ilk sınıf içi etkinliğinizi oluşturabilirsiniz."
        />
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="space-y-2.5 lg:col-span-4">
            <h3 className="text-sm font-bold text-slate-700">Etkinliklerim ({activities.length})</h3>
            {activities.map((item) => (
              <button
                key={item.id}
                type="button"
                onClick={() => setSelectedId(item.id)}
                className={`w-full rounded-2xl border p-4 text-left transition-all ${
                  item.id === selectedId
                    ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-100'
                    : 'border-slate-200 bg-white hover:border-slate-300'
                }`}
              >
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-indigo-700">{item.activityType}</span>
                  <ContentStatusBadge status={item.status} />
                </div>
                <p className="mt-1.5 line-clamp-2 text-sm font-bold text-slate-900">{item.title}</p>
                <div className="mt-2 flex flex-wrap items-center gap-2 text-xs text-slate-500">
                  <span>{item.subject}</span>
                  <span>&bull;</span>
                  <span>{item.gradeLevel}</span>
                  <span>&bull;</span>
                  <span className="inline-flex items-center gap-1">
                    <Clock className="h-3 w-3" />
                    {item.durationMinutes} dk
                  </span>
                </div>
                {item.classroomName && (
                  <p className="mt-1.5 text-xs font-medium text-emerald-700">
                    Yayınlandığı Sınıf: {item.classroomName}
                  </p>
                )}
              </button>
            ))}
          </div>

          {selectedActivity && draft && (
            <div className="space-y-5 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-8">
              <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-200 pb-4">
                <div>
                  <div className="flex flex-wrap items-center gap-2">
                    <ContentStatusBadge status={selectedActivity.status} />
                    {selectedActivity.classroomName && (
                      <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                        {selectedActivity.classroomName}
                      </span>
                    )}
                  </div>
                  <p className="mt-1.5 text-xs text-slate-500">
                    {selectedActivity.subject} &bull; {selectedActivity.gradeLevel} &bull; {selectedActivity.topic}
                  </p>
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  <Button variant="secondary" onClick={handleSave} loading={saving}>
                    <Save className="h-4 w-4" />
                    Kaydet
                  </Button>
                  {selectedActivity.status === 'Draft' && (
                    <Button variant="primary" onClick={handleApprove} loading={saving}>
                      <CheckCircle2 className="h-4 w-4" />
                      Onayla
                    </Button>
                  )}
                  <Button
                    variant="primary"
                    disabled={selectedActivity.status === 'Draft' || saving}
                    title={
                      selectedActivity.status === 'Draft'
                        ? 'Yayınlamadan önce etkinliği onaylamanız gerekir'
                        : 'Sınıfta yayınla'
                    }
                    onClick={() => setPublishOpen(true)}
                  >
                    <Send className="h-4 w-4" />
                    Sınıfta Yayınla
                  </Button>
                  <Button variant="ghost" onClick={() => setDeleteConfirmOpen(true)} className="text-rose-600 hover:bg-rose-50 hover:text-rose-700">
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>

              {selectedActivity.isFallback && (
                <div className="flex items-start gap-2.5 rounded-xl border border-sky-200 bg-sky-50 px-4 py-3 text-xs text-sky-900">
                  <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
                  <span>API anahtarı tanımlı olmadığı için geliştirme örnek taslağı oluşturuldu.</span>
                </div>
              )}

              {fromLines(draft.instructionsText).length > 0 && (
                <InteractiveStepDeck
                  title="Etkileşimli Etkinlik Akışı"
                  subtitle="Uygulama adımlarını numaralı sekmelerle ve yatay kartlarla hızla gözden geçirin."
                  steps={[
                    ...(draft.objective
                      ? [
                          {
                            title: 'Hedef ve Kurgu',
                            meta: `${draft.durationMinutes || 20} dk`,
                            description: draft.objective,
                            blocks: [
                              ...(draft.groupStructure
                                ? [{ label: 'Grup Yapısı', text: draft.groupStructure }]
                                : []),
                              ...(fromLines(draft.materialsText).length > 0
                                ? [{ label: 'Gerekli Materyaller', items: fromLines(draft.materialsText) }]
                                : []),
                            ],
                          },
                        ]
                      : []),
                    ...fromLines(draft.instructionsText).map((stepText, idx) => ({
                      title: `Uygulama Adımı ${idx + 1}`,
                      meta: draft.activityType || 'Etkinlik',
                      blocks: [{ label: 'Yönerge', text: stepText }],
                    })),
                    ...(draft.assessmentCheck
                      ? [
                          {
                            title: 'Değerlendirme Kontrolü',
                            meta: 'Kapanış',
                            blocks: [{ label: 'Kontrol Kriteri', text: draft.assessmentCheck }],
                          },
                        ]
                      : []),
                  ]}
                />
              )}

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-4">
                <div className="sm:col-span-2">
                  <Input
                    id="edit-act-title"
                    label="Etkinlik Başlığı"
                    value={draft.title}
                    onChange={(e) => setDraft({ ...draft, title: e.target.value })}
                  />
                </div>
                <Input
                  id="edit-act-type"
                  label="Etkinlik Türü"
                  value={draft.activityType}
                  onChange={(e) => setDraft({ ...draft, activityType: e.target.value })}
                />
                <Input
                  id="edit-act-duration"
                  type="number"
                  min={5}
                  max={180}
                  label="Süre (dk)"
                  value={draft.durationMinutes}
                  onChange={(e) => setDraft({ ...draft, durationMinutes: e.target.value })}
                />
              </div>

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <Input
                  id="edit-act-obj"
                  label="Etkinlik Hedefi"
                  value={draft.objective}
                  onChange={(e) => setDraft({ ...draft, objective: e.target.value })}
                />
                <Input
                  id="edit-act-group"
                  label="Grup Yapısı"
                  value={draft.groupStructure}
                  onChange={(e) => setDraft({ ...draft, groupStructure: e.target.value })}
                />
              </div>

              <div className="space-y-1.5">
                <label className="block text-sm font-medium text-slate-700">
                  Uygulama Adımları (Her satıra bir adım)
                </label>
                <textarea
                  rows={5}
                  value={draft.instructionsText}
                  onChange={(e) => setDraft({ ...draft, instructionsText: e.target.value })}
                  className="block w-full rounded-lg border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                />
              </div>

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Gerekli Materyaller (Her satıra bir madde)
                  </label>
                  <textarea
                    rows={3}
                    value={draft.materialsText}
                    onChange={(e) => setDraft({ ...draft, materialsText: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                  />
                </div>
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Değerlendirme Kontrolü
                  </label>
                  <textarea
                    rows={3}
                    value={draft.assessmentCheck}
                    onChange={(e) => setDraft({ ...draft, assessmentCheck: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                  />
                </div>
              </div>
            </div>
          )}
        </div>
      )}

      <PublishContentModal
        isOpen={publishOpen}
        onClose={() => setPublishOpen(false)}
        onPublish={handlePublish}
        contentTitle={selectedActivity?.title || ''}
        loading={saving}
      />

      <ConfirmDialog
        isOpen={deleteConfirmOpen}
        onClose={() => setDeleteConfirmOpen(false)}
        onConfirm={handleDelete}
        title="Etkinliği Sil"
        message={`"${selectedActivity?.title}" etkinliğini kalıcı olarak silmek istediğinize emin misiniz?`}
        confirmLabel="Sil"
        loading={saving}
      />
    </div>
  );
}

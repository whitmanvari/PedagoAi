import { useEffect, useState } from 'react';
import { useLocation } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  BookOpen,
  CheckCircle2,
  Clock,
  Info,
  Printer,
  Save,
  Send,
  Sparkles,
  Trash2,
} from 'lucide-react';
import {
  approveLessonPlan,
  deleteLessonPlan,
  fetchLessonPlans,
  generateLessonPlan,
  publishLessonPlan,
  updateLessonPlan,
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
import { MODEL_LABELS, printLessonPlanDocument } from '../../utils/printExport';

const MODEL_OPTIONS = [
  { value: 'FiveE', label: '5E Öğretim Modeli' },
  { value: 'DirectInstruction', label: 'Doğrudan Öğretim (Direct Instruction)' },
  { value: 'InquiryBased', label: 'Sorgulama Temelli Öğrenme (Inquiry)' },
  { value: 'ProjectBasedLearning', label: 'Proje Tabanlı Öğrenme (PBL)' },
  { value: 'CooperativeLearning', label: 'İşbirlikli Öğrenme (Cooperative)' },
];

const toLines = (arr) => (Array.isArray(arr) ? arr.join('\n') : '');
const fromLines = (text) =>
  String(text || '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);

export default function LessonPlannerPage() {
  const location = useLocation();
  const dispatch = useDispatch();
  const { lessonPlans, loadingList, generating, saving, error } = useSelector((state) => state.studio);

  const prefill = location.state?.prefill;
  const [form, setForm] = useState({
    subject: prefill?.subject || '',
    gradeLevel: prefill?.gradeLevel || '',
    topic: prefill?.topic || '',
    instructionalModel: prefill?.instructionalModel || 'FiveE',
    durationMinutes: 40,
    targetOutcomes: prefill?.targetOutcomes || '',
  });
  const [formError, setFormError] = useState(null);
  const [selectedId, setSelectedId] = useState(null);
  const [draft, setDraft] = useState(null);
  const [publishOpen, setPublishOpen] = useState(false);
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchLessonPlans());
  }, [dispatch]);

  useEffect(() => {
    if (!selectedId && lessonPlans.length > 0) {
      setSelectedId(lessonPlans[0].id);
    } else if (selectedId && !lessonPlans.some((p) => p.id === selectedId)) {
      setSelectedId(lessonPlans[0]?.id || null);
    }
  }, [lessonPlans, selectedId]);

  const selectedPlan = lessonPlans.find((p) => p.id === selectedId) || null;

  useEffect(() => {
    if (!selectedPlan) {
      setDraft(null);
      return;
    }
    setDraft({
      title: selectedPlan.title || '',
      durationMinutes: selectedPlan.durationMinutes || 40,
      outcomesText: toLines(selectedPlan.learningOutcomes),
      summary: selectedPlan.content?.summary || '',
      assessmentStrategy: selectedPlan.content?.assessmentStrategy || '',
      differentiationNotes: selectedPlan.content?.differentiationNotes || '',
      phases: (selectedPlan.content?.phases || []).map((ph) => ({
        phaseName: ph.phaseName || '',
        durationMinutes: ph.durationMinutes || 10,
        teacherActionsText: toLines(ph.teacherActions),
        studentActionsText: toLines(ph.studentActions),
        materialsText: toLines(ph.materialsNeeded),
      })),
    });
  }, [selectedPlan]);

  const handleGenerate = async (event) => {
    event.preventDefault();
    if (!form.subject.trim() || !form.gradeLevel.trim() || !form.topic.trim()) {
      setFormError('Ders, sınıf düzeyi ve konu alanları zorunludur.');
      return;
    }
    setFormError(null);

    const result = await dispatch(
      generateLessonPlan({
        ...form,
        durationMinutes: Number(form.durationMinutes) || 40,
        targetOutcomes: form.targetOutcomes.trim() || null,
      })
    );

    if (generateLessonPlan.fulfilled.match(result)) {
      setSelectedId(result.payload.id);
      dispatch(addToast({ type: 'success', message: 'Ders planı taslağı oluşturuldu.' }));
    } else {
      setFormError(result.payload?.message || 'Ders planı üretilemedi.');
    }
  };

  const handleSaveDraft = async () => {
    if (!selectedPlan || !draft) return;
    const payload = {
      title: draft.title.trim(),
      durationMinutes: Number(draft.durationMinutes) || 40,
      learningOutcomes: fromLines(draft.outcomesText),
      content: {
        summary: draft.summary.trim(),
        assessmentStrategy: draft.assessmentStrategy.trim(),
        differentiationNotes: draft.differentiationNotes.trim(),
        phases: draft.phases.map((ph) => ({
          phaseName: ph.phaseName.trim(),
          durationMinutes: Number(ph.durationMinutes) || 5,
          teacherActions: fromLines(ph.teacherActionsText),
          studentActions: fromLines(ph.studentActionsText),
          materialsNeeded: fromLines(ph.materialsText),
        })),
      },
    };

    const result = await dispatch(updateLessonPlan({ id: selectedPlan.id, payload }));
    if (updateLessonPlan.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Ders planı değişiklikleri kaydedildi.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Kaydedilemedi.' }));
    }
  };

  const handleApprove = async () => {
    if (!selectedPlan) return;
    const result = await dispatch(approveLessonPlan(selectedPlan.id));
    if (approveLessonPlan.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Ders planı onaylandı. Artık sınıfta yayınlayabilirsiniz.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Onaylanamadı.' }));
    }
  };

  const handlePublish = async (classroomId) => {
    if (!selectedPlan) return 'Seçili ders planı bulunamadı.';
    const result = await dispatch(publishLessonPlan({ id: selectedPlan.id, classroomId }));
    if (publishLessonPlan.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Ders planı seçilen sınıfta yayınlandı.' }));
      setPublishOpen(false);
      return null;
    }
    return result.payload?.message || 'Yayınlanamadı.';
  };

  const handleDelete = async () => {
    if (!selectedPlan) return;
    const result = await dispatch(deleteLessonPlan(selectedPlan.id));
    if (deleteLessonPlan.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Ders planı silindi.' }));
      setDeleteConfirmOpen(false);
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Silinemedi.' }));
    }
  };

  const updatePhaseField = (index, field, value) => {
    setDraft((prev) => {
      if (!prev) return prev;
      const nextPhases = prev.phases.map((p, idx) => (idx === index ? { ...p, [field]: value } : p));
      return { ...prev, phases: nextPhases };
    });
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">AI Teaching Studio</h1>
        <p className="mt-1 text-sm text-slate-600">
          Pedagojik modellere uygun ders planları üretin, düzenleyin, onaylayın ve sınıflarınızda yayınlayın.
        </p>
      </div>

      <StudioNavigationTabs />

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">Yeni Ders Planı Taslağı Üret</h2>
        <form onSubmit={handleGenerate} className="mt-4 space-y-4">
          {formError && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 md:grid-cols-4">
            <Input
              id="lp-subject"
              label="Ders"
              placeholder="Örn. Fen Bilimleri"
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
            <Input
              id="lp-grade"
              label="Sınıf Düzeyi"
              placeholder="Örn. 7. Sınıf"
              value={form.gradeLevel}
              onChange={(e) => setForm({ ...form, gradeLevel: e.target.value })}
            />
            <Input
              id="lp-topic"
              label="Konu"
              placeholder="Örn. Hücre Bölünmesi (Mitoz)"
              value={form.topic}
              onChange={(e) => setForm({ ...form, topic: e.target.value })}
            />
            <Input
              id="lp-duration"
              type="number"
              min={10}
              max={240}
              label="Süre (Dakika)"
              value={form.durationMinutes}
              onChange={(e) => setForm({ ...form, durationMinutes: e.target.value })}
            />
          </div>

          <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
            <div className="space-y-1.5">
              <label htmlFor="lp-model" className="block text-sm font-medium text-slate-700">
                Öğretim Modeli
              </label>
              <select
                id="lp-model"
                value={form.instructionalModel}
                onChange={(e) => setForm({ ...form, instructionalModel: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              >
                {MODEL_OPTIONS.map((opt) => (
                  <option key={opt.value} value={opt.value}>
                    {opt.label}
                  </option>
                ))}
              </select>
            </div>

            <Input
              id="lp-outcomes"
              label="Hedef Kazanımlar (Opsiyonel)"
              placeholder="Örn. Mitozun canlılar için önemini açıklar."
              value={form.targetOutcomes}
              onChange={(e) => setForm({ ...form, targetOutcomes: e.target.value })}
            />
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={generating}>
              <Sparkles className="h-4 w-4" />
              Yapay Zeka ile Taslak Üret
            </Button>
          </div>
        </form>
      </div>

      {generating && (
        <LoadingSpinner ai message="PedagoAI seçtiğiniz öğretim modeline göre ders planını oluşturuyor..." />
      )}

      {loadingList ? (
        <LoadingSpinner message="Ders planlarınız yükleniyor..." />
      ) : error && lessonPlans.length === 0 ? (
        <div className="rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          {error}
        </div>
      ) : lessonPlans.length === 0 ? (
        <EmptyState
          icon={BookOpen}
          title="Henüz ders planı taslağınız yok"
          description="Yukarıdaki formu doldurarak seçtiğiniz öğretim modeline uygun ilk ders planınızı oluşturabilirsiniz."
        />
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="space-y-2.5 lg:col-span-4">
            <h3 className="text-sm font-bold text-slate-700">Ders Planlarım ({lessonPlans.length})</h3>
            {lessonPlans.map((plan) => (
              <button
                key={plan.id}
                type="button"
                onClick={() => setSelectedId(plan.id)}
                className={`w-full rounded-2xl border p-4 text-left transition-all ${
                  plan.id === selectedId
                    ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-100'
                    : 'border-slate-200 bg-white hover:border-slate-300'
                }`}
              >
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-indigo-700">
                    {MODEL_LABELS[plan.instructionalModel] || plan.instructionalModel}
                  </span>
                  <ContentStatusBadge status={plan.status} />
                </div>
                <p className="mt-1.5 line-clamp-2 text-sm font-bold text-slate-900">{plan.title}</p>
                <div className="mt-2 flex flex-wrap items-center gap-2 text-xs text-slate-500">
                  <span>{plan.subject}</span>
                  <span>&bull;</span>
                  <span>{plan.gradeLevel}</span>
                  <span>&bull;</span>
                  <span className="inline-flex items-center gap-1">
                    <Clock className="h-3 w-3" />
                    {plan.durationMinutes} dk
                  </span>
                </div>
                {plan.classroomName && (
                  <p className="mt-1.5 text-xs font-medium text-emerald-700">
                    Yayınlandığı Sınıf: {plan.classroomName}
                  </p>
                )}
              </button>
            ))}
          </div>

          {selectedPlan && draft && (
            <div className="space-y-5 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-8">
              <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-200 pb-4">
                <div>
                  <div className="flex flex-wrap items-center gap-2">
                    <ContentStatusBadge status={selectedPlan.status} />
                    <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
                      {MODEL_LABELS[selectedPlan.instructionalModel] || selectedPlan.instructionalModel}
                    </span>
                    {selectedPlan.classroomName && (
                      <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                        {selectedPlan.classroomName}
                      </span>
                    )}
                  </div>
                  <p className="mt-1.5 text-xs text-slate-500">
                    {selectedPlan.subject} &bull; {selectedPlan.gradeLevel} &bull; {selectedPlan.topic}
                  </p>
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  <Button variant="secondary" onClick={handleSaveDraft} loading={saving}>
                    <Save className="h-4 w-4" />
                    Kaydet
                  </Button>
                  {selectedPlan.status === 'Draft' && (
                    <Button variant="primary" onClick={handleApprove} loading={saving}>
                      <CheckCircle2 className="h-4 w-4" />
                      Onayla
                    </Button>
                  )}
                  <Button
                    variant="primary"
                    disabled={selectedPlan.status === 'Draft' || saving}
                    title={
                      selectedPlan.status === 'Draft'
                        ? 'Yayınlamadan önce içeriği onaylamanız gerekir'
                        : 'Sınıfta yayınla'
                    }
                    onClick={() => setPublishOpen(true)}
                  >
                    <Send className="h-4 w-4" />
                    Sınıfta Yayınla
                  </Button>
                  <Button
                    variant="secondary"
                    onClick={() => {
                      const ok = printLessonPlanDocument(selectedPlan);
                      if (!ok) {
                        dispatch(addToast({ type: 'warning', message: 'Lütfen tarayıcı açılır pencere iznini kontrol edin.' }));
                      }
                    }}
                  >
                    <Printer className="h-4 w-4" />
                    PDF / Yazdır
                  </Button>
                  <Button variant="ghost" onClick={() => setDeleteConfirmOpen(true)} className="text-rose-600 hover:bg-rose-50 hover:text-rose-700">
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>

              {selectedPlan.isFallback && (
                <div className="flex items-start gap-2.5 rounded-xl border border-sky-200 bg-sky-50 px-4 py-3 text-xs text-sky-900">
                  <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
                  <span>
                    API anahtarı tanımlı olmadığı için geliştirme örnek taslağı oluşturuldu. Gerçek AI yanıtı
                    almak için yerel yapılandırma dosyanıza API anahtarınızı ekleyebilirsiniz.
                  </span>
                </div>
              )}

              {selectedPlan.status === 'Draft' && (
                <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-2.5 text-xs font-medium text-amber-800">
                  Bu ders planı henüz taslak aşamasındadır. Düzenlemelerinizi kontrol ettikten sonra
                  <strong> Onayla</strong> butonuna basarak sınıfta yayınlanabilir hâle getirebilirsiniz.
                </div>
              )}

              {draft.phases.length > 0 && (
                <InteractiveStepDeck
                  title="Etkileşimli Ders Aşamaları"
                  subtitle="Numaralı adımlara tıklayarak veya kartları yatay kaydırarak tüm ders akışını önizleyin."
                  steps={draft.phases.map((phase, idx) => ({
                    title: phase.phaseName || `Aşama ${idx + 1}`,
                    meta: `${phase.durationMinutes || 5} dk`,
                    blocks: [
                      {
                        label: 'Öğretmen Uygulamaları',
                        items: fromLines(phase.teacherActionsText),
                      },
                      {
                        label: 'Öğrenci Etkinlikleri',
                        items: fromLines(phase.studentActionsText),
                      },
                      ...(fromLines(phase.materialsText).length > 0
                        ? [{ label: 'Materyaller', items: fromLines(phase.materialsText) }]
                        : []),
                    ],
                  }))}
                />
              )}

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-4">
                <div className="sm:col-span-3">
                  <Input
                    id="edit-lp-title"
                    label="Ders Planı Başlığı"
                    value={draft.title}
                    onChange={(e) => setDraft({ ...draft, title: e.target.value })}
                  />
                </div>
                <Input
                  id="edit-lp-duration"
                  type="number"
                  min={10}
                  max={240}
                  label="Süre (dk)"
                  value={draft.durationMinutes}
                  onChange={(e) => setDraft({ ...draft, durationMinutes: e.target.value })}
                />
              </div>

              <div className="space-y-1.5">
                <label className="block text-sm font-medium text-slate-700">Ders Özeti</label>
                <textarea
                  rows={2}
                  value={draft.summary}
                  onChange={(e) => setDraft({ ...draft, summary: e.target.value })}
                  className="block w-full rounded-lg border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                />
              </div>

              <div className="space-y-1.5">
                <label className="block text-sm font-medium text-slate-700">
                  Öğrenme Kazanımları (Her satıra bir kazanım)
                </label>
                <textarea
                  rows={3}
                  value={draft.outcomesText}
                  onChange={(e) => setDraft({ ...draft, outcomesText: e.target.value })}
                  className="block w-full rounded-lg border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                />
              </div>

              <div className="space-y-4">
                <h3 className="text-sm font-bold text-slate-800">Ders Aşamaları</h3>
                {draft.phases.map((phase, index) => (
                  <div key={index} className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
                      <div className="sm:col-span-3">
                        <Input
                          id={`phase-name-${index}`}
                          label="Aşama Adı"
                          value={phase.phaseName}
                          onChange={(e) => updatePhaseField(index, 'phaseName', e.target.value)}
                        />
                      </div>
                      <Input
                        id={`phase-dur-${index}`}
                        type="number"
                        min={1}
                        label="Süre (dk)"
                        value={phase.durationMinutes}
                        onChange={(e) => updatePhaseField(index, 'durationMinutes', e.target.value)}
                      />
                    </div>

                    <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                      <div>
                        <label className="mb-1 block text-xs font-semibold text-slate-600">
                          Öğretmen Uygulamaları
                        </label>
                        <textarea
                          rows={3}
                          value={phase.teacherActionsText}
                          onChange={(e) => updatePhaseField(index, 'teacherActionsText', e.target.value)}
                          className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 focus:border-indigo-500 focus:outline-none"
                        />
                      </div>
                      <div>
                        <label className="mb-1 block text-xs font-semibold text-slate-600">
                          Öğrenci Etkinlikleri
                        </label>
                        <textarea
                          rows={3}
                          value={phase.studentActionsText}
                          onChange={(e) => updatePhaseField(index, 'studentActionsText', e.target.value)}
                          className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 focus:border-indigo-500 focus:outline-none"
                        />
                      </div>
                    </div>

                    <div>
                      <label className="mb-1 block text-xs font-semibold text-slate-600">
                        Materyaller (Her satıra bir materyal)
                      </label>
                      <textarea
                        rows={2}
                        value={phase.materialsText}
                        onChange={(e) => updatePhaseField(index, 'materialsText', e.target.value)}
                        className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 focus:border-indigo-500 focus:outline-none"
                      />
                    </div>
                  </div>
                ))}
              </div>

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Ölçme ve Değerlendirme Stratejisi
                  </label>
                  <textarea
                    rows={3}
                    value={draft.assessmentStrategy}
                    onChange={(e) => setDraft({ ...draft, assessmentStrategy: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                  />
                </div>
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Farklılaştırma Notları
                  </label>
                  <textarea
                    rows={3}
                    value={draft.differentiationNotes}
                    onChange={(e) => setDraft({ ...draft, differentiationNotes: e.target.value })}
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
        contentTitle={selectedPlan?.title || ''}
        loading={saving}
      />

      <ConfirmDialog
        isOpen={deleteConfirmOpen}
        onClose={() => setDeleteConfirmOpen(false)}
        onConfirm={handleDelete}
        title="Ders Planını Sil"
        message={`"${selectedPlan?.title}" ders planını kalıcı olarak silmek istediğinize emin misiniz?`}
        confirmLabel="Sil"
        loading={saving}
      />
    </div>
  );
}

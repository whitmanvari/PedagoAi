import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  CheckCircle2,
  FileText,
  Info,
  Printer,
  Save,
  Send,
  Sparkles,
  Trash2,
} from 'lucide-react';
import {
  approveMaterial,
  deleteMaterial,
  fetchLessonPlans,
  fetchMaterials,
  generateMaterial,
  publishMaterial,
  updateMaterial,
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
import { MATERIAL_TYPE_LABELS, printMaterialDocument } from '../../utils/printExport';

const MATERIAL_OPTIONS = [
  { value: 'Worksheet', label: 'Çalışma Kağıdı' },
  { value: 'Summary', label: 'Konu Özeti' },
  { value: 'PresentationOutline', label: 'Sunum Taslağı' },
  { value: 'StudyGuide', label: 'Çalışma Rehberi' },
];

const toLines = (arr) => (Array.isArray(arr) ? arr.join('\n') : '');
const fromLines = (text) =>
  String(text || '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);

export default function LearningMaterialsPage() {
  const dispatch = useDispatch();
  const { materials, lessonPlans, loadingList, generating, saving, error } = useSelector(
    (state) => state.studio
  );

  const [form, setForm] = useState({
    lessonPlanId: '',
    subject: '',
    gradeLevel: '',
    topic: '',
    materialType: 'Worksheet',
    additionalInstructions: '',
  });
  const [formError, setFormError] = useState(null);
  const [selectedId, setSelectedId] = useState(null);
  const [draft, setDraft] = useState(null);
  const [publishOpen, setPublishOpen] = useState(false);
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchMaterials());
    dispatch(fetchLessonPlans());
  }, [dispatch]);

  useEffect(() => {
    if (!selectedId && materials.length > 0) {
      setSelectedId(materials[0].id);
    } else if (selectedId && !materials.some((m) => m.id === selectedId)) {
      setSelectedId(materials[0]?.id || null);
    }
  }, [materials, selectedId]);

  const selectedMaterial = materials.find((m) => m.id === selectedId) || null;

  useEffect(() => {
    if (!selectedMaterial) {
      setDraft(null);
      return;
    }
    setDraft({
      title: selectedMaterial.title || '',
      materialType: selectedMaterial.materialType || 'Worksheet',
      overview: selectedMaterial.content?.overview || '',
      sections: (selectedMaterial.content?.sections || []).map((sec) => ({
        heading: sec.heading || '',
        body: sec.body || '',
        promptsText: toLines(sec.discussionPrompts),
      })),
      keyTakeawaysText: toLines(selectedMaterial.content?.keyTakeaways),
      practiceQuestionsText: toLines(selectedMaterial.content?.practiceQuestions),
    });
  }, [selectedMaterial]);

  const handleGenerate = async (event) => {
    event.preventDefault();
    if (!form.subject.trim() || !form.gradeLevel.trim() || !form.topic.trim()) {
      setFormError('Ders, sınıf düzeyi ve konu alanları zorunludur.');
      return;
    }
    setFormError(null);

    const result = await dispatch(
      generateMaterial({
        lessonPlanId: form.lessonPlanId || null,
        subject: form.subject,
        gradeLevel: form.gradeLevel,
        topic: form.topic,
        materialType: form.materialType,
        additionalInstructions: form.additionalInstructions.trim() || null,
      })
    );

    if (generateMaterial.fulfilled.match(result)) {
      setSelectedId(result.payload.id);
      dispatch(addToast({ type: 'success', message: 'Öğrenme materyali taslağı oluşturuldu.' }));
    } else {
      setFormError(result.payload?.message || 'Materyal üretilemedi.');
    }
  };

  const handleSave = async () => {
    if (!selectedMaterial || !draft) return;
    const payload = {
      title: draft.title.trim(),
      materialType: draft.materialType,
      content: {
        overview: draft.overview.trim(),
        sections: draft.sections.map((sec) => ({
          heading: sec.heading.trim(),
          body: sec.body.trim(),
          discussionPrompts: fromLines(sec.promptsText),
        })),
        keyTakeaways: fromLines(draft.keyTakeawaysText),
        practiceQuestions: fromLines(draft.practiceQuestionsText),
      },
    };

    const result = await dispatch(updateMaterial({ id: selectedMaterial.id, payload }));
    if (updateMaterial.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Materyal güncellendi.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Kaydedilemedi.' }));
    }
  };

  const handleApprove = async () => {
    if (!selectedMaterial) return;
    const result = await dispatch(approveMaterial(selectedMaterial.id));
    if (approveMaterial.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Materyal onaylandı.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Onaylanamadı.' }));
    }
  };

  const handlePublish = async (classroomId) => {
    if (!selectedMaterial) return 'Seçili materyal bulunamadı.';
    const result = await dispatch(publishMaterial({ id: selectedMaterial.id, classroomId }));
    if (publishMaterial.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Materyal seçilen sınıfta yayınlandı.' }));
      setPublishOpen(false);
      return null;
    }
    return result.payload?.message || 'Yayınlanamadı.';
  };

  const handleDelete = async () => {
    if (!selectedMaterial) return;
    const result = await dispatch(deleteMaterial(selectedMaterial.id));
    if (deleteMaterial.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Materyal silindi.' }));
      setDeleteConfirmOpen(false);
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Silinemedi.' }));
    }
  };

  const handlePrintPdf = () => {
    if (!selectedMaterial) return;
    const ok = printMaterialDocument(selectedMaterial);
    if (!ok) {
      dispatch(addToast({ type: 'warning', message: 'Yazdırma penceresi açılamadı; tarayıcı engelini kontrol edin.' }));
    }
  };

  const updateSection = (index, field, value) => {
    setDraft((prev) => {
      if (!prev) return prev;
      const nextSections = prev.sections.map((sec, idx) =>
        idx === index ? { ...sec, [field]: value } : sec
      );
      return { ...prev, sections: nextSections };
    });
  };

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">AI Teaching Studio</h1>
        <p className="mt-1 text-sm text-slate-600">
          Çalışma kağıtları, konu özetleri ve rehberler üretin; düzenleyip PDF olarak yazdırın veya sınıfta yayınlayın.
        </p>
      </div>

      <StudioNavigationTabs />

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">Yeni Öğrenme Materyali Üret</h2>
        <form onSubmit={handleGenerate} className="mt-4 space-y-4">
          {formError && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 md:grid-cols-4">
            <Input
              id="mat-subject"
              label="Ders"
              placeholder="Örn. Biyoloji"
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
            <Input
              id="mat-grade"
              label="Sınıf Düzeyi"
              placeholder="Örn. 9. Sınıf"
              value={form.gradeLevel}
              onChange={(e) => setForm({ ...form, gradeLevel: e.target.value })}
            />
            <Input
              id="mat-topic"
              label="Konu"
              placeholder="Örn. Hücre Organelleri"
              value={form.topic}
              onChange={(e) => setForm({ ...form, topic: e.target.value })}
            />
            <div className="space-y-1.5">
              <label htmlFor="mat-type" className="block text-sm font-medium text-slate-700">
                Materyal Türü
              </label>
              <select
                id="mat-type"
                value={form.materialType}
                onChange={(e) => setForm({ ...form, materialType: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              >
                {MATERIAL_OPTIONS.map((opt) => (
                  <option key={opt.value} value={opt.value}>
                    {opt.label}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
            <div className="space-y-1.5">
              <label htmlFor="mat-lp" className="block text-sm font-medium text-slate-700">
                Bağlı Ders Planı (Opsiyonel)
              </label>
              <select
                id="mat-lp"
                value={form.lessonPlanId}
                onChange={(e) => setForm({ ...form, lessonPlanId: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              >
                <option value="">Bağımsız materyal</option>
                {lessonPlans.map((lp) => (
                  <option key={lp.id} value={lp.id}>
                    {lp.title}
                  </option>
                ))}
              </select>
            </div>

            <Input
              id="mat-notes"
              label="Ek Yönerge (Opsiyonel)"
              placeholder="Örn. Günlük hayattan örnekler ve 5 alıştırma sorusu içersin"
              value={form.additionalInstructions}
              onChange={(e) => setForm({ ...form, additionalInstructions: e.target.value })}
            />
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={generating}>
              <Sparkles className="h-4 w-4" />
              Yapay Zeka ile Materyal Üret
            </Button>
          </div>
        </form>
      </div>

      {generating && (
        <LoadingSpinner ai message="PedagoAI yapılandırılmış öğrenme materyali bölümlerini üretiyor..." />
      )}

      {loadingList ? (
        <LoadingSpinner message="Materyalleriniz yükleniyor..." />
      ) : error && materials.length === 0 ? (
        <div className="rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          {error}
        </div>
      ) : materials.length === 0 ? (
        <EmptyState
          icon={FileText}
          title="Henüz öğrenme materyaliniz yok"
          description="Yukarıdaki formdan çalışma kağıdı, konu özeti veya çalışma rehberi taslağı üretebilirsiniz."
        />
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="space-y-2.5 lg:col-span-4">
            <h3 className="text-sm font-bold text-slate-700">Materyallerim ({materials.length})</h3>
            {materials.map((item) => (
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
                  <span className="text-xs font-semibold text-indigo-700">
                    {MATERIAL_TYPE_LABELS[item.materialType] || item.materialType}
                  </span>
                  <ContentStatusBadge status={item.status} />
                </div>
                <p className="mt-1.5 line-clamp-2 text-sm font-bold text-slate-900">{item.title}</p>
                <p className="mt-2 text-xs text-slate-500">
                  {item.subject} &bull; {item.gradeLevel}
                </p>
                {item.classroomName && (
                  <p className="mt-1.5 text-xs font-medium text-emerald-700">
                    Yayınlandığı Sınıf: {item.classroomName}
                  </p>
                )}
              </button>
            ))}
          </div>

          {selectedMaterial && draft && (
            <div className="space-y-5 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-8">
              <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-200 pb-4">
                <div>
                  <div className="flex flex-wrap items-center gap-2">
                    <ContentStatusBadge status={selectedMaterial.status} />
                    <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
                      {MATERIAL_TYPE_LABELS[selectedMaterial.materialType] || selectedMaterial.materialType}
                    </span>
                    {selectedMaterial.classroomName && (
                      <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                        {selectedMaterial.classroomName}
                      </span>
                    )}
                  </div>
                  <p className="mt-1.5 text-xs text-slate-500">
                    {selectedMaterial.subject} &bull; {selectedMaterial.gradeLevel} &bull; {selectedMaterial.topic}
                  </p>
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  <Button variant="secondary" onClick={handleSave} loading={saving}>
                    <Save className="h-4 w-4" />
                    Kaydet
                  </Button>
                  {selectedMaterial.status === 'Draft' && (
                    <Button variant="primary" onClick={handleApprove} loading={saving}>
                      <CheckCircle2 className="h-4 w-4" />
                      Onayla
                    </Button>
                  )}
                  <Button
                    variant="primary"
                    disabled={selectedMaterial.status === 'Draft' || saving}
                    title={
                      selectedMaterial.status === 'Draft'
                        ? 'Yayınlamadan önce materyali onaylamanız gerekir'
                        : 'Sınıfta yayınla'
                    }
                    onClick={() => setPublishOpen(true)}
                  >
                    <Send className="h-4 w-4" />
                    Sınıfta Yayınla
                  </Button>
                  <Button variant="secondary" onClick={handlePrintPdf}>
                    <Printer className="h-4 w-4" />
                    PDF / Yazdır
                  </Button>
                  <Button variant="ghost" onClick={() => setDeleteConfirmOpen(true)} className="text-rose-600 hover:bg-rose-50 hover:text-rose-700">
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>

              {selectedMaterial.isFallback && (
                <div className="flex items-start gap-2.5 rounded-xl border border-sky-200 bg-sky-50 px-4 py-3 text-xs text-sky-900">
                  <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
                  <span>API anahtarı tanımlı olmadığı için geliştirme örnek taslağı oluşturuldu.</span>
                </div>
              )}

              {draft.sections.length > 0 && (
                <InteractiveStepDeck
                  title="Etkileşimli Materyal Bölümleri"
                  subtitle="Materyalin her bölümünü numaralı sekmelerle inceleyebilir, aşağıdan detaylı düzenleme yapabilirsiniz."
                  steps={[
                    ...draft.sections.map((section, idx) => ({
                      title: section.heading || `Bölüm ${idx + 1}`,
                      meta: MATERIAL_TYPE_LABELS[draft.materialType] || draft.materialType,
                      blocks: [
                        { label: 'İçerik', text: section.body },
                        ...(fromLines(section.promptsText).length > 0
                          ? [{ label: 'Tartışma Soruları', items: fromLines(section.promptsText) }]
                          : []),
                      ],
                    })),
                    ...(fromLines(draft.keyTakeawaysText).length > 0 ||
                    fromLines(draft.practiceQuestionsText).length > 0
                      ? [
                          {
                            title: 'Özet ve Alıştırmalar',
                            meta: 'Pekiştirme',
                            blocks: [
                              ...(fromLines(draft.keyTakeawaysText).length > 0
                                ? [{ label: 'Temel Çıkarımlar', items: fromLines(draft.keyTakeawaysText) }]
                                : []),
                              ...(fromLines(draft.practiceQuestionsText).length > 0
                                ? [{ label: 'Alıştırma Soruları', items: fromLines(draft.practiceQuestionsText) }]
                                : []),
                            ],
                          },
                        ]
                      : []),
                  ]}
                />
              )}

              <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                <div className="sm:col-span-2">
                  <Input
                    id="edit-mat-title"
                    label="Materyal Başlığı"
                    value={draft.title}
                    onChange={(e) => setDraft({ ...draft, title: e.target.value })}
                  />
                </div>
                <div className="space-y-1.5">
                  <label className="block text-sm font-medium text-slate-700">Tür</label>
                  <select
                    value={draft.materialType}
                    onChange={(e) => setDraft({ ...draft, materialType: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                  >
                    {MATERIAL_OPTIONS.map((opt) => (
                      <option key={opt.value} value={opt.value}>
                        {opt.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              <div className="space-y-1.5">
                <label className="block text-sm font-medium text-slate-700">Genel Bakış</label>
                <textarea
                  rows={2}
                  value={draft.overview}
                  onChange={(e) => setDraft({ ...draft, overview: e.target.value })}
                  className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                />
              </div>

              <div className="space-y-4">
                <h3 className="text-sm font-bold text-slate-800">Bölümler</h3>
                {draft.sections.map((section, index) => (
                  <div key={index} className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                    <Input
                      id={`sec-heading-${index}`}
                      label={`Bölüm ${index + 1} Başlığı`}
                      value={section.heading}
                      onChange={(e) => updateSection(index, 'heading', e.target.value)}
                    />
                    <div>
                      <label className="mb-1 block text-xs font-semibold text-slate-600">İçerik</label>
                      <textarea
                        rows={4}
                        value={section.body}
                        onChange={(e) => updateSection(index, 'body', e.target.value)}
                        className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                      />
                    </div>
                    <div>
                      <label className="mb-1 block text-xs font-semibold text-slate-600">
                        Tartışma Soruları (Her satıra bir soru)
                      </label>
                      <textarea
                        rows={2}
                        value={section.promptsText}
                        onChange={(e) => updateSection(index, 'promptsText', e.target.value)}
                        className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 focus:border-indigo-500 focus:outline-none"
                      />
                    </div>
                  </div>
                ))}
              </div>

              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Temel Çıkarımlar (Her satıra bir madde)
                  </label>
                  <textarea
                    rows={4}
                    value={draft.keyTakeawaysText}
                    onChange={(e) => setDraft({ ...draft, keyTakeawaysText: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                  />
                </div>
                <div>
                  <label className="mb-1.5 block text-sm font-medium text-slate-700">
                    Alıştırma Soruları (Her satıra bir soru)
                  </label>
                  <textarea
                    rows={4}
                    value={draft.practiceQuestionsText}
                    onChange={(e) => setDraft({ ...draft, practiceQuestionsText: e.target.value })}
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
        contentTitle={selectedMaterial?.title || ''}
        loading={saving}
      />

      <ConfirmDialog
        isOpen={deleteConfirmOpen}
        onClose={() => setDeleteConfirmOpen(false)}
        onConfirm={handleDelete}
        title="Materyali Sil"
        message={`"${selectedMaterial?.title}" materyalini kalıcı olarak silmek istediğinize emin misiniz?`}
        confirmLabel="Sil"
        loading={saving}
      />
    </div>
  );
}

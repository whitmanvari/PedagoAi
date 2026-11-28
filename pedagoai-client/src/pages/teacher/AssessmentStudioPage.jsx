import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  CheckCircle2,
  ClipboardCheck,
  Info,
  Plus,
  Save,
  Send,
  Sparkles,
  Trash2,
  Users,
} from 'lucide-react';
import {
  approveTeacherQuiz,
  deleteTeacherQuiz,
  fetchTeacherQuizzes,
  generateAiQuiz,
  publishTeacherQuiz,
  updateTeacherQuiz,
} from '../../store/assessmentSlice';
import { fetchLessonPlans } from '../../store/studioSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ConfirmDialog from '../../components/common/ConfirmDialog';
import ContentStatusBadge from '../../features/studio/ContentStatusBadge';
import PublishContentModal from '../../features/studio/PublishContentModal';
import BloomDistributionBar from '../../features/assessment/BloomDistributionBar';
import {
  BLOOM_LEVELS,
  DIFFICULTY_OPTIONS,
  QUESTION_TYPE_OPTIONS,
} from '../../features/assessment/bloomMeta';

const toLines = (arr) => (Array.isArray(arr) ? arr.join('\n') : '');
const fromLines = (text) =>
  String(text || '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);

export default function AssessmentStudioPage() {
  const dispatch = useDispatch();
  const { quizzes, loadingList, generating, saving, error } = useSelector((state) => state.assessment);
  const { lessonPlans } = useSelector((state) => state.studio);

  const [form, setForm] = useState({
    lessonPlanId: '',
    subject: '',
    gradeLevel: '',
    topic: '',
    questionCount: 5,
    difficulty: 'Medium',
    questionTypes: ['MultipleChoice', 'ShortAnswer'],
    bloomLevels: ['Remember', 'Understand', 'Apply', 'Analyze'],
    additionalInstructions: '',
  });
  const [formError, setFormError] = useState(null);
  const [selectedId, setSelectedId] = useState(null);
  const [draft, setDraft] = useState(null);
  const [publishOpen, setPublishOpen] = useState(false);
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchTeacherQuizzes());
    dispatch(fetchLessonPlans());
  }, [dispatch]);

  useEffect(() => {
    if (!selectedId && quizzes.length > 0) {
      setSelectedId(quizzes[0].id);
    } else if (selectedId && !quizzes.some((q) => q.id === selectedId)) {
      setSelectedId(quizzes[0]?.id || null);
    }
  }, [quizzes, selectedId]);

  const selectedQuiz = quizzes.find((q) => q.id === selectedId) || null;

  useEffect(() => {
    if (!selectedQuiz) {
      setDraft(null);
      return;
    }
    setDraft({
      title: selectedQuiz.title || '',
      instructions: selectedQuiz.instructions || '',
      questions: (selectedQuiz.questions || []).map((q) => ({
        questionText: q.questionText || '',
        questionType: q.questionType || 'MultipleChoice',
        difficulty: q.difficulty || 'Medium',
        bloomLevel: q.bloomLevel || 'Understand',
        optionsText: toLines(q.options),
        correctAnswer: q.correctAnswer || '',
        points: q.points || 10,
        explanation: q.explanation || '',
      })),
    });
  }, [selectedQuiz]);

  const toggleMultiField = (field, value) => {
    setForm((prev) => {
      const current = prev[field];
      const exists = current.includes(value);
      if (exists && current.length === 1) return prev;
      return {
        ...prev,
        [field]: exists ? current.filter((v) => v !== value) : [...current, value],
      };
    });
  };

  const handleGenerate = async (event) => {
    event.preventDefault();
    if (!form.subject.trim() || !form.gradeLevel.trim() || !form.topic.trim()) {
      setFormError('Ders, sınıf düzeyi ve konu alanları zorunludur.');
      return;
    }
    setFormError(null);

    const result = await dispatch(
      generateAiQuiz({
        lessonPlanId: form.lessonPlanId || null,
        subject: form.subject,
        gradeLevel: form.gradeLevel,
        topic: form.topic,
        questionCount: Number(form.questionCount) || 5,
        difficulty: form.difficulty,
        questionTypes: form.questionTypes,
        bloomLevels: form.bloomLevels,
        additionalInstructions: form.additionalInstructions.trim() || null,
      })
    );

    if (generateAiQuiz.fulfilled.match(result)) {
      setSelectedId(result.payload.id);
      dispatch(addToast({ type: 'success', message: 'Bloom taksonomili quiz taslağı oluşturuldu.' }));
    } else {
      setFormError(result.payload?.message || 'Quiz üretilemedi.');
    }
  };

  const handleSave = async () => {
    if (!selectedQuiz || !draft) return;
    const payload = {
      title: draft.title.trim(),
      instructions: draft.instructions.trim() || null,
      questions: draft.questions.map((q) => ({
        questionText: q.questionText.trim(),
        questionType: q.questionType,
        difficulty: q.difficulty,
        bloomLevel: q.bloomLevel,
        options:
          q.questionType === 'ShortAnswer'
            ? []
            : q.questionType === 'TrueFalse'
              ? ['Doğru', 'Yanlış']
              : fromLines(q.optionsText),
        correctAnswer: q.correctAnswer.trim(),
        points: Number(q.points) || 10,
        explanation: q.explanation.trim() || null,
      })),
    };

    const result = await dispatch(updateTeacherQuiz({ quizId: selectedQuiz.id, payload }));
    if (updateTeacherQuiz.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Quiz değişiklikleri kaydedildi.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Quiz güncellenemedi.' }));
    }
  };

  const handleApprove = async () => {
    if (!selectedQuiz) return;
    const result = await dispatch(approveTeacherQuiz(selectedQuiz.id));
    if (approveTeacherQuiz.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Quiz onaylandı. Artık sınıfta yayınlayabilirsiniz.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Quiz onaylanamadı.' }));
    }
  };

  const handlePublish = async (classroomId) => {
    if (!selectedQuiz) return 'Seçili quiz bulunamadı.';
    const result = await dispatch(publishTeacherQuiz({ quizId: selectedQuiz.id, classroomId }));
    if (publishTeacherQuiz.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Quiz seçilen sınıfta yayınlandı.' }));
      setPublishOpen(false);
      return null;
    }
    return result.payload?.message || 'Quiz yayınlanamadı.';
  };

  const handleDelete = async () => {
    if (!selectedQuiz) return;
    const result = await dispatch(deleteTeacherQuiz(selectedQuiz.id));
    if (deleteTeacherQuiz.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Quiz silindi.' }));
      setDeleteConfirmOpen(false);
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Quiz silinemedi.' }));
    }
  };

  const updateQuestion = (index, field, value) => {
    setDraft((prev) => {
      if (!prev) return prev;
      const next = prev.questions.map((q, idx) => (idx === index ? { ...q, [field]: value } : q));
      return { ...prev, questions: next };
    });
  };

  const addEmptyQuestion = () => {
    setDraft((prev) => {
      if (!prev) return prev;
      return {
        ...prev,
        questions: [
          ...prev.questions,
          {
            questionText: '',
            questionType: 'MultipleChoice',
            difficulty: 'Medium',
            bloomLevel: 'Understand',
            optionsText: 'Seçenek A\nSeçenek B\nSeçenek C\nSeçenek D',
            correctAnswer: 'Seçenek A',
            points: 10,
            explanation: '',
          },
        ],
      };
    });
  };

  const removeQuestion = (index) => {
    setDraft((prev) => {
      if (!prev || prev.questions.length <= 1) return prev;
      return { ...prev, questions: prev.questions.filter((_, idx) => idx !== index) };
    });
  };

  const canEditQuestions = selectedQuiz && selectedQuiz.submissionCount === 0;

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">Ölçme & Değerlendirme</h1>
        <p className="mt-1 text-sm text-slate-600">
          6 seviyeli Bloom Taksonomisine göre quiz taslakları üretin, düzenleyip onaylayın, sınıflarda yayınlayın ve kavram yanılgılarını analiz edin.
        </p>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">AI Quiz Üretici</h2>
        <form onSubmit={handleGenerate} className="mt-4 space-y-5">
          {formError && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 md:grid-cols-4">
            <Input
              id="quiz-subject"
              label="Ders"
              placeholder="Örn. Fizik"
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
            <Input
              id="quiz-grade"
              label="Sınıf Düzeyi"
              placeholder="Örn. 10. Sınıf"
              value={form.gradeLevel}
              onChange={(e) => setForm({ ...form, gradeLevel: e.target.value })}
            />
            <Input
              id="quiz-topic"
              label="Konu"
              placeholder="Örn. Elektrik Akımı ve Ohm Yasası"
              value={form.topic}
              onChange={(e) => setForm({ ...form, topic: e.target.value })}
            />
            <div className="grid grid-cols-2 gap-3">
              <Input
                id="quiz-count"
                type="number"
                min={1}
                max={20}
                label="Soru Sayısı"
                value={form.questionCount}
                onChange={(e) => setForm({ ...form, questionCount: e.target.value })}
              />
              <div className="space-y-1.5">
                <label htmlFor="quiz-diff" className="block text-sm font-medium text-slate-700">
                  Zorluk
                </label>
                <select
                  id="quiz-diff"
                  value={form.difficulty}
                  onChange={(e) => setForm({ ...form, difficulty: e.target.value })}
                  className="block w-full rounded-lg border border-slate-300 bg-white px-2.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                >
                  {DIFFICULTY_OPTIONS.map((d) => (
                    <option key={d.value} value={d.value}>
                      {d.label}
                    </option>
                  ))}
                </select>
              </div>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
            <div className="space-y-2">
              <span className="block text-sm font-medium text-slate-700">
                Hedef Bloom Taksonomisi Düzeyleri
              </span>
              <div className="flex flex-wrap gap-2">
                {BLOOM_LEVELS.map((level) => {
                  const selected = form.bloomLevels.includes(level.value);
                  return (
                    <button
                      key={level.value}
                      type="button"
                      onClick={() => toggleMultiField('bloomLevels', level.value)}
                      className={`rounded-full px-3 py-1.5 text-xs font-semibold transition-all ${
                        selected
                          ? 'bg-indigo-600 text-white shadow-xs'
                          : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
                      }`}
                    >
                      {level.label}
                    </button>
                  );
                })}
              </div>
            </div>

            <div className="space-y-2">
              <span className="block text-sm font-medium text-slate-700">Soru Tipleri</span>
              <div className="flex flex-wrap gap-2">
                {QUESTION_TYPE_OPTIONS.map((type) => {
                  const selected = form.questionTypes.includes(type.value);
                  return (
                    <button
                      key={type.value}
                      type="button"
                      onClick={() => toggleMultiField('questionTypes', type.value)}
                      className={`rounded-full px-3 py-1.5 text-xs font-semibold transition-all ${
                        selected
                          ? 'bg-emerald-600 text-white shadow-xs'
                          : 'bg-slate-100 text-slate-600 hover:bg-slate-200'
                      }`}
                    >
                      {type.label}
                    </button>
                  );
                })}
              </div>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
            <div className="space-y-1.5">
              <label htmlFor="quiz-lp" className="block text-sm font-medium text-slate-700">
                Bağlı Ders Planı (Opsiyonel)
              </label>
              <select
                id="quiz-lp"
                value={form.lessonPlanId}
                onChange={(e) => setForm({ ...form, lessonPlanId: e.target.value })}
                className="block w-full rounded-lg border border-slate-300 bg-white px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
              >
                <option value="">Bağımsız quiz</option>
                {lessonPlans.map((lp) => (
                  <option key={lp.id} value={lp.id}>
                    {lp.title}
                  </option>
                ))}
              </select>
            </div>

            <Input
              id="quiz-notes"
              label="Ek Yönerge (Opsiyonel)"
              placeholder="Örn. Günlük hayat senaryolarına dayalı çeldiriciler içersin"
              value={form.additionalInstructions}
              onChange={(e) => setForm({ ...form, additionalInstructions: e.target.value })}
            />
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={generating}>
              <Sparkles className="h-4 w-4" />
              Yapay Zeka ile Quiz Üret
            </Button>
          </div>
        </form>
      </div>

      {loadingList ? (
        <LoadingSpinner message="Quizleriniz yükleniyor..." />
      ) : error && quizzes.length === 0 ? (
        <div className="rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          {error}
        </div>
      ) : quizzes.length === 0 ? (
        <EmptyState
          icon={ClipboardCheck}
          title="Henüz oluşturulmuş bir quiz yok"
          description="Yukarıdaki formu doldurarak seçtiğiniz Bloom taksonomisi düzeylerine uygun ilk quizinizi oluşturabilirsiniz."
        />
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="space-y-2.5 lg:col-span-4">
            <h3 className="text-sm font-bold text-slate-700">Quizlerim ({quizzes.length})</h3>
            {quizzes.map((quiz) => (
              <button
                key={quiz.id}
                type="button"
                onClick={() => setSelectedId(quiz.id)}
                className={`w-full rounded-2xl border p-4 text-left transition-all ${
                  quiz.id === selectedId
                    ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-100'
                    : 'border-slate-200 bg-white hover:border-slate-300'
                }`}
              >
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-semibold text-indigo-700">
                    {quiz.questionCount} soru &bull; {quiz.totalPoints} puan
                  </span>
                  <ContentStatusBadge status={quiz.status} />
                </div>
                <p className="mt-1.5 line-clamp-2 text-sm font-bold text-slate-900">{quiz.title}</p>
                <p className="mt-1.5 text-xs text-slate-500">
                  {quiz.subject} &bull; {quiz.gradeLevel}
                </p>
                <div className="mt-2 flex flex-wrap items-center justify-between gap-2 text-xs">
                  {quiz.classroomName ? (
                    <span className="font-medium text-emerald-700">{quiz.classroomName}</span>
                  ) : (
                    <span className="text-slate-400">Henüz yayınlanmadı</span>
                  )}
                  <span className="inline-flex items-center gap-1 font-semibold text-slate-600">
                    <Users className="h-3.5 w-3.5" />
                    {quiz.submissionCount} gönderim
                  </span>
                </div>
              </button>
            ))}
          </div>

          {selectedQuiz && draft && (
            <div className="space-y-5 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-8">
              <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-200 pb-4">
                <div>
                  <div className="flex flex-wrap items-center gap-2">
                    <ContentStatusBadge status={selectedQuiz.status} />
                    <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-semibold text-slate-700">
                      Toplam {selectedQuiz.totalPoints} Puan
                    </span>
                    {selectedQuiz.classroomName && (
                      <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                        {selectedQuiz.classroomName}
                      </span>
                    )}
                  </div>
                  <p className="mt-1.5 text-xs text-slate-500">
                    {selectedQuiz.subject} &bull; {selectedQuiz.gradeLevel} &bull; {selectedQuiz.topic}
                  </p>
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  {canEditQuestions && (
                    <Button variant="secondary" onClick={handleSave} loading={saving}>
                      <Save className="h-4 w-4" />
                      Kaydet
                    </Button>
                  )}
                  {selectedQuiz.status === 'Draft' && (
                    <Button variant="primary" onClick={handleApprove} loading={saving}>
                      <CheckCircle2 className="h-4 w-4" />
                      Onayla
                    </Button>
                  )}
                  <Button
                    variant="primary"
                    disabled={selectedQuiz.status === 'Draft' || saving}
                    title={
                      selectedQuiz.status === 'Draft'
                        ? 'Yayınlamadan önce quizi onaylamanız gerekir'
                        : 'Sınıfta yayınla'
                    }
                    onClick={() => setPublishOpen(true)}
                  >
                    <Send className="h-4 w-4" />
                    Sınıfta Yayınla
                  </Button>
                  {selectedQuiz.status === 'Published' && (
                    <Link
                      to={`/teacher/assessments/${selectedQuiz.id}/submissions`}
                      className="inline-flex items-center gap-2 rounded-lg border border-indigo-200 bg-indigo-50 px-3.5 py-2.5 text-sm font-semibold text-indigo-700 transition-colors hover:bg-indigo-100"
                    >
                      <Users className="h-4 w-4" />
                      Gönderimler ({selectedQuiz.submissionCount})
                    </Link>
                  )}
                  {canEditQuestions && (
                    <Button
                      variant="ghost"
                      onClick={() => setDeleteConfirmOpen(true)}
                      className="text-rose-600 hover:bg-rose-50 hover:text-rose-700"
                    >
                      <Trash2 className="h-4 w-4" />
                    </Button>
                  )}
                </div>
              </div>

              {selectedQuiz.isFallback && (
                <div className="flex items-start gap-2.5 rounded-xl border border-sky-200 bg-sky-50 px-4 py-3 text-xs text-sky-900">
                  <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
                  <span>API anahtarı tanımlı olmadığı için geliştirme örnek quizi oluşturuldu.</span>
                </div>
              )}

              {selectedQuiz.status === 'Draft' && (
                <div className="rounded-xl border border-amber-200 bg-amber-50 px-4 py-2.5 text-xs font-medium text-amber-800">
                  Bu quiz taslak aşamasındadır. Soruları gözden geçirip <strong>Onayla</strong> butonuna
                  bastıktan sonra istediğiniz sınıfta yayınlayabilirsiniz.
                </div>
              )}

              {selectedQuiz.submissionCount > 0 && (
                <div className="rounded-xl border border-slate-200 bg-slate-50 px-4 py-2.5 text-xs font-medium text-slate-600">
                  Bu quize öğrenci gönderimi yapıldığı için sorular kilitlenmiştir. Gönderimleri ve
                  kavram yanılgısı analizlerini incelemek için <strong>Gönderimler</strong> butonunu kullanın.
                </div>
              )}

              <BloomDistributionBar bloomSummary={selectedQuiz.bloomSummary} />

              <div className="space-y-4">
                <Input
                  id="edit-quiz-title"
                  label="Quiz Başlığı"
                  disabled={!canEditQuestions}
                  value={draft.title}
                  onChange={(e) => setDraft({ ...draft, title: e.target.value })}
                />
                <div className="space-y-1.5">
                  <label className="block text-sm font-medium text-slate-700">Yönerge</label>
                  <textarea
                    rows={2}
                    disabled={!canEditQuestions}
                    value={draft.instructions}
                    onChange={(e) => setDraft({ ...draft, instructions: e.target.value })}
                    className="block w-full rounded-lg border border-slate-300 px-3.5 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none disabled:bg-slate-50"
                  />
                </div>
              </div>

              <div className="space-y-4">
                <div className="flex items-center justify-between">
                  <h3 className="text-sm font-bold text-slate-800">
                    Sorular ({draft.questions.length})
                  </h3>
                  {canEditQuestions && (
                    <Button variant="secondary" onClick={addEmptyQuestion}>
                      <Plus className="h-4 w-4" />
                      Soru Ekle
                    </Button>
                  )}
                </div>

                {draft.questions.map((q, idx) => (
                  <div key={idx} className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/70 p-4">
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <span className="text-xs font-bold text-indigo-700">Soru {idx + 1}</span>
                      {canEditQuestions && draft.questions.length > 1 && (
                        <button
                          type="button"
                          onClick={() => removeQuestion(idx)}
                          className="text-xs font-semibold text-rose-600 hover:text-rose-700"
                        >
                          Soruyu Kaldır
                        </button>
                      )}
                    </div>

                    <textarea
                      rows={2}
                      disabled={!canEditQuestions}
                      placeholder="Soru metni..."
                      value={q.questionText}
                      onChange={(e) => updateQuestion(idx, 'questionText', e.target.value)}
                      className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none disabled:bg-slate-100"
                    />

                    <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
                      <select
                        disabled={!canEditQuestions}
                        value={q.questionType}
                        onChange={(e) => updateQuestion(idx, 'questionType', e.target.value)}
                        className="rounded-lg border border-slate-300 bg-white px-2.5 py-2 text-xs font-medium text-slate-800 disabled:bg-slate-100"
                      >
                        {QUESTION_TYPE_OPTIONS.map((t) => (
                          <option key={t.value} value={t.value}>
                            {t.label}
                          </option>
                        ))}
                      </select>

                      <select
                        disabled={!canEditQuestions}
                        value={q.bloomLevel}
                        onChange={(e) => updateQuestion(idx, 'bloomLevel', e.target.value)}
                        className="rounded-lg border border-slate-300 bg-white px-2.5 py-2 text-xs font-medium text-slate-800 disabled:bg-slate-100"
                      >
                        {BLOOM_LEVELS.map((b) => (
                          <option key={b.value} value={b.value}>
                            Bloom: {b.label}
                          </option>
                        ))}
                      </select>

                      <select
                        disabled={!canEditQuestions}
                        value={q.difficulty}
                        onChange={(e) => updateQuestion(idx, 'difficulty', e.target.value)}
                        className="rounded-lg border border-slate-300 bg-white px-2.5 py-2 text-xs font-medium text-slate-800 disabled:bg-slate-100"
                      >
                        {DIFFICULTY_OPTIONS.map((d) => (
                          <option key={d.value} value={d.value}>
                            Zorluk: {d.label}
                          </option>
                        ))}
                      </select>

                      <input
                        type="number"
                        min={1}
                        max={100}
                        disabled={!canEditQuestions}
                        value={q.points}
                        onChange={(e) => updateQuestion(idx, 'points', e.target.value)}
                        className="rounded-lg border border-slate-300 bg-white px-2.5 py-2 text-xs font-semibold text-slate-800 disabled:bg-slate-100"
                        title="Puan"
                      />
                    </div>

                    {q.questionType === 'MultipleChoice' && (
                      <div>
                        <label className="mb-1 block text-xs font-semibold text-slate-600">
                          Seçenekler (Her satıra bir seçenek)
                        </label>
                        <textarea
                          rows={4}
                          disabled={!canEditQuestions}
                          value={q.optionsText}
                          onChange={(e) => updateQuestion(idx, 'optionsText', e.target.value)}
                          className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 disabled:bg-slate-100"
                        />
                      </div>
                    )}

                    <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                      <div>
                        <label className="mb-1 block text-xs font-semibold text-slate-600">
                          {q.questionType === 'ShortAnswer' ? 'Beklenen Örnek Yanıt' : 'Doğru Cevap'}
                        </label>
                        <input
                          type="text"
                          disabled={!canEditQuestions}
                          value={q.correctAnswer}
                          onChange={(e) => updateQuestion(idx, 'correctAnswer', e.target.value)}
                          className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 disabled:bg-slate-100"
                        />
                      </div>
                      <div>
                        <label className="mb-1 block text-xs font-semibold text-slate-600">
                          Çözüm Açıklaması
                        </label>
                        <input
                          type="text"
                          disabled={!canEditQuestions}
                          value={q.explanation}
                          onChange={(e) => updateQuestion(idx, 'explanation', e.target.value)}
                          className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs text-slate-900 disabled:bg-slate-100"
                        />
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>
      )}

      <PublishContentModal
        isOpen={publishOpen}
        onClose={() => setPublishOpen(false)}
        onPublish={handlePublish}
        contentTitle={selectedQuiz?.title || ''}
        loading={saving}
      />

      <ConfirmDialog
        isOpen={deleteConfirmOpen}
        onClose={() => setDeleteConfirmOpen(false)}
        onConfirm={handleDelete}
        title="Quizi Sil"
        message={`"${selectedQuiz?.title}" quizini kalıcı olarak silmek istediğinize emin misiniz?`}
        confirmLabel="Sil"
        loading={saving}
      />
    </div>
  );
}

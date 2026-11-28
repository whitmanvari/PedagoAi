import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  Brain,
  CheckCircle2,
  Clock,
  RefreshCw,
  Users,
  XCircle,
} from 'lucide-react';
import {
  approveMisconceptionFeedback,
  fetchQuizSubmissions,
  reviewStudentSubmission,
  runMisconceptionAnalysis,
} from '../../store/assessmentSlice';
import { assessmentService } from '../../services/assessmentService';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import MisconceptionAnalysisPanel from '../../features/assessment/MisconceptionAnalysisPanel';
import {
  BLOOM_MAP,
  QUESTION_TYPE_MAP,
  SUBMISSION_STATUS_MAP,
} from '../../features/assessment/bloomMeta';

export default function QuizSubmissionsPage() {
  const { quizId } = useParams();
  const dispatch = useDispatch();
  const { submissions, submissionsLoading, submissionsError, analyzing, saving } = useSelector(
    (state) => state.assessment
  );

  const [quizInfo, setQuizInfo] = useState(null);
  const [selectedSubmissionId, setSelectedSubmissionId] = useState(null);
  const [answerGrades, setAnswerGrades] = useState({});
  const [overallFeedback, setOverallFeedback] = useState('');

  useEffect(() => {
    if (!quizId) return;
    dispatch(fetchQuizSubmissions(quizId));
    assessmentService
      .getQuizDetail(quizId)
      .then((res) => {
        if (res?.success && res?.data) setQuizInfo(res.data);
      })
      .catch(() => {});
  }, [dispatch, quizId]);

  useEffect(() => {
    if (!selectedSubmissionId && submissions.length > 0) {
      setSelectedSubmissionId(submissions[0].id);
    }
  }, [submissions, selectedSubmissionId]);

  const selectedSubmission = submissions.find((s) => s.id === selectedSubmissionId) || null;

  useEffect(() => {
    if (!selectedSubmission) return;
    const initialGrades = {};
    for (const ans of selectedSubmission.answers || []) {
      initialGrades[ans.id] = {
        teacherFinalPoints: ans.teacherFinalPoints ?? ans.awardedPoints ?? 0,
        teacherFeedback: ans.teacherFeedback || '',
      };
    }
    setAnswerGrades(initialGrades);
    setOverallFeedback(selectedSubmission.teacherFeedback || '');
  }, [selectedSubmission]);

  const handleReviewApprove = async () => {
    if (!selectedSubmission) return;
    const answerReviews = (selectedSubmission.answers || []).map((ans) => ({
      studentAnswerId: ans.id,
      teacherFinalPoints: Number(answerGrades[ans.id]?.teacherFinalPoints ?? ans.awardedPoints ?? 0),
      teacherFeedback: answerGrades[ans.id]?.teacherFeedback?.trim() || null,
    }));

    const result = await dispatch(
      reviewStudentSubmission({
        submissionId: selectedSubmission.id,
        payload: {
          answerReviews,
          overallTeacherFeedback: overallFeedback.trim() || null,
        },
      })
    );

    if (reviewStudentSubmission.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Değerlendirme onaylandı ve kaydedildi.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Değerlendirme onaylanamadı.' }));
    }
  };

  const handleRunMisconception = async () => {
    if (!selectedSubmission) return;
    const result = await dispatch(runMisconceptionAnalysis(selectedSubmission.id));
    if (runMisconceptionAnalysis.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'AI kavram yanılgısı analizi tamamlandı.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Analiz üretilemedi.' }));
    }
  };

  const handleApproveMisconception = async (analysisId) => {
    const result = await dispatch(approveMisconceptionFeedback(analysisId));
    if (approveMisconceptionFeedback.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Kavram yanılgısı geri bildirimi öğrenciyle paylaşıldı.' }));
    } else {
      dispatch(addToast({ type: 'error', message: result.payload?.message || 'Paylaşılamadı.' }));
    }
  };

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <Link
            to="/teacher/assessments"
            className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
          >
            <ArrowLeft className="h-4 w-4" />
            Ölçme & Değerlendirme Paneline Dön
          </Link>
          <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
            {quizInfo?.title || 'Quiz Gönderimleri'}
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            Öğrenci yanıtlarını inceleyin, açık uçlu soruları puanlayıp onaylayın ve AI kavram yanılgısı analizi çalıştırın.
          </p>
        </div>

        <Button variant="secondary" onClick={() => dispatch(fetchQuizSubmissions(quizId))}>
          <RefreshCw className="h-4 w-4" />
          Yenile
        </Button>
      </div>

      {submissionsLoading ? (
        <LoadingSpinner message="Öğrenci gönderimleri yükleniyor..." />
      ) : submissionsError ? (
        <div className="flex items-center gap-3 rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          <AlertCircle className="h-5 w-5 shrink-0 text-rose-600" />
          <span>{submissionsError}</span>
        </div>
      ) : submissions.length === 0 ? (
        <EmptyState
          icon={Users}
          title="Henüz öğrenci gönderimi yok"
          description="Sınıftaki öğrenciler bu quizi çözüp gönderdiğinde yanıtları burada görünecektir."
        />
      ) : (
        <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
          <div className="space-y-2.5 lg:col-span-4">
            <h2 className="text-sm font-bold text-slate-700">Gönderimler ({submissions.length})</h2>
            {submissions.map((sub) => {
              const st = SUBMISSION_STATUS_MAP[sub.status] || { label: sub.status, pill: 'bg-slate-100 text-slate-700' };
              const shownScore = sub.finalScore ?? sub.autoScore;
              return (
                <button
                  key={sub.id}
                  type="button"
                  onClick={() => setSelectedSubmissionId(sub.id)}
                  className={`w-full rounded-2xl border p-4 text-left transition-all ${
                    sub.id === selectedSubmissionId
                      ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-100'
                      : 'border-slate-200 bg-white hover:border-slate-300'
                  }`}
                >
                  <div className="flex items-center justify-between gap-2">
                    <span className="text-sm font-bold text-slate-900">{sub.studentName}</span>
                    <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${st.pill}`}>
                      {st.label}
                    </span>
                  </div>
                  <p className="mt-1 text-xs text-slate-500">{sub.studentEmail}</p>
                  <div className="mt-2.5 flex items-center justify-between text-xs">
                    <span className="font-bold text-indigo-700">
                      Puan: {shownScore} / {sub.maxScore}
                    </span>
                    {sub.latestMisconceptionAnalysis && (
                      <span className="inline-flex items-center gap-1 font-semibold text-purple-700">
                        <Brain className="h-3.5 w-3.5" />
                        Analiz Hazır
                      </span>
                    )}
                  </div>
                </button>
              );
            })}
          </div>

          {selectedSubmission && (
            <div className="space-y-6 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:col-span-8">
              <div className="flex flex-wrap items-start justify-between gap-4 border-b border-slate-200 pb-4">
                <div>
                  <h2 className="text-lg font-bold text-slate-900">{selectedSubmission.studentName}</h2>
                  <p className="text-xs text-slate-500">
                    {selectedSubmission.studentEmail} &bull; Gönderim:{' '}
                    {new Date(selectedSubmission.submittedAt).toLocaleString('tr-TR')}
                  </p>
                  <div className="mt-2 flex flex-wrap items-center gap-3 text-xs">
                    <span className="rounded-full bg-slate-100 px-3 py-1 font-semibold text-slate-700">
                      Otomatik Puan: {selectedSubmission.autoScore} / {selectedSubmission.maxScore}
                    </span>
                    <span className="rounded-full bg-indigo-50 px-3 py-1 font-bold text-indigo-700">
                      Nihai Puan: {selectedSubmission.finalScore ?? 'Onay Bekliyor'} / {selectedSubmission.maxScore}
                    </span>
                  </div>
                </div>

                <div className="flex flex-wrap items-center gap-2">
                  <Button variant="secondary" onClick={handleRunMisconception} loading={analyzing}>
                    <Brain className="h-4 w-4" />
                    AI Kavram Yanılgısı Analizi
                  </Button>
                  <Button variant="primary" onClick={handleReviewApprove} loading={saving}>
                    <CheckCircle2 className="h-4 w-4" />
                    Değerlendirmeyi Onayla
                  </Button>
                </div>
              </div>

              {selectedSubmission.latestMisconceptionAnalysis && (
                <MisconceptionAnalysisPanel
                  analysisRecord={selectedSubmission.latestMisconceptionAnalysis}
                  isTeacher
                  onApproveForStudent={handleApproveMisconception}
                  approving={saving}
                />
              )}

              <div className="space-y-4">
                <h3 className="text-sm font-bold text-slate-800">Soru Bazlı Yanıtlar</h3>
                {selectedSubmission.answers.map((ans) => {
                  const bloom = BLOOM_MAP[ans.bloomLevel];
                  const currentGrade = answerGrades[ans.id] || {
                    teacherFinalPoints: ans.teacherFinalPoints ?? ans.awardedPoints ?? 0,
                    teacherFeedback: ans.teacherFeedback || '',
                  };

                  return (
                    <div
                      key={ans.id}
                      className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/60 p-4"
                    >
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <div className="flex flex-wrap items-center gap-2">
                          <span className="text-xs font-bold text-slate-700">Soru {ans.orderIndex}</span>
                          <span className="rounded-full bg-white px-2.5 py-0.5 text-[11px] font-medium text-slate-600 ring-1 ring-slate-200">
                            {QUESTION_TYPE_MAP[ans.questionType] || ans.questionType}
                          </span>
                          {bloom && (
                            <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${bloom.pill}`}>
                              {bloom.label}
                            </span>
                          )}
                        </div>

                        <div className="flex items-center gap-1.5 text-xs font-semibold">
                          {ans.isCorrect === true && (
                            <span className="inline-flex items-center gap-1 text-emerald-700">
                              <CheckCircle2 className="h-4 w-4" /> Doğru
                            </span>
                          )}
                          {ans.isCorrect === false && (
                            <span className="inline-flex items-center gap-1 text-rose-700">
                              <XCircle className="h-4 w-4" /> Yanlış
                            </span>
                          )}
                          {ans.isCorrect === null && (
                            <span className="inline-flex items-center gap-1 text-amber-700">
                              <Clock className="h-4 w-4" /> Öğretmen Değerlendirmesi
                            </span>
                          )}
                        </div>
                      </div>

                      <p className="text-sm font-semibold text-slate-900">{ans.questionText}</p>

                      <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                        <div className="rounded-lg border border-slate-200 bg-white p-3">
                          <p className="text-[11px] font-semibold uppercase text-slate-400">
                            Öğrenci Yanıtı
                          </p>
                          <p className="mt-1 text-sm text-slate-800">
                            {ans.studentAnswer || <span className="italic text-slate-400">(Boş bırakıldı)</span>}
                          </p>
                        </div>
                        <div className="rounded-lg border border-emerald-100 bg-emerald-50/50 p-3">
                          <p className="text-[11px] font-semibold uppercase text-emerald-700">
                            Doğru / Beklenen Yanıt
                          </p>
                          <p className="mt-1 text-sm text-emerald-950">{ans.correctAnswer}</p>
                        </div>
                      </div>

                      <div className="grid grid-cols-1 gap-3 sm:grid-cols-4">
                        <div>
                          <label className="mb-1 block text-xs font-semibold text-slate-600">
                            Puan (Maks. {ans.maxPoints})
                          </label>
                          <input
                            type="number"
                            min={0}
                            max={ans.maxPoints}
                            step="0.5"
                            value={currentGrade.teacherFinalPoints}
                            onChange={(e) =>
                              setAnswerGrades((prev) => ({
                                ...prev,
                                [ans.id]: { ...currentGrade, teacherFinalPoints: e.target.value },
                              }))
                            }
                            className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm font-semibold text-slate-900"
                          />
                        </div>
                        <div className="sm:col-span-3">
                          <label className="mb-1 block text-xs font-semibold text-slate-600">
                            Soru Geri Bildirimi (Opsiyonel)
                          </label>
                          <input
                            type="text"
                            placeholder="Öğrenciye kısa açıklama..."
                            value={currentGrade.teacherFeedback}
                            onChange={(e) =>
                              setAnswerGrades((prev) => ({
                                ...prev,
                                [ans.id]: { ...currentGrade, teacherFeedback: e.target.value },
                              }))
                            }
                            className="block w-full rounded-lg border border-slate-300 bg-white px-3 py-1.5 text-sm text-slate-900"
                          />
                        </div>
                      </div>
                    </div>
                  );
                })}
              </div>

              <div className="space-y-1.5 border-t border-slate-200 pt-4">
                <label className="block text-sm font-medium text-slate-700">
                  Genel Öğretmen Geri Bildirimi
                </label>
                <textarea
                  rows={3}
                  placeholder="Öğrencinin genel performansına yönelik değerlendirme notunuz..."
                  value={overallFeedback}
                  onChange={(e) => setOverallFeedback(e.target.value)}
                  className="block w-full rounded-lg border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none"
                />
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

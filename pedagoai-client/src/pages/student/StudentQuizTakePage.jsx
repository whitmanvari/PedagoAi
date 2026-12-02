import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  Award,
  CheckCircle2,
  Clock,
  Send,
  XCircle,
} from 'lucide-react';
import { assessmentService } from '../../services/assessmentService';
import { fetchMyGamificationProfile } from '../../store/gamificationSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import MisconceptionAnalysisPanel from '../../features/assessment/MisconceptionAnalysisPanel';
import {
  BLOOM_MAP,
  DIFFICULTY_MAP,
  QUESTION_TYPE_MAP,
  SUBMISSION_STATUS_MAP,
} from '../../features/assessment/bloomMeta';

export default function StudentQuizTakePage() {
  const { quizId } = useParams();
  const dispatch = useDispatch();

  const [quiz, setQuiz] = useState(null);
  const [submission, setSubmission] = useState(null);
  const [answers, setAnswers] = useState({});
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    if (!quizId) return;
    let active = true;

    const loadData = async () => {
      setLoading(true);
      setError(null);
      try {
        const quizRes = await assessmentService.getQuizDetail(quizId);
        if (!active) return;
        if (!quizRes?.success || !quizRes?.data) {
          setError(quizRes?.message || 'Quiz yüklenemedi.');
          return;
        }
        setQuiz(quizRes.data);

        if (quizRes.data.hasCurrentStudentSubmitted) {
          const subRes = await assessmentService.getMySubmission(quizId);
          if (active && subRes?.success && subRes?.data) {
            setSubmission(subRes.data);
            if (subRes.data.latestMisconceptionAnalysis) {
              dispatch(
                fetchMyGamificationProfile({
                  triggerCelebration: true,
                  contextLabel: 'Kavram Yanılgısı Geri Bildirimi İncelendi!',
                })
              );
            }
          }
        }
      } catch (err) {
        if (active) {
          setError(err?.response?.data?.message || 'Quiz bilgileri alınırken bir hata oluştu.');
        }
      } finally {
        if (active) setLoading(false);
      }
    };

    loadData();
    return () => {
      active = false;
    };
  }, [quizId, dispatch]);

  const handleAnswerChange = (questionId, value) => {
    setAnswers((prev) => ({ ...prev, [questionId]: value }));
  };

  const handleSubmitQuiz = async (event) => {
    event.preventDefault();
    if (!quiz) return;

    setSubmitting(true);
    try {
      const payloadAnswers = (quiz.questions || []).map((q) => ({
        questionId: q.id,
        answerText: answers[q.id] || '',
      }));

      const res = await assessmentService.submitQuiz(quiz.id, payloadAnswers);
      if (res?.success && res?.data) {
        setSubmission(res.data);
        dispatch(addToast({ type: 'success', message: 'Quiz yanıtların gönderildi!' }));
        dispatch(
          fetchMyGamificationProfile({
            triggerCelebration: true,
            contextLabel: 'Quiz Tamamlandı!',
          })
        );
      } else {
        dispatch(addToast({ type: 'error', message: res?.message || 'Quiz gönderilemedi.' }));
      }
    } catch (err) {
      dispatch(
        addToast({
          type: 'error',
          message: err?.response?.data?.message || 'Quiz gönderilirken bir hata oluştu.',
        })
      );
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return <LoadingSpinner message="Quiz yükleniyor..." />;
  }

  if (error || !quiz) {
    return (
      <div className="space-y-4">
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
        <div className="flex items-start gap-3 rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
          <span>{error || 'Quiz bulunamadı.'}</span>
        </div>
      </div>
    );
  }

  const backToClassroom = quiz.classroomId ? `/student/classrooms/${quiz.classroomId}` : '/student/classrooms';

  if (submission) {
    const statusInfo = SUBMISSION_STATUS_MAP[submission.status] || {
      label: submission.status,
      pill: 'bg-slate-100 text-slate-700',
    };
    const displayScore = submission.finalScore ?? submission.autoScore;
    const percentage =
      submission.maxScore > 0 ? Math.round((displayScore / submission.maxScore) * 100) : 0;

    return (
      <div className="mx-auto max-w-4xl space-y-6">
        <Link
          to={backToClassroom}
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıfa Dön
        </Link>

        <div className="rounded-2xl border border-indigo-100 bg-gradient-to-r from-indigo-600 to-indigo-700 p-6 text-white shadow-sm">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div>
              <span className="inline-flex rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
                {statusInfo.label}
              </span>
              <h1 className="mt-2.5 text-2xl font-bold">{quiz.title}</h1>
              <p className="mt-1 text-sm text-indigo-100">
                {quiz.subject} &bull; {quiz.topic}
              </p>
            </div>

            <div className="rounded-2xl bg-white/15 px-5 py-3 text-center backdrop-blur-xs">
              <div className="flex items-center justify-center gap-1.5 text-xs font-semibold text-indigo-100">
                <Award className="h-4 w-4" />
                {submission.finalScore !== null ? 'Nihai Puanın' : 'Otomatik Puanın'}
              </div>
              <p className="mt-1 text-3xl font-bold">
                {displayScore} <span className="text-base font-medium text-indigo-200">/ {submission.maxScore}</span>
              </p>
              <p className="text-xs text-indigo-100">%{percentage}</p>
            </div>
          </div>

          {submission.status === 'PendingTeacherReview' && (
            <p className="mt-4 rounded-xl bg-white/10 px-4 py-2.5 text-xs text-indigo-50">
              Çoktan seçmeli ve doğru/yanlış soruların anında puanlandı. Açık uçlu soruların öğretmenin
              onayladığında nihai puanına eklenecektir.
            </p>
          )}
        </div>

        {submission.teacherFeedback && (
          <div className="rounded-2xl border border-indigo-200 bg-indigo-50/70 p-5">
            <p className="text-xs font-bold uppercase tracking-wide text-indigo-700">
              Öğretmen Geri Bildirimi
            </p>
            <p className="mt-1.5 text-sm leading-relaxed text-slate-800">{submission.teacherFeedback}</p>
          </div>
        )}

        {submission.latestMisconceptionAnalysis && (
          <MisconceptionAnalysisPanel
            analysisRecord={submission.latestMisconceptionAnalysis}
            isTeacher={false}
          />
        )}

        <div className="space-y-4">
          <h2 className="text-base font-bold text-slate-900">Soru Bazlı Sonuçların</h2>
          {submission.answers.map((ans) => {
            const bloom = BLOOM_MAP[ans.bloomLevel];
            const pointsEarned = ans.teacherFinalPoints ?? ans.awardedPoints;

            return (
              <div
                key={ans.id}
                className="space-y-3 rounded-2xl border border-slate-200 bg-white p-5 shadow-xs"
              >
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="text-xs font-bold text-slate-600">Soru {ans.orderIndex}</span>
                    {bloom && (
                      <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${bloom.pill}`}>
                        {bloom.label}
                      </span>
                    )}
                    <span className="text-xs font-semibold text-slate-500">
                      {pointsEarned} / {ans.maxPoints} puan
                    </span>
                  </div>

                  {ans.isCorrect === true && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                      <CheckCircle2 className="h-3.5 w-3.5" /> Doğru
                    </span>
                  )}
                  {ans.isCorrect === false && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-rose-50 px-2.5 py-0.5 text-xs font-semibold text-rose-700">
                      <XCircle className="h-3.5 w-3.5" /> Yanlış
                    </span>
                  )}
                  {ans.isCorrect === null && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-semibold text-amber-800">
                      <Clock className="h-3.5 w-3.5" /> İnceleniyor
                    </span>
                  )}
                </div>

                <p className="text-sm font-semibold text-slate-900">{ans.questionText}</p>

                <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                  <div className="rounded-xl bg-slate-50 p-3">
                    <p className="text-[11px] font-semibold uppercase text-slate-400">Senin Yanıtın</p>
                    <p className="mt-1 text-sm text-slate-800">
                      {ans.studentAnswer || <span className="italic text-slate-400">(Boş bırakıldı)</span>}
                    </p>
                  </div>
                  <div className="rounded-xl bg-emerald-50/70 p-3">
                    <p className="text-[11px] font-semibold uppercase text-emerald-700">Doğru Cevap</p>
                    <p className="mt-1 text-sm text-emerald-950">{ans.correctAnswer}</p>
                  </div>
                </div>

                {ans.explanation && (
                  <p className="text-xs leading-relaxed text-slate-600">
                    <strong className="text-slate-800">Açıklama:</strong> {ans.explanation}
                  </p>
                )}

                {ans.teacherFeedback && (
                  <p className="rounded-lg bg-indigo-50 px-3 py-2 text-xs text-indigo-900">
                    <strong>Öğretmen Notu:</strong> {ans.teacherFeedback}
                  </p>
                )}
              </div>
            );
          })}
        </div>
      </div>
    );
  }

  const answeredCount = Object.values(answers).filter((v) => String(v || '').trim().length > 0).length;

  return (
    <div className="mx-auto max-w-4xl space-y-6">
      <Link
        to={backToClassroom}
        className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
      >
        <ArrowLeft className="h-4 w-4" />
        Sınıfa Dön
      </Link>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
              {quiz.subject} &bull; {quiz.gradeLevel}
            </span>
            <h1 className="mt-2 text-2xl font-bold text-slate-900">{quiz.title}</h1>
          </div>
          <div className="text-right text-xs font-semibold text-slate-600">
            <p>{quiz.questions.length} Soru</p>
            <p className="text-indigo-700">Toplam {quiz.totalPoints} Puan</p>
          </div>
        </div>
        {quiz.instructions && (
          <p className="mt-3 rounded-xl bg-slate-50 px-4 py-3 text-sm text-slate-600">
            {quiz.instructions}
          </p>
        )}
      </div>

      <form onSubmit={handleSubmitQuiz} className="space-y-5">
        {quiz.questions.map((q) => {
          const bloom = BLOOM_MAP[q.bloomLevel];
          const diff = DIFFICULTY_MAP[q.difficulty];
          const selectedValue = answers[q.id] || '';

          return (
            <div key={q.id} className="space-y-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-xs">
              <div className="flex flex-wrap items-center justify-between gap-2">
                <div className="flex flex-wrap items-center gap-2">
                  <span className="text-xs font-bold text-indigo-700">Soru {q.orderIndex}</span>
                  <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-[11px] font-medium text-slate-600">
                    {QUESTION_TYPE_MAP[q.questionType] || q.questionType}
                  </span>
                  {bloom && (
                    <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${bloom.pill}`}>
                      {bloom.label}
                    </span>
                  )}
                  {diff && (
                    <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${diff.pill}`}>
                      {diff.label}
                    </span>
                  )}
                </div>
                <span className="text-xs font-bold text-slate-500">{q.points} puan</span>
              </div>

              <p className="text-base font-semibold text-slate-900">{q.questionText}</p>

              {q.questionType === 'ShortAnswer' ? (
                <textarea
                  rows={4}
                  placeholder="Yanıtını buraya yaz..."
                  value={selectedValue}
                  onChange={(e) => handleAnswerChange(q.id, e.target.value)}
                  className="block w-full rounded-xl border border-slate-300 px-4 py-3 text-sm text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                />
              ) : (
                <div className="space-y-2.5">
                  {(q.options || []).map((option, optIdx) => {
                    const isChecked = selectedValue === option;
                    return (
                      <label
                        key={optIdx}
                        className={`flex cursor-pointer items-center gap-3 rounded-xl border p-3.5 text-sm transition-all ${
                          isChecked
                            ? 'border-indigo-600 bg-indigo-50/70 font-semibold text-indigo-950 ring-2 ring-indigo-100'
                            : 'border-slate-200 bg-white text-slate-700 hover:border-slate-300 hover:bg-slate-50'
                        }`}
                      >
                        <input
                          type="radio"
                          name={`question-${q.id}`}
                          checked={isChecked}
                          onChange={() => handleAnswerChange(q.id, option)}
                          className="h-4 w-4 text-indigo-600 focus:ring-indigo-500"
                        />
                        <span>{option}</span>
                      </label>
                    );
                  })}
                </div>
              )}
            </div>
          );
        })}

        <div className="flex flex-wrap items-center justify-between gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-600">
            Yanıtlanan soru:{' '}
            <strong className="text-slate-900">
              {answeredCount} / {quiz.questions.length}
            </strong>
          </p>
          <Button type="submit" loading={submitting}>
            <Send className="h-4 w-4" />
            Quizi Gönder ve Puanla
          </Button>
        </div>
      </form>
    </div>
  );
}

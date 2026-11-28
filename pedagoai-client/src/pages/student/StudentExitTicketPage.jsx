import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  CheckCircle2,
  MessageSquareHeart,
  Send,
} from 'lucide-react';
import { analyticsService } from '../../services/analyticsService';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';

const CONFIDENCE_OPTIONS = [
  { value: 1, label: '1', desc: 'Hiç anlamadım' },
  { value: 2, label: '2', desc: 'Zorlandım' },
  { value: 3, label: '3', desc: 'Kısmen anladım' },
  { value: 4, label: '4', desc: 'İyi anladım' },
  { value: 5, label: '5', desc: 'Tamamen hakimim' },
];

export default function StudentExitTicketPage() {
  const { exitTicketId } = useParams();
  const dispatch = useDispatch();

  const [ticket, setTicket] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [answers, setAnswers] = useState([]);
  const [confidenceRating, setConfidenceRating] = useState(4);
  const [submitting, setSubmitting] = useState(false);

  const loadTicket = async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await analyticsService.getExitTicketDetail(exitTicketId);
      const data = res.data;
      setTicket(data);
      setAnswers((data.prompts || []).map((_, idx) => ({ promptIndex: idx, answerText: '' })));
    } catch (err) {
      setError(err?.response?.data?.message || 'Exit Ticket yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (exitTicketId) {
      loadTicket();
    }
  }, [exitTicketId]);

  const handleAnswerChange = (index, value) => {
    setAnswers((prev) =>
      prev.map((item) => (item.promptIndex === index ? { ...item, answerText: value } : item))
    );
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    if (answers.some((a) => !a.answerText.trim())) {
      dispatch(addToast({ type: 'error', message: 'Lütfen tüm soruları kısaca yanıtla.' }));
      return;
    }

    setSubmitting(true);
    try {
      await analyticsService.submitExitTicketResponse(exitTicketId, {
        responses: answers.map((a) => ({
          promptIndex: a.promptIndex,
          answerText: a.answerText.trim(),
        })),
        confidenceRating,
      });
      dispatch(addToast({ type: 'success', message: 'Exit Ticket yanıtın kaydedildi.' }));
      await loadTicket();
    } catch (err) {
      dispatch(
        addToast({
          type: 'error',
          message: err?.response?.data?.message || 'Yanıt gönderilemedi.',
        })
      );
    } finally {
      setSubmitting(false);
    }
  };

  if (loading) {
    return <LoadingSpinner message="Exit Ticket yükleniyor..." />;
  }

  if (error || !ticket) {
    return (
      <div className="space-y-4">
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
        <div className="flex items-start gap-3 rounded-2xl border border-rose-200 bg-rose-50 p-6">
          <AlertCircle className="mt-0.5 h-5 w-5 text-rose-600" />
          <div>
            <h2 className="text-base font-bold text-rose-900">Exit Ticket açılamadı</h2>
            <p className="mt-1 text-sm text-rose-700">{error || 'Kayıt bulunamadı.'}</p>
          </div>
        </div>
      </div>
    );
  }

  const backHref = ticket.classroomId
    ? `/student/classrooms/${ticket.classroomId}`
    : '/student/classrooms';

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <Link
        to={backHref}
        className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
      >
        <ArrowLeft className="h-4 w-4" />
        Sınıfa Dön
      </Link>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center gap-2">
          <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-3 py-1 text-xs font-semibold text-emerald-700">
            <MessageSquareHeart className="h-3.5 w-3.5" />
            Ders Sonu Exit Ticket
          </span>
          {ticket.classroomName && (
            <span className="rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-600">
              {ticket.classroomName}
            </span>
          )}
        </div>

        <h1 className="mt-3 text-2xl font-bold tracking-tight text-slate-900">{ticket.title}</h1>
        <p className="mt-1 text-sm text-slate-600">
          Kısa yanıtların öğretmeninin sonraki dersi sınıfın ihtiyaçlarına göre uyarlamasına
          yardımcı olur.
        </p>
      </div>

      {ticket.hasCurrentStudentResponded && ticket.currentStudentResponse ? (
        <div className="rounded-2xl border border-emerald-200 bg-white p-6 shadow-sm">
          <div className="flex items-center gap-2 text-emerald-700">
            <CheckCircle2 className="h-5 w-5" />
            <h2 className="text-base font-bold">Yanıtın Başarıyla Kaydedildi</h2>
          </div>
          <p className="mt-1 text-xs text-slate-500">
            Bildirdiğin güven düzeyi:{' '}
            <span className="font-bold text-slate-800">
              {ticket.currentStudentResponse.confidenceRating} / 5
            </span>
          </p>

          <div className="mt-4 space-y-3">
            {ticket.prompts.map((promptText, idx) => {
              const found = ticket.currentStudentResponse.responses.find(
                (r) => r.promptIndex === idx
              );
              return (
                <div key={idx} className="rounded-xl bg-slate-50 p-4">
                  <p className="text-xs font-semibold text-slate-500">
                    {idx + 1}. {promptText}
                  </p>
                  <p className="mt-1.5 text-sm text-slate-800">{found?.answerText || '-'}</p>
                </div>
              );
            })}
          </div>
        </div>
      ) : ticket.status !== 'Published' ? (
        <div className="rounded-2xl border border-amber-200 bg-amber-50 p-6 text-sm text-amber-800">
          Bu Exit Ticket öğretmen tarafından yanıt alımına kapatılmıştır.
        </div>
      ) : (
        <form
          onSubmit={handleSubmit}
          className="space-y-6 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
        >
          <div className="space-y-4">
            {ticket.prompts.map((promptText, idx) => (
              <div key={idx} className="space-y-1.5">
                <label className="block text-sm font-semibold text-slate-800">
                  {idx + 1}. {promptText}
                </label>
                <textarea
                  rows={3}
                  value={answers[idx]?.answerText || ''}
                  onChange={(e) => handleAnswerChange(idx, e.target.value)}
                  placeholder="Kısa ve net bir yanıt yaz..."
                  className="w-full rounded-xl border border-slate-200 px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                  required
                />
              </div>
            ))}
          </div>

          <div className="space-y-2.5 border-t border-slate-100 pt-5">
            <label className="block text-sm font-semibold text-slate-800">
              Bu konuyu ne kadar anladığını hissediyorsun? (1 - 5)
            </label>
            <div className="grid grid-cols-5 gap-2">
              {CONFIDENCE_OPTIONS.map((opt) => {
                const selected = confidenceRating === opt.value;
                return (
                  <button
                    key={opt.value}
                    type="button"
                    onClick={() => setConfidenceRating(opt.value)}
                    className={`flex flex-col items-center rounded-xl border p-3 text-center transition-all ${
                      selected
                        ? 'border-indigo-600 bg-indigo-50 text-indigo-700 ring-2 ring-indigo-100'
                        : 'border-slate-200 bg-white text-slate-600 hover:border-slate-300 hover:bg-slate-50'
                    }`}
                  >
                    <span className="text-lg font-bold">{opt.label}</span>
                    <span className="mt-0.5 text-[11px] leading-tight">{opt.desc}</span>
                  </button>
                );
              })}
            </div>
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={submitting}>
              <Send className="h-4 w-4" />
              Yanıtı Gönder
            </Button>
          </div>
        </form>
      )}
    </div>
  );
}

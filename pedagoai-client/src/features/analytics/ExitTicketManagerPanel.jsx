import { useState } from 'react';
import {
  CheckCircle2,
  ChevronDown,
  ChevronUp,
  Lock,
  MessageSquarePlus,
  Plus,
  Send,
  Trash2,
} from 'lucide-react';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';

const STATUS_BADGE = {
  Draft: { label: 'Taslak', cls: 'bg-amber-50 text-amber-700 border-amber-200' },
  Published: { label: 'Yayında', cls: 'bg-emerald-50 text-emerald-700 border-emerald-200' },
  Closed: { label: 'Kapatıldı', cls: 'bg-slate-100 text-slate-600 border-slate-200' },
};

const formatDate = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  });
};

export default function ExitTicketManagerPanel({
  classroomId,
  exitTickets = [],
  loading,
  saving,
  onCreate,
  onPublish,
  onClose,
}) {
  const [title, setTitle] = useState('');
  const [prompts, setPrompts] = useState([
    'Bugünkü derste en net öğrendiğin kavram nedir?',
    'Hangi bölümde hâlâ soru işareti hissediyorsun?',
  ]);
  const [formError, setFormError] = useState(null);
  const [expandedId, setExpandedId] = useState(null);

  const handlePromptChange = (index, value) => {
    setPrompts((prev) => prev.map((p, idx) => (idx === index ? value : p)));
  };

  const handleAddPrompt = () => {
    if (prompts.length < 3) {
      setPrompts((prev) => [...prev, '']);
    }
  };

  const handleRemovePrompt = (index) => {
    if (prompts.length > 1) {
      setPrompts((prev) => prev.filter((_, idx) => idx !== index));
    }
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    const cleanedPrompts = prompts.map((p) => p.trim()).filter(Boolean);

    if (!title.trim()) {
      setFormError('Exit Ticket başlığı zorunludur.');
      return;
    }
    if (cleanedPrompts.length === 0) {
      setFormError('En az bir soru metni girmelisiniz.');
      return;
    }

    setFormError(null);
    const ok = await onCreate({
      classroomId,
      title: title.trim(),
      prompts: cleanedPrompts,
    });

    if (ok) {
      setTitle('');
      setPrompts([
        'Bugünkü derste en net öğrendiğin kavram nedir?',
        'Hangi bölümde hâlâ soru işareti hissediyorsun?',
      ]);
    }
  };

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col gap-1 border-b border-slate-100 pb-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
            <MessageSquarePlus className="h-5 w-5 text-indigo-600" />
            Ders Sonu Exit Ticket Yönetimi
          </h2>
          <p className="text-xs text-slate-500">
            1-3 kısa soru ve 1-5 güven ölçeğiyle ders sonu anlama yoklaması oluşturup yayınlayın.
          </p>
        </div>
        <span className="inline-flex w-fit rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
          {exitTickets.length} Exit Ticket
        </span>
      </div>

      <form onSubmit={handleSubmit} className="mt-5 space-y-4 rounded-xl bg-slate-50 p-4">
        <div className="grid grid-cols-1 gap-3">
          <Input
            label="Exit Ticket Başlığı"
            placeholder="Örn: Fotosentez Ders Sonu Kontrolü"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            required
          />
        </div>

        <div className="space-y-2.5">
          <div className="flex items-center justify-between">
            <label className="text-xs font-semibold text-slate-700">
              Sorular ({prompts.length}/3)
            </label>
            {prompts.length < 3 && (
              <button
                type="button"
                onClick={handleAddPrompt}
                className="inline-flex items-center gap-1 text-xs font-semibold text-indigo-600 hover:text-indigo-700"
              >
                <Plus className="h-3.5 w-3.5" />
                Soru Ekle
              </button>
            )}
          </div>

          {prompts.map((promptText, idx) => (
            <div key={idx} className="flex items-center gap-2">
              <span className="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-white text-xs font-bold text-slate-600 shadow-xs">
                {idx + 1}
              </span>
              <input
                type="text"
                value={promptText}
                onChange={(e) => handlePromptChange(idx, e.target.value)}
                placeholder={`${idx + 1}. ders sonu sorusu`}
                className="w-full rounded-xl border border-slate-200 bg-white px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              />
              {prompts.length > 1 && (
                <button
                  type="button"
                  onClick={() => handleRemovePrompt(idx)}
                  className="rounded-lg p-2 text-slate-400 hover:bg-rose-50 hover:text-rose-600"
                  aria-label="Soruyu sil"
                >
                  <Trash2 className="h-4 w-4" />
                </button>
              )}
            </div>
          ))}
        </div>

        {formError && <p className="text-xs font-semibold text-rose-600">{formError}</p>}

        <div className="flex justify-end">
          <Button type="submit" loading={saving}>
            <Plus className="h-4 w-4" />
            Exit Ticket Oluştur
          </Button>
        </div>
      </form>

      <div className="mt-5">
        {loading ? (
          <LoadingSpinner message="Exit Ticket listesi yükleniyor..." />
        ) : exitTickets.length === 0 ? (
          <EmptyState
            icon={MessageSquarePlus}
            title="Bu sınıf için henüz Exit Ticket yok"
            description="Yukarıdaki formdan 1-3 soruluk ders sonu yoklaması oluşturup öğrencilere yayınlayabilirsiniz."
          />
        ) : (
          <div className="space-y-3">
            {exitTickets.map((ticket) => {
              const badge = STATUS_BADGE[ticket.status] || STATUS_BADGE.Draft;
              const isExpanded = expandedId === ticket.id;

              return (
                <div
                  key={ticket.id}
                  className="rounded-xl border border-slate-200 bg-white p-4 transition-colors hover:border-slate-300"
                >
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                    <div>
                      <div className="flex flex-wrap items-center gap-2">
                        <span
                          className={`inline-flex rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${badge.cls}`}
                        >
                          {badge.label}
                        </span>
                        <span className="text-xs text-slate-500">
                          {ticket.responseCount} yanıt
                          {ticket.responseCount > 0 &&
                            ` • Güven Ort: ${Number(ticket.averageConfidence).toFixed(2)}/5`}
                        </span>
                        <span className="text-xs text-slate-400">
                          {formatDate(ticket.createdAt)}
                        </span>
                      </div>
                      <h3 className="mt-1.5 text-sm font-bold text-slate-900">{ticket.title}</h3>
                      <ol className="mt-1.5 list-decimal space-y-0.5 pl-4 text-xs text-slate-600">
                        {ticket.prompts.map((p, idx) => (
                          <li key={idx}>{p}</li>
                        ))}
                      </ol>
                    </div>

                    <div className="flex shrink-0 flex-wrap items-center gap-2">
                      {ticket.status === 'Draft' && (
                        <Button
                          variant="primary"
                          loading={saving}
                          onClick={() => onPublish(ticket.id)}
                        >
                          <Send className="h-3.5 w-3.5" />
                          Yayınla
                        </Button>
                      )}
                      {ticket.status === 'Published' && (
                        <Button
                          variant="secondary"
                          loading={saving}
                          onClick={() => onClose(ticket.id)}
                        >
                          <Lock className="h-3.5 w-3.5" />
                          Kapat
                        </Button>
                      )}
                      {ticket.responseCount > 0 && (
                        <button
                          type="button"
                          onClick={() => setExpandedId(isExpanded ? null : ticket.id)}
                          className="inline-flex items-center gap-1 rounded-lg border border-slate-200 px-3 py-1.5 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                        >
                          Yanıtlar ({ticket.responseCount})
                          {isExpanded ? (
                            <ChevronUp className="h-3.5 w-3.5" />
                          ) : (
                            <ChevronDown className="h-3.5 w-3.5" />
                          )}
                        </button>
                      )}
                    </div>
                  </div>

                  {isExpanded && ticket.responses?.length > 0 && (
                    <div className="mt-4 space-y-2.5 border-t border-slate-100 pt-3">
                      {ticket.responses.map((resp) => (
                        <div
                          key={resp.id}
                          className="rounded-lg border border-slate-100 bg-slate-50 p-3 text-xs"
                        >
                          <div className="flex items-center justify-between gap-2">
                            <span className="font-bold text-slate-800">{resp.studentName}</span>
                            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2 py-0.5 font-semibold text-emerald-700">
                              <CheckCircle2 className="h-3 w-3" />
                              Güven: {resp.confidenceRating}/5
                            </span>
                          </div>
                          <div className="mt-2 space-y-1.5">
                            {resp.responses.map((ans, aIdx) => (
                              <div key={aIdx} className="text-slate-700">
                                <span className="font-semibold text-slate-500">
                                  S{ans.promptIndex + 1}:{' '}
                                </span>
                                {ans.answerText}
                              </div>
                            ))}
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
}

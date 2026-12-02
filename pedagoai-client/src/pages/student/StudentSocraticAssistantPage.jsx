import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  Compass,
  HelpCircle,
  Lock,
  MessageSquarePlus,
  Send,
  ShieldAlert,
  Sparkles,
} from 'lucide-react';
import { fetchClassrooms } from '../../store/classroomSlice';
import { fetchMyGamificationProfile } from '../../store/gamificationSlice';
import { socraticService } from '../../services/socraticService';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import PedagoMascot from '../../components/common/PedagoMascot';

const HINT_LABELS = {
  1: 'İpucu Düzeyi 1 • Kavramsal Hatırlatma',
  2: 'İpucu Düzeyi 2 • Adım Adım Yönlendirme',
  3: 'İpucu Düzeyi 3 • Analoji ile Destek',
};

export default function StudentSocraticAssistantPage() {
  const { classroomId: routeClassroomId } = useParams();
  const dispatch = useDispatch();
  const { items: classrooms, listLoading: classroomsLoading } = useSelector(
    (state) => state.classrooms
  );

  const [selectedClassroomId, setSelectedClassroomId] = useState(routeClassroomId || '');
  const [sessions, setSessions] = useState([]);
  const [sessionsLoading, setSessionsLoading] = useState(false);
  const [activeSession, setActiveSession] = useState(null);
  const [detailLoading, setDetailLoading] = useState(false);

  const [topicContext, setTopicContext] = useState('');
  const [initialQuestion, setInitialQuestion] = useState('');
  const [replyText, setReplyText] = useState('');
  const [sending, setSending] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    dispatch(fetchClassrooms());
  }, [dispatch]);

  useEffect(() => {
    if (routeClassroomId) {
      setSelectedClassroomId(routeClassroomId);
    } else if (!selectedClassroomId && classrooms.length > 0) {
      const enabled = classrooms.find((c) => c.isSocraticAssistantEnabled && !c.isArchived);
      setSelectedClassroomId((enabled || classrooms[0]).id);
    }
  }, [routeClassroomId, classrooms, selectedClassroomId]);

  const loadSessions = async (cid) => {
    setSessionsLoading(true);
    setError(null);
    try {
      const res = await socraticService.getSessions(cid || null);
      setSessions(res.data || []);
    } catch (err) {
      setError(err?.response?.data?.message || 'Sokratik oturumlar yüklenemedi.');
    } finally {
      setSessionsLoading(false);
    }
  };

  useEffect(() => {
    if (selectedClassroomId) {
      loadSessions(selectedClassroomId);
      setActiveSession(null);
    }
  }, [selectedClassroomId]);

  const selectedClassroom = classrooms.find((c) => c.id === selectedClassroomId) || null;
  const isEnabledForClassroom = Boolean(
    selectedClassroom && selectedClassroom.isSocraticAssistantEnabled && !selectedClassroom.isArchived
  );

  const handleOpenSession = async (sessionId) => {
    setDetailLoading(true);
    setError(null);
    try {
      const res = await socraticService.getSessionDetail(sessionId);
      setActiveSession(res.data);
    } catch (err) {
      dispatch(
        addToast({
          type: 'error',
          message: err?.response?.data?.message || 'Oturum detayı yüklenemedi.',
        })
      );
    } finally {
      setDetailLoading(false);
    }
  };

  const handleStartSession = async (event) => {
    event.preventDefault();
    if (!selectedClassroomId || !topicContext.trim() || !initialQuestion.trim()) {
      dispatch(addToast({ type: 'error', message: 'Konu başlığı ve sorun zorunludur.' }));
      return;
    }

    setSending(true);
    setError(null);
    try {
      const res = await socraticService.startSession({
        classroomId: selectedClassroomId,
        topicContext: topicContext.trim(),
        initialQuestion: initialQuestion.trim(),
      });
      setActiveSession(res.data);
      setTopicContext('');
      setInitialQuestion('');
      await loadSessions(selectedClassroomId);
      dispatch(addToast({ type: 'success', message: 'Sokratik rehberlik oturumu başlatıldı.' }));
      dispatch(
        fetchMyGamificationProfile({
          triggerCelebration: true,
          contextLabel: 'Sokratik Sorgulama Adımı!',
        })
      );
    } catch (err) {
      const message = err?.response?.data?.message || 'Oturum başlatılamadı.';
      setError(message);
      dispatch(addToast({ type: 'error', message }));
    } finally {
      setSending(false);
    }
  };

  const handleSendReply = async (event) => {
    event.preventDefault();
    if (!activeSession || !replyText.trim()) return;

    setSending(true);
    setError(null);
    try {
      const res = await socraticService.sendMessage(activeSession.id, replyText.trim());
      setActiveSession(res.data);
      setReplyText('');
      await loadSessions(selectedClassroomId);
      dispatch(
        fetchMyGamificationProfile({
          triggerCelebration: true,
          contextLabel: 'Sokratik Sorgulama Adımı!',
        })
      );
    } catch (err) {
      const message = err?.response?.data?.message || 'Mesaj gönderilemedi.';
      setError(message);
      dispatch(addToast({ type: 'error', message }));
    } finally {
      setSending(false);
    }
  };

  const handleCloseSession = async () => {
    if (!activeSession) return;
    try {
      const res = await socraticService.closeSession(activeSession.id);
      setActiveSession(res.data);
      await loadSessions(selectedClassroomId);
      dispatch(addToast({ type: 'success', message: 'Oturum kapatıldı.' }));
    } catch (err) {
      dispatch(
        addToast({
          type: 'error',
          message: err?.response?.data?.message || 'Oturum kapatılamadı.',
        })
      );
    }
  };

  if (classroomsLoading && classrooms.length === 0) {
    return <LoadingSpinner message="Sınıfların yükleniyor..." />;
  }

  if (!classroomsLoading && classrooms.length === 0) {
    return (
      <EmptyState
        icon={Sparkles}
        title="Önce bir sınıfa katılmalısın"
        description="Sokratik AI Öğrenme Asistanı yalnızca öğretmenin tarafından izin verilen kayıtlı sınıflarda kullanılabilir."
        action={
          <Link to="/student/classrooms">
            <Button>Sınıflarıma Git</Button>
          </Link>
        }
      />
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-3xl border border-emerald-100 bg-gradient-to-r from-[#0F4C45] via-[#12665B] to-[#0D5C63] p-6 text-white shadow-sm lg:flex-row lg:items-center lg:justify-between">
        <div className="flex items-start gap-4">
          <PedagoMascot size="md" mood={sending ? 'thinking' : 'happy'} className="hidden sm:inline-flex" />
          <div>
            <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
              <Sparkles className="h-3.5 w-3.5" />
              Öğretmen Kontrollü Sokratik Rehber
            </span>
            <h1 className="mt-2.5 font-serif text-2xl font-semibold tracking-tight">
              Sokratik AI Öğrenme Asistanı
            </h1>
            <p className="mt-1 max-w-2xl text-sm text-emerald-50">
              Doğrudan cevabı vermek yerine seni adım adım düşünmeye yönlendiren ipuçları ve Sokratik
              sorularla konuyu kendi başına keşfetmene yardımcı olur.
            </p>
          </div>
        </div>

        <select
          value={selectedClassroomId}
          onChange={(e) => setSelectedClassroomId(e.target.value)}
          className="rounded-xl border border-white/25 bg-white/95 px-4 py-2.5 text-sm font-semibold text-slate-900 shadow-xs focus:outline-none focus:ring-2 focus:ring-white"
          aria-label="Sınıf seç"
        >
          {classrooms.map((c) => (
            <option key={c.id} value={c.id}>
              {c.name} {c.isSocraticAssistantEnabled ? '• Açık' : '• Kapalı'}
            </option>
          ))}
        </select>
      </div>

      {!isEnabledForClassroom && selectedClassroom && (
        <div className="flex items-start gap-3 rounded-2xl border border-amber-200 bg-amber-50 p-5 text-amber-900">
          <Lock className="mt-0.5 h-5 w-5 shrink-0 text-amber-600" />
          <div>
            <h2 className="text-sm font-bold">
              Bu sınıf için Sokratik Asistan şu anda kapalı
            </h2>
            <p className="mt-1 text-xs leading-relaxed text-amber-800">
              <strong>{selectedClassroom.name}</strong> sınıfında Sokratik AI Öğrenme Asistanı
              öğretmen tarafından etkinleştirilmemiştir. İzin açıldığında bu ekrandan yeni rehberlik
              oturumu başlatabilirsin.
            </p>
          </div>
        </div>
      )}

      {error && (
        <div className="flex items-start gap-3 rounded-2xl border border-rose-200 bg-rose-50 p-4 text-sm text-rose-800">
          <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
          <span>{error}</span>
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-12">
        <div className="space-y-4 lg:col-span-4">
          <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <div className="flex items-center justify-between">
              <h2 className="text-sm font-bold text-slate-900">Oturum Geçmişim</h2>
              {isEnabledForClassroom && (
                <button
                  type="button"
                  onClick={() => setActiveSession(null)}
                  className="inline-flex items-center gap-1 rounded-lg bg-emerald-50 px-2.5 py-1 text-xs font-semibold text-emerald-700 hover:bg-emerald-100"
                >
                  <MessageSquarePlus className="h-3.5 w-3.5" />
                  Yeni Oturum
                </button>
              )}
            </div>

            <div className="mt-4">
              {sessionsLoading ? (
                <LoadingSpinner message="Oturumlar yükleniyor..." />
              ) : sessions.length === 0 ? (
                <p className="rounded-xl bg-slate-50 p-4 text-center text-xs text-slate-500">
                  Bu sınıfta henüz bir Sokratik oturum başlatmadın.
                </p>
              ) : (
                <div className="space-y-2">
                  {sessions.map((session) => {
                    const isSelected = activeSession?.id === session.id;
                    return (
                      <button
                        key={session.id}
                        type="button"
                        onClick={() => handleOpenSession(session.id)}
                        className={`w-full rounded-xl border p-3 text-left transition-colors ${
                          isSelected
                            ? 'border-emerald-500 bg-emerald-50/70'
                            : 'border-slate-200 bg-white hover:border-slate-300 hover:bg-slate-50'
                        }`}
                      >
                        <div className="flex items-center justify-between gap-2">
                          <span className="truncate text-xs font-bold text-slate-900">
                            {session.topicContext}
                          </span>
                          <span
                            className={`shrink-0 rounded-full px-2 py-0.5 text-[10px] font-semibold ${
                              session.isClosed
                                ? 'bg-slate-100 text-slate-500'
                                : 'bg-emerald-100 text-emerald-700'
                            }`}
                          >
                            {session.isClosed ? 'Kapalı' : 'Aktif'}
                          </span>
                        </div>
                        <p className="mt-1 text-[11px] text-slate-500">
                          {session.messageCount} mesaj •{' '}
                          {new Date(session.lastMessageAt).toLocaleDateString('tr-TR', {
                            day: '2-digit',
                            month: 'short',
                            hour: '2-digit',
                            minute: '2-digit',
                          })}
                        </p>
                      </button>
                    );
                  })}
                </div>
              )}
            </div>
          </div>
        </div>

        <div className="lg:col-span-8">
          {detailLoading ? (
            <LoadingSpinner message="Sohbet geçmişi yükleniyor..." />
          ) : !activeSession ? (
            <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
              <div className="flex items-center gap-2 text-emerald-700">
                <Compass className="h-5 w-5" />
                <h2 className="text-base font-bold text-slate-900">
                  Yeni Sokratik Rehberlik Oturumu Başlat
                </h2>
              </div>
              <p className="mt-1 text-xs leading-relaxed text-slate-500">
                Takıldığın konuyu ve kendi düşünceni paylaş. Asistan sana doğrudan cevap vermek
                yerine çözümü bulmanı sağlayacak sorular yöneltecektir. Kişisel bilgilerini (ad,
                e-posta, telefon) yazmana gerek yoktur.
              </p>

              <form onSubmit={handleStartSession} className="mt-5 space-y-4">
                <Input
                  label="Çalıştığın Konu"
                  placeholder="Örn: Fotosentezde ışık renginin etkisi"
                  value={topicContext}
                  onChange={(e) => setTopicContext(e.target.value)}
                  disabled={!isEnabledForClassroom || sending}
                  required
                />

                <div>
                  <label className="mb-1.5 block text-sm font-semibold text-slate-700">
                    Takıldığın Nokta veya Sorun
                  </label>
                  <textarea
                    rows={4}
                    value={initialQuestion}
                    onChange={(e) => setInitialQuestion(e.target.value)}
                    disabled={!isEnabledForClassroom || sending}
                    placeholder="Neyi düşündüğünü ve nerede zorlandığını kısaca yaz..."
                    className="w-full rounded-xl border border-slate-200 px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-emerald-500 focus:outline-none focus:ring-2 focus:ring-emerald-100 disabled:bg-slate-50"
                    required
                  />
                </div>

                <div className="flex justify-end">
                  <Button type="submit" loading={sending} disabled={!isEnabledForClassroom}>
                    <Sparkles className="h-4 w-4" />
                    {sending ? 'Rehber Hazırlanıyor...' : 'Oturumu Başlat'}
                  </Button>
                </div>
              </form>
            </div>
          ) : (
            <div className="flex flex-col rounded-2xl border border-slate-200 bg-white shadow-sm">
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-slate-200 px-6 py-4">
                <div>
                  <h2 className="text-base font-bold text-slate-900">
                    {activeSession.topicContext}
                  </h2>
                  <p className="text-xs text-slate-500">
                    {activeSession.classroomName} • {activeSession.subject}
                  </p>
                </div>
                {!activeSession.isClosed && (
                  <Button variant="secondary" onClick={handleCloseSession}>
                    <Lock className="h-3.5 w-3.5" />
                    Oturumu Kapat
                  </Button>
                )}
              </div>

              <div className="max-h-[480px] space-y-4 overflow-y-auto p-6">
                {activeSession.messages.map((msg) => {
                  const isStudent = msg.senderRole === 'Student';
                  return (
                    <div
                      key={msg.id}
                      className={`flex items-end gap-2.5 ${isStudent ? 'justify-end' : 'justify-start'}`}
                    >
                      {!isStudent && <PedagoMascot size="xs" mood="happy" className="mb-1" />}
                      <div
                        className={`max-w-[85%] rounded-2xl p-4 text-sm ${
                          isStudent
                            ? 'bg-indigo-600 text-white'
                            : 'border border-emerald-100 bg-emerald-50/70 text-slate-800'
                        }`}
                      >
                        {!isStudent && (
                          <div className="mb-2 flex flex-wrap items-center gap-2">
                            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-100 px-2 py-0.5 text-[11px] font-semibold text-emerald-800">
                              <Sparkles className="h-3 w-3" />
                              {HINT_LABELS[msg.hintLevel] || 'Sokratik Rehber'}
                            </span>
                            {msg.offTopicDetected && (
                              <span className="inline-flex items-center gap-1 rounded-full bg-amber-100 px-2 py-0.5 text-[11px] font-semibold text-amber-800">
                                <ShieldAlert className="h-3 w-3" />
                                Konu Dışı Uyarı
                              </span>
                            )}
                          </div>
                        )}

                        <p className="leading-relaxed">{msg.messageText}</p>

                        {!isStudent && msg.guidingQuestion && (
                          <div className="mt-3 rounded-xl border border-emerald-200 bg-white p-3">
                            <p className="flex items-center gap-1.5 text-xs font-bold text-emerald-700">
                              <HelpCircle className="h-3.5 w-3.5" />
                              Düşünme Sorusu
                            </p>
                            <p className="mt-1 text-sm font-semibold text-slate-900">
                              {msg.guidingQuestion}
                            </p>
                          </div>
                        )}
                      </div>
                    </div>
                  );
                })}

                {sending && (
                  <div className="flex items-center gap-3 rounded-2xl border border-emerald-100 bg-emerald-50/50 px-4 py-3 text-xs font-semibold text-emerald-800">
                    <PedagoMascot size="xs" mood="thinking" />
                    <span>Sokratik rehberin senin için yönlendirici bir soru hazırlıyor...</span>
                  </div>
                )}
              </div>

              {activeSession.isClosed ? (
                <div className="border-t border-slate-200 bg-slate-50 px-6 py-4 text-center text-xs font-semibold text-slate-500">
                  Bu Sokratik oturum kapatılmıştır. Yeni bir konu için yukarıdan yeni oturum
                  başlatabilirsin.
                </div>
              ) : (
                <form
                  onSubmit={handleSendReply}
                  className="flex items-end gap-3 border-t border-slate-200 p-4"
                >
                  <textarea
                    rows={2}
                    value={replyText}
                    onChange={(e) => setReplyText(e.target.value)}
                    disabled={!isEnabledForClassroom || sending}
                    placeholder="Kendi düşünceni veya denediğin adımı yaz..."
                    className="flex-1 rounded-xl border border-slate-200 px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-emerald-500 focus:outline-none focus:ring-2 focus:ring-emerald-100"
                    required
                  />
                  <Button type="submit" loading={sending} disabled={!isEnabledForClassroom}>
                    <Send className="h-4 w-4" />
                    Gönder
                  </Button>
                </form>
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

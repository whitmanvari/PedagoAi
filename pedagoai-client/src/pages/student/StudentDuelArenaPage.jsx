import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  Award,
  CheckCircle2,
  Clock,
  Coins,
  Crown,
  Flame,
  RefreshCw,
  Send,
  Shield,
  Sparkles,
  Swords,
  Timer,
  Trophy,
  Users,
  XCircle,
  Zap,
} from 'lucide-react';
import { fetchClassrooms } from '../../store/classroomSlice';
import {
  acceptDuelChallenge,
  createDuelChallenge,
  fetchClassroomDuelArena,
} from '../../store/gamificationSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import GameCharacterSprite from '../../features/game/GameCharacterSprite';
import { BLOOM_MAP } from '../../features/assessment/bloomMeta';

const DUEL_DURATION_SECONDS = 60;
const DEFAULT_STAKE_XP = 40;

const formatShortDateTime = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  });
};

export default function StudentDuelArenaPage() {
  const dispatch = useDispatch();
  const [searchParams, setSearchParams] = useSearchParams();
  const queryClassroomId = searchParams.get('classroomId') || '';
  const queryOpponentId = searchParams.get('opponentId') || '';

  const { user } = useSelector((state) => state.auth);
  const { items: classrooms, listLoading: classroomsLoading } = useSelector(
    (state) => state.classrooms
  );
  const {
    duelArenasByClassroom,
    duelArenaLoading,
    duelArenaError,
    duelSubmitting,
  } = useSelector((state) => state.gamification);

  const activeClassrooms = useMemo(
    () => (classrooms || []).filter((c) => !c.isArchived),
    [classrooms]
  );

  const [selectedClassroomId, setSelectedClassroomId] = useState(queryClassroomId);
  const [activeMatch, setActiveMatch] = useState(null);
  const [matchResult, setMatchResult] = useState(null);
  const [remainingSeconds, setRemainingSeconds] = useState(DUEL_DURATION_SECONDS);
  const [questionIndex, setQuestionIndex] = useState(0);
  const [currentScore, setCurrentScore] = useState(0);
  const [selectedOption, setSelectedOption] = useState(null);
  const [answerFeedback, setAnswerFeedback] = useState(null);
  const [heroState, setHeroState] = useState('idle');
  const [opponentState, setOpponentState] = useState('idle');
  const [beamKey, setBeamKey] = useState(null);
  const [submitError, setSubmitError] = useState(null);

  const submittedRef = useRef(false);
  const startedAtRef = useRef(null);
  const scoreRef = useRef(0);
  const advanceTimerRef = useRef(null);
  const autoLaunchKeyRef = useRef('');

  useEffect(() => {
    dispatch(fetchClassrooms());
  }, [dispatch]);

  useEffect(() => {
    if (queryClassroomId && activeClassrooms.some((c) => c.id === queryClassroomId)) {
      setSelectedClassroomId(queryClassroomId);
    } else if (!selectedClassroomId && activeClassrooms.length > 0) {
      setSelectedClassroomId(activeClassrooms[0].id);
    }
  }, [queryClassroomId, activeClassrooms, selectedClassroomId]);

  useEffect(() => {
    if (selectedClassroomId) {
      dispatch(fetchClassroomDuelArena(selectedClassroomId));
    }
  }, [dispatch, selectedClassroomId]);

  useEffect(() => {
    return () => {
      if (advanceTimerRef.current) {
        clearTimeout(advanceTimerRef.current);
      }
    };
  }, []);

  const arena = selectedClassroomId ? duelArenasByClassroom[selectedClassroomId] || null : null;
  const currentUserName = user
    ? `${user.firstName || ''} ${user.lastName || ''}`.trim()
    : 'Sen';

  const startCreateMatch = useCallback(
    (opponent) => {
      if (!arena || !opponent) return;
      const questions = (arena.sampleQuestions || []).slice(0, 5);
      if (questions.length === 0) {
        dispatch(
          addToast({
            type: 'error',
            message: 'Bu sınıf için düello soruları hazırlanamadı. Lütfen yenileyip tekrar dene.',
          })
        );
        return;
      }

      if (advanceTimerRef.current) clearTimeout(advanceTimerRef.current);
      submittedRef.current = false;
      scoreRef.current = 0;
      startedAtRef.current = Date.now();
      setSubmitError(null);
      setMatchResult(null);
      setQuestionIndex(0);
      setCurrentScore(0);
      setSelectedOption(null);
      setAnswerFeedback(null);
      setHeroState('idle');
      setOpponentState('idle');
      setBeamKey(null);
      setRemainingSeconds(DUEL_DURATION_SECONDS);

      setActiveMatch({
        mode: 'create',
        classroomId: selectedClassroomId,
        opponentId: opponent.studentId,
        opponentName: opponent.studentName,
        topicTitle: `${arena.classroomName} Hızlı Düellosu`,
        stakeXp: DEFAULT_STAKE_XP,
        questions,
      });
    },
    [arena, dispatch, selectedClassroomId]
  );

  const startAcceptMatch = useCallback((duel) => {
    if (!duel || !Array.isArray(duel.questions) || duel.questions.length === 0) return;

    if (advanceTimerRef.current) clearTimeout(advanceTimerRef.current);
    submittedRef.current = false;
    scoreRef.current = 0;
    startedAtRef.current = Date.now();
    setSubmitError(null);
    setMatchResult(null);
    setQuestionIndex(0);
    setCurrentScore(0);
    setSelectedOption(null);
    setAnswerFeedback(null);
    setHeroState('idle');
    setOpponentState('idle');
    setBeamKey(null);
    setRemainingSeconds(DUEL_DURATION_SECONDS);

    setActiveMatch({
      mode: 'accept',
      duelId: duel.id,
      classroomId: duel.classroomId || selectedClassroomId,
      opponentId: duel.challengerId,
      opponentName: duel.challengerName,
      targetScore: duel.challengerScore,
      targetTimeSeconds: duel.challengerTimeSeconds,
      topicTitle: duel.topicTitle,
      stakeXp: duel.stakeXp || DEFAULT_STAKE_XP,
      questions: duel.questions,
    });
  }, [selectedClassroomId]);

  useEffect(() => {
    if (!queryOpponentId || !arena || activeMatch || matchResult) return;
    const launchKey = `${arena.classroomId}:${queryOpponentId}`;
    if (autoLaunchKeyRef.current === launchKey) return;

    const targetOpponent = (arena.availableOpponents || []).find(
      (opp) => opp.studentId === queryOpponentId
    );
    if (targetOpponent) {
      autoLaunchKeyRef.current = launchKey;
      startCreateMatch(targetOpponent);
      setSearchParams(
        selectedClassroomId ? { classroomId: selectedClassroomId } : {},
        { replace: true }
      );
    }
  }, [
    queryOpponentId,
    arena,
    activeMatch,
    matchResult,
    startCreateMatch,
    setSearchParams,
    selectedClassroomId,
  ]);

  const finalizeMatch = useCallback(
    async (finalScore) => {
      if (!activeMatch || submittedRef.current) return;
      submittedRef.current = true;

      const elapsedSeconds = Math.min(
        DUEL_DURATION_SECONDS,
        Math.max(1, Math.round((Date.now() - (startedAtRef.current || Date.now())) / 1000))
      );

      setSubmitError(null);

      if (activeMatch.mode === 'accept') {
        const resultAction = await dispatch(
          acceptDuelChallenge({
            duelId: activeMatch.duelId,
            classroomId: activeMatch.classroomId,
            payload: {
              opponentScore: Math.min(5, Math.max(0, finalScore)),
              opponentTimeSeconds: elapsedSeconds,
            },
          })
        );

        if (acceptDuelChallenge.fulfilled.match(resultAction)) {
          const data = resultAction.payload?.data;
          setHeroState(
            data?.isDraw
              ? 'idle'
              : data?.duel?.winnerId === data?.duel?.opponentId
                ? 'cheer'
                : 'hit'
          );
          setMatchResult({
            mode: 'accept',
            acceptData: data,
            message: resultAction.payload?.message,
          });
          setActiveMatch(null);
          dispatch(
            addToast({
              type: 'success',
              message: resultAction.payload?.message || 'Düello tamamlandı!',
            })
          );
        } else {
          submittedRef.current = false;
          const errMsg = resultAction.payload?.message || 'Düello sonucu gönderilemedi.';
          setSubmitError(errMsg);
          dispatch(addToast({ type: 'error', message: errMsg }));
        }
      } else {
        const resultAction = await dispatch(
          createDuelChallenge({
            classroomId: activeMatch.classroomId,
            payload: {
              opponentId: activeMatch.opponentId,
              topicTitle: activeMatch.topicTitle,
              challengerScore: Math.min(5, Math.max(0, finalScore)),
              challengerTimeSeconds: elapsedSeconds,
              stakeXp: activeMatch.stakeXp,
              questions: activeMatch.questions,
            },
          })
        );

        if (createDuelChallenge.fulfilled.match(resultAction)) {
          setMatchResult({
            mode: 'create',
            duel: resultAction.payload?.data,
            message: resultAction.payload?.message,
          });
          setActiveMatch(null);
          dispatch(
            addToast({
              type: 'success',
              message: resultAction.payload?.message || 'Meydan okuma gönderildi!',
            })
          );
        } else {
          submittedRef.current = false;
          const errMsg = resultAction.payload?.message || 'Meydan okuma gönderilemedi.';
          setSubmitError(errMsg);
          dispatch(addToast({ type: 'error', message: errMsg }));
        }
      }
    },
    [activeMatch, dispatch]
  );

  useEffect(() => {
    if (!activeMatch) return undefined;

    const intervalId = setInterval(() => {
      setRemainingSeconds((prev) => {
        if (prev <= 1) {
          clearInterval(intervalId);
          finalizeMatch(scoreRef.current);
          return 0;
        }
        return prev - 1;
      });
    }, 1000);

    return () => clearInterval(intervalId);
  }, [activeMatch, finalizeMatch]);

  const handleSelectOption = (option) => {
    if (!activeMatch || selectedOption !== null || submittedRef.current) return;

    const currentQ = activeMatch.questions[questionIndex];
    if (!currentQ) return;

    const isCorrect =
      String(option).trim().toLocaleLowerCase('tr-TR') ===
      String(currentQ.correctAnswer).trim().toLocaleLowerCase('tr-TR');

    const nextScore = isCorrect ? scoreRef.current + 1 : scoreRef.current;
    scoreRef.current = nextScore;
    setCurrentScore(nextScore);
    setSelectedOption(option);
    setAnswerFeedback({
      isCorrect,
      correctAnswer: currentQ.correctAnswer,
      explanation: currentQ.explanation,
    });

    if (isCorrect) {
      setHeroState('attack');
      setOpponentState('hit');
      setBeamKey(Date.now());
    } else {
      setHeroState('hit');
      setOpponentState('attack');
    }

    const isLastQuestion = questionIndex + 1 >= activeMatch.questions.length;
    advanceTimerRef.current = setTimeout(() => {
      setHeroState('idle');
      setOpponentState('idle');
      setBeamKey(null);

      if (isLastQuestion) {
        finalizeMatch(nextScore);
      } else {
        setQuestionIndex((prev) => prev + 1);
        setSelectedOption(null);
        setAnswerFeedback(null);
      }
    }, 850);
  };

  const handleExitMatch = () => {
    if (advanceTimerRef.current) clearTimeout(advanceTimerRef.current);
    submittedRef.current = false;
    setActiveMatch(null);
    setMatchResult(null);
    setSubmitError(null);
  };

  if (classroomsLoading && activeClassrooms.length === 0) {
    return <LoadingSpinner message="Sınıfların ve arena verilerin yükleniyor..." />;
  }

  if (!classroomsLoading && activeClassrooms.length === 0) {
    return (
      <EmptyState
        icon={Swords}
        title="Bilgi Düellosu için önce bir sınıfa katılmalısın"
        description="Sınıf arkadaşlarınla 1v1 hızlı bilgi düellosu yapabilmek için aktif bir sınıfa kayıt ol."
        action={
          <Link to="/student/classrooms">
            <Button>Sınıflarıma Git</Button>
          </Link>
        }
      />
    );
  }

  if (activeMatch) {
    const currentQ = activeMatch.questions[questionIndex];
    const bloom = currentQ ? BLOOM_MAP[currentQ.bloomLevel] : null;
    const timerPercent = Math.max(
      0,
      Math.min(100, Math.round((remainingSeconds / DUEL_DURATION_SECONDS) * 100))
    );
    const totalQuestions = activeMatch.questions.length;

    return (
      <div className="mx-auto max-w-5xl space-y-5">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <button
            type="button"
            onClick={handleExitMatch}
            disabled={duelSubmitting}
            className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-700 hover:text-indigo-800 disabled:opacity-50"
          >
            <ArrowLeft className="h-4 w-4" />
            Arenaya Dön
          </button>

          <div className="flex flex-wrap items-center gap-2">
            <span className="inline-flex items-center gap-1.5 rounded-full border border-indigo-200 bg-indigo-50 px-3 py-1 text-xs font-bold text-indigo-800">
              <Zap className="h-3.5 w-3.5" />
              Ödül: +{activeMatch.stakeXp} XP
            </span>
            <span className="inline-flex items-center gap-1.5 rounded-full border border-stone-200 bg-white px-3 py-1 text-xs font-bold text-slate-800">
              Soru {questionIndex + 1} / {totalQuestions}
            </span>
          </div>
        </div>

        <section className="relative overflow-hidden rounded-3xl border border-stone-200/90 bg-gradient-to-b from-[#1E1B4B] via-[#312E81] to-[#1F2937] p-5 text-white shadow-md sm:p-6">
          <div className="space-y-2">
            <div className="flex flex-wrap items-center justify-between gap-2 text-xs font-bold">
              <span className="inline-flex items-center gap-1.5 text-indigo-100">
                <Timer className="h-4 w-4 text-amber-300" />
                {activeMatch.topicTitle}
              </span>
              <span
                className={`inline-flex items-center gap-1.5 rounded-full px-3 py-1 text-sm font-bold ${
                  remainingSeconds <= 10
                    ? 'bg-rose-500/90 text-white'
                    : remainingSeconds <= 20
                      ? 'bg-amber-400/25 text-amber-200'
                      : 'bg-white/15 text-white'
                }`}
              >
                <Clock className="h-4 w-4" />
                {remainingSeconds} sn
              </span>
            </div>

            <div className="h-2.5 w-full overflow-hidden rounded-full bg-white/15">
              <div
                className={`h-full rounded-full transition-all duration-700 ${
                  remainingSeconds <= 10
                    ? 'bg-rose-500'
                    : remainingSeconds <= 20
                      ? 'bg-amber-400'
                      : 'bg-gradient-to-r from-emerald-400 via-sky-400 to-indigo-400'
                }`}
                style={{ width: `${timerPercent}%` }}
              />
            </div>
          </div>

          <div className="relative mt-6 grid grid-cols-2 items-center gap-3 sm:gap-6">
            <div className="flex flex-col items-center rounded-2xl border border-white/15 bg-white/10 p-3 text-center backdrop-blur-xs sm:p-4">
              <span className="rounded-full bg-emerald-400/20 px-2.5 py-0.5 text-[11px] font-bold text-emerald-200">
                Sen
              </span>
              <p className="mt-1 truncate text-sm font-bold text-white">{currentUserName}</p>
              <div className="mt-2">
                <GameCharacterSprite
                  character="kahraman"
                  state={heroState}
                  size="md"
                  direction="right"
                />
              </div>
              <p className="mt-2 text-lg font-extrabold text-amber-300">
                {currentScore} / {totalQuestions}
              </p>
            </div>

            <div className="flex flex-col items-center rounded-2xl border border-white/15 bg-white/10 p-3 text-center backdrop-blur-xs sm:p-4">
              <span className="rounded-full bg-rose-400/20 px-2.5 py-0.5 text-[11px] font-bold text-rose-200">
                {activeMatch.mode === 'accept' ? 'Meydan Okuyan' : 'Rakip'}
              </span>
              <p className="mt-1 truncate text-sm font-bold text-white">
                {activeMatch.opponentName}
              </p>
              <div className="mt-2">
                <GameCharacterSprite
                  character="muhafiz"
                  state={opponentState}
                  size="md"
                  direction="left"
                />
              </div>
              <p className="mt-2 text-sm font-bold text-indigo-100">
                {activeMatch.mode === 'accept'
                  ? `Hedef: ${activeMatch.targetScore}/${totalQuestions} • ${activeMatch.targetTimeSeconds}sn`
                  : 'Cevap bekliyor'}
              </p>
            </div>

            <div
              aria-hidden="true"
              className="pointer-events-none absolute left-1/2 top-1/2 z-20 flex h-12 w-12 -translate-x-1/2 -translate-y-1/2 items-center justify-center rounded-full border-2 border-amber-300 bg-slate-900 text-xs font-black tracking-wider text-amber-300 shadow-lg"
            >
              VS
            </div>

            {beamKey && (
              <div
                key={beamKey}
                aria-hidden="true"
                className="pointer-events-none absolute inset-x-[22%] top-1/2 z-10 -translate-y-1/2"
              >
                <div className="animate-game-beam relative h-2.5 w-full rounded-full bg-gradient-to-r from-emerald-300 via-amber-300 to-rose-400 shadow-[0_0_20px_rgba(251,191,36,0.8)]">
                  <span className="animate-game-orb absolute top-1/2 h-5 w-5 rounded-full bg-white ring-4 ring-amber-300/80" />
                </div>
              </div>
            )}
          </div>
        </section>

        {submitError && (
          <div className="flex items-center justify-between gap-3 rounded-2xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm text-rose-800">
            <span className="flex items-center gap-2">
              <AlertCircle className="h-4 w-4 shrink-0 text-rose-600" />
              {submitError}
            </span>
            <Button variant="secondary" onClick={() => finalizeMatch(scoreRef.current)}>
              Sonucu Tekrar Gönder
            </Button>
          </div>
        )}

        {currentQ && (
          <section className="rounded-3xl border border-stone-200/90 bg-white p-5 shadow-sm sm:p-6">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <span className="text-xs font-bold uppercase tracking-wider text-indigo-600">
                Soru {questionIndex + 1} / {totalQuestions}
              </span>
              {bloom && (
                <span className={`rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${bloom.pill}`}>
                  {bloom.label}
                </span>
              )}
            </div>

            <h2 className="mt-3 font-serif text-lg font-semibold leading-snug text-slate-900 sm:text-xl">
              {currentQ.questionText}
            </h2>

            <div className="mt-5 grid grid-cols-1 gap-3 sm:grid-cols-2">
              {(currentQ.options || []).map((option, idx) => {
                const isPicked = selectedOption === option;
                const isCorrectOpt =
                  String(option).trim().toLocaleLowerCase('tr-TR') ===
                  String(currentQ.correctAnswer).trim().toLocaleLowerCase('tr-TR');

                let btnClass =
                  'border-stone-200 bg-[#FDFCF9] text-slate-800 hover:border-indigo-400 hover:bg-indigo-50/50';

                if (selectedOption !== null) {
                  if (isCorrectOpt) {
                    btnClass =
                      'border-emerald-500 bg-emerald-50 text-emerald-950 ring-2 ring-emerald-200';
                  } else if (isPicked) {
                    btnClass =
                      'animate-game-card-shake border-rose-500 bg-rose-50 text-rose-900 ring-2 ring-rose-200';
                  } else {
                    btnClass = 'border-stone-200 bg-stone-50 text-slate-400 opacity-70';
                  }
                }

                return (
                  <button
                    key={`${currentQ.index}-${idx}`}
                    type="button"
                    disabled={selectedOption !== null || duelSubmitting}
                    onClick={() => handleSelectOption(option)}
                    className={`flex items-center justify-between gap-3 rounded-2xl border p-4 text-left text-sm font-semibold transition-all ${btnClass}`}
                  >
                    <span>{option}</span>
                    {selectedOption !== null && isCorrectOpt && (
                      <CheckCircle2 className="h-5 w-5 shrink-0 text-emerald-600" />
                    )}
                    {selectedOption !== null && isPicked && !isCorrectOpt && (
                      <XCircle className="h-5 w-5 shrink-0 text-rose-600" />
                    )}
                  </button>
                );
              })}
            </div>

            {answerFeedback && (
              <div
                className={`mt-4 rounded-2xl border px-4 py-3 text-xs font-medium ${
                  answerFeedback.isCorrect
                    ? 'border-emerald-200 bg-emerald-50 text-emerald-900'
                    : 'border-rose-200 bg-rose-50 text-rose-900'
                }`}
              >
                <p className="font-bold">
                  {answerFeedback.isCorrect
                    ? 'Doğru! Enerji ışını isabet etti.'
                    : `Doğru cevap: ${answerFeedback.correctAnswer}`}
                </p>
                {answerFeedback.explanation && (
                  <p className="mt-1 opacity-90">{answerFeedback.explanation}</p>
                )}
              </div>
            )}

            {duelSubmitting && (
              <div className="mt-4">
                <LoadingSpinner message="Düello sonucu kaydediliyor..." />
              </div>
            )}
          </section>
        )}
      </div>
    );
  }

  if (matchResult) {
    if (matchResult.mode === 'accept' && matchResult.acceptData) {
      const { duel, isDraw, winnerXpAwarded, winnerCoinsAwarded, winnerNewlyEarnedBadges } =
        matchResult.acceptData;
      const didIWin = !isDraw && duel?.winnerId === duel?.opponentId;

      return (
        <div className="mx-auto max-w-3xl">
          <div className="animate-modal-pop rounded-3xl border border-stone-200 bg-white p-6 text-center shadow-md sm:p-8">
            <div className="flex items-center justify-center gap-5">
              <GameCharacterSprite
                character="kahraman"
                state={didIWin ? 'cheer' : isDraw ? 'idle' : 'hit'}
                size="md"
              />
              <GameCharacterSprite
                character="muhafiz"
                state={didIWin ? 'hit' : isDraw ? 'idle' : 'cheer'}
                size="md"
              />
            </div>

            <span
              className={`mt-4 inline-flex items-center gap-1.5 rounded-full border px-3.5 py-1 text-xs font-bold ${
                didIWin
                  ? 'border-emerald-200 bg-emerald-50 text-emerald-800'
                  : isDraw
                    ? 'border-amber-200 bg-amber-50 text-amber-800'
                    : 'border-rose-200 bg-rose-50 text-rose-800'
              }`}
            >
              <Trophy className="h-3.5 w-3.5" />
              {didIWin ? 'Düello Galibiyeti!' : isDraw ? 'Beraberlik!' : 'Düello Tamamlandı'}
            </span>

            <h1 className="mt-3 font-serif text-3xl font-semibold text-slate-900">
              {didIWin
                ? 'Arenanın Kazananı Sensin!'
                : isDraw
                  ? 'Başa Baş Mücadele!'
                  : `${duel?.winnerName || duel?.challengerName} Kazandı`}
            </h1>
            <p className="mt-1.5 text-sm text-slate-600">{matchResult.message}</p>

            <div className="mt-6 grid grid-cols-1 gap-4 sm:grid-cols-2">
              <div
                className={`rounded-2xl border p-4 text-left ${
                  duel?.winnerId === duel?.opponentId
                    ? 'border-emerald-300 bg-emerald-50/70 ring-2 ring-emerald-100'
                    : 'border-stone-200 bg-[#FAF8F4]'
                }`}
              >
                <div className="flex items-center justify-between">
                  <span className="text-xs font-bold uppercase text-slate-500">Sen</span>
                  {duel?.winnerId === duel?.opponentId && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-emerald-600 px-2 py-0.5 text-[10px] font-bold text-white">
                      <Crown className="h-3 w-3" />
                      Kazanan
                    </span>
                  )}
                </div>
                <p className="mt-1 text-base font-bold text-slate-900">{duel?.opponentName}</p>
                <div className="mt-3 flex items-center gap-4 text-sm font-bold">
                  <span className="text-indigo-700">{duel?.opponentScore ?? 0} / 5 Doğru</span>
                  <span className="text-slate-600">{duel?.opponentTimeSeconds ?? 0} sn</span>
                </div>
              </div>

              <div
                className={`rounded-2xl border p-4 text-left ${
                  duel?.winnerId === duel?.challengerId
                    ? 'border-amber-300 bg-amber-50/70 ring-2 ring-amber-100'
                    : 'border-stone-200 bg-[#FAF8F4]'
                }`}
              >
                <div className="flex items-center justify-between">
                  <span className="text-xs font-bold uppercase text-slate-500">Rakip</span>
                  {duel?.winnerId === duel?.challengerId && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-amber-600 px-2 py-0.5 text-[10px] font-bold text-white">
                      <Crown className="h-3 w-3" />
                      Kazanan
                    </span>
                  )}
                </div>
                <p className="mt-1 text-base font-bold text-slate-900">{duel?.challengerName}</p>
                <div className="mt-3 flex items-center gap-4 text-sm font-bold">
                  <span className="text-indigo-700">{duel?.challengerScore ?? 0} / 5 Doğru</span>
                  <span className="text-slate-600">{duel?.challengerTimeSeconds ?? 0} sn</span>
                </div>
              </div>
            </div>

            {didIWin && (winnerXpAwarded > 0 || winnerCoinsAwarded > 0) && (
              <div className="mt-5 flex flex-wrap items-center justify-center gap-2.5">
                {winnerXpAwarded > 0 && (
                  <span className="inline-flex items-center gap-1.5 rounded-full border border-indigo-200 bg-indigo-50 px-4 py-1.5 text-sm font-bold text-indigo-700">
                    <Zap className="h-4 w-4" />+{winnerXpAwarded} XP Kazandın
                  </span>
                )}
                {winnerCoinsAwarded > 0 && (
                  <span className="inline-flex items-center gap-1.5 rounded-full border border-amber-200 bg-amber-50 px-4 py-1.5 text-sm font-bold text-amber-800">
                    <Coins className="h-4 w-4" />+{winnerCoinsAwarded} PedagoPuan
                  </span>
                )}
              </div>
            )}

            {didIWin && (winnerNewlyEarnedBadges || []).length > 0 && (
              <div className="mt-4 inline-flex flex-wrap items-center justify-center gap-2 rounded-2xl border border-violet-200 bg-violet-50 px-4 py-2.5 text-xs font-bold text-violet-900">
                <Award className="h-4 w-4 text-violet-600" />
                Yeni Rozet: {winnerNewlyEarnedBadges.join(', ')}
              </div>
            )}

            <div className="mt-6 flex flex-wrap justify-center gap-3">
              <Button onClick={handleExitMatch}>
                <Swords className="h-4 w-4" />
                Arenaya Dön
              </Button>
              <Link to="/student/journey">
                <Button variant="secondary">Yolculuk &amp; Başarılarım</Button>
              </Link>
            </div>
          </div>
        </div>
      );
    }

    const sentDuel = matchResult.duel;
    return (
      <div className="mx-auto max-w-2xl">
        <div className="animate-modal-pop rounded-3xl border border-indigo-200 bg-white p-6 text-center shadow-md sm:p-8">
          <div className="flex justify-center">
            <GameCharacterSprite character="kahraman" state="cheer" size="md" />
          </div>
          <span className="mt-4 inline-flex items-center gap-1.5 rounded-full bg-indigo-50 px-3 py-1 text-xs font-bold text-indigo-700">
            <Send className="h-3.5 w-3.5" />
            Meydan Okuma Gönderildi!
          </span>
          <h1 className="mt-3 font-serif text-2xl font-semibold text-slate-900">
            {sentDuel?.opponentName} İçin Hedefini Belirledin
          </h1>
          <p className="mt-1.5 text-sm text-slate-600">
            Rakibin aynı 5 soruyu tamamladığında kazanan otomatik belirlenir ve +{sentDuel?.stakeXp}{' '}
            XP ödülü sahibine gider.
          </p>

          <div className="mx-auto mt-5 grid max-w-md grid-cols-3 gap-3">
            <div className="rounded-2xl border border-stone-200 bg-[#FAF8F4] p-3">
              <p className="text-[11px] font-semibold text-slate-500">Skorun</p>
              <p className="mt-1 text-xl font-bold text-indigo-700">
                {sentDuel?.challengerScore ?? 0} / 5
              </p>
            </div>
            <div className="rounded-2xl border border-stone-200 bg-[#FAF8F4] p-3">
              <p className="text-[11px] font-semibold text-slate-500">Süren</p>
              <p className="mt-1 text-xl font-bold text-slate-900">
                {sentDuel?.challengerTimeSeconds ?? 0} sn
              </p>
            </div>
            <div className="rounded-2xl border border-stone-200 bg-[#FAF8F4] p-3">
              <p className="text-[11px] font-semibold text-slate-500">XP Ödülü</p>
              <p className="mt-1 text-xl font-bold text-amber-700">+{sentDuel?.stakeXp ?? 40}</p>
            </div>
          </div>

          <div className="mt-6 flex justify-center">
            <Button onClick={handleExitMatch}>
              <Swords className="h-4 w-4" />
              Düello Arenasına Dön
            </Button>
          </div>
        </div>
      </div>
    );
  }

  const incomingChallenges = arena?.incomingChallenges || [];
  const outgoingChallenges = arena?.outgoingChallenges || [];
  const completedDuels = arena?.completedDuels || [];
  const standings = arena?.standings || [];
  const myStanding = standings.find((s) => s.isCurrentUser) || null;

  return (
    <div className="space-y-6">
      <div className="relative overflow-hidden rounded-3xl border border-rose-200/70 bg-gradient-to-br from-[#312E81] via-[#4C1D95] to-[#881337] p-6 text-white shadow-sm">
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -right-12 -top-12 h-56 w-56 rounded-full bg-amber-300/20 blur-3xl"
        />

        <div className="relative z-10 flex flex-col gap-5 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex items-center gap-4">
            <div className="hidden items-end -space-x-4 sm:flex">
              <GameCharacterSprite character="kahraman" state="idle" size="sm" />
              <GameCharacterSprite character="muhafiz" state="idle" size="sm" />
            </div>
            <div>
              <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-1 text-xs font-semibold text-amber-200 ring-1 ring-white/20">
                <Swords className="h-3.5 w-3.5" />
                1v1 Bilgi Düellosu &amp; Arena
              </span>
              <h1 className="mt-2.5 font-serif text-2xl font-semibold tracking-tight sm:text-3xl">
                Sınıf Bilgi Düellosu Arenası
              </h1>
              <p className="mt-1 max-w-2xl text-sm text-indigo-100/90">
                60 saniyede 5 soruluk seri düelloda sınıf arkadaşlarına meydan oku, gelen
                meydan okumaları kabul edip tahtın sahibi ol!
              </p>
            </div>
          </div>

          <div className="flex flex-col gap-2.5 sm:flex-row sm:items-center">
            <select
              value={selectedClassroomId}
              onChange={(e) => setSelectedClassroomId(e.target.value)}
              aria-label="Sınıf seç"
              className="rounded-xl border border-white/25 bg-white/95 px-3.5 py-2.5 text-sm font-semibold text-slate-900 shadow-xs focus:outline-none focus:ring-2 focus:ring-white"
            >
              {activeClassrooms.map((cls) => (
                <option key={cls.id} value={cls.id}>
                  {cls.name}
                </option>
              ))}
            </select>

            <button
              type="button"
              onClick={() => selectedClassroomId && dispatch(fetchClassroomDuelArena(selectedClassroomId))}
              className="inline-flex items-center justify-center gap-1.5 rounded-xl border border-white/20 bg-white/10 px-3.5 py-2.5 text-xs font-semibold text-white transition-colors hover:bg-white/20"
            >
              <RefreshCw className={`h-4 w-4 ${duelArenaLoading ? 'animate-spin' : ''}`} />
              Yenile
            </button>
          </div>
        </div>

        <div className="relative z-10 mt-5 grid grid-cols-2 gap-3 sm:grid-cols-4">
          <div className="rounded-2xl border border-white/15 bg-white/10 px-4 py-3 backdrop-blur-xs">
            <p className="text-[11px] font-semibold text-indigo-100">Gelen Meydan Okuma</p>
            <p className="mt-1 text-2xl font-bold text-amber-300">{incomingChallenges.length}</p>
          </div>
          <div className="rounded-2xl border border-white/15 bg-white/10 px-4 py-3 backdrop-blur-xs">
            <p className="text-[11px] font-semibold text-indigo-100">Galibiyetin</p>
            <p className="mt-1 text-2xl font-bold text-emerald-300">{myStanding?.wins ?? 0}</p>
          </div>
          <div className="rounded-2xl border border-white/15 bg-white/10 px-4 py-3 backdrop-blur-xs">
            <p className="text-[11px] font-semibold text-indigo-100">Mağlubiyet / Berabere</p>
            <p className="mt-1 text-2xl font-bold text-white">
              {myStanding?.losses ?? 0}{' '}
              <span className="text-sm font-medium text-indigo-200">/ {myStanding?.draws ?? 0}</span>
            </p>
          </div>
          <div className="rounded-2xl border border-white/15 bg-white/10 px-4 py-3 backdrop-blur-xs">
            <p className="text-[11px] font-semibold text-indigo-100">Kazanma Oranın</p>
            <p className="mt-1 text-2xl font-bold text-white">
              %{Number(myStanding?.winRate || 0).toFixed(0)}
            </p>
          </div>
        </div>
      </div>

      {duelArenaLoading && !arena && (
        <LoadingSpinner message="Sınıf düello arenası yükleniyor..." />
      )}

      {duelArenaError && !arena && (
        <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-5 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h2 className="text-sm font-bold text-rose-900">Düello arenası yüklenemedi</h2>
              <p className="mt-0.5 text-xs text-rose-700">{duelArenaError}</p>
            </div>
          </div>
          <Button
            variant="secondary"
            onClick={() => dispatch(fetchClassroomDuelArena(selectedClassroomId))}
          >
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      )}

      {arena && (
        <>
          <section className="rounded-3xl border border-amber-200/90 bg-gradient-to-br from-amber-50/85 via-[#FDFCF9] to-rose-50/55 p-5 shadow-xs sm:p-6">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <span className="inline-flex items-center gap-1.5 text-xs font-bold uppercase tracking-wider text-rose-700">
                  <Flame className="h-4 w-4" />
                  Gelen Meydan Okumalar
                </span>
                <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">
                  Sana Meydan Okuyan Rakipler ({incomingChallenges.length})
                </h2>
              </div>
              {incomingChallenges.length > 0 && (
                <span className="rounded-full bg-rose-600 px-3 py-1 text-xs font-bold text-white shadow-2xs">
                  Cevap Bekleyen {incomingChallenges.length} Düello
                </span>
              )}
            </div>

            {incomingChallenges.length === 0 ? (
              <div className="mt-4 rounded-2xl border border-dashed border-amber-300/80 bg-white/80 p-5 text-center text-xs text-slate-600">
                Şu anda seni bekleyen bir meydan okuma yok. Aşağıdaki sınıf arena sıralamasından
                istediğin arkadaşına hemen meydan okuyabilirsin!
              </div>
            ) : (
              <div className="mt-4 grid grid-cols-1 gap-4 md:grid-cols-2">
                {incomingChallenges.map((duel) => (
                  <div
                    key={duel.id}
                    className="flex flex-col justify-between rounded-2xl border border-rose-200 bg-white p-5 shadow-xs transition-all hover:border-rose-300 hover:shadow-sm"
                  >
                    <div>
                      <div className="flex flex-wrap items-center justify-between gap-2">
                        <span className="inline-flex items-center gap-1 rounded-full bg-rose-50 px-2.5 py-0.5 text-xs font-bold text-rose-700">
                          <Swords className="h-3.5 w-3.5" />
                          {duel.challengerName}
                        </span>
                        <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-bold text-indigo-700">
                          <Zap className="h-3 w-3" />+{duel.stakeXp} XP
                        </span>
                      </div>

                      <h3 className="mt-3 text-base font-bold text-slate-900">{duel.topicTitle}</h3>
                      <p className="mt-1 text-xs text-slate-500">
                        Gönderim: {formatShortDateTime(duel.createdAt)}
                      </p>

                      <div className="mt-3.5 grid grid-cols-2 gap-2.5">
                        <div className="rounded-xl bg-[#FAF8F4] px-3 py-2">
                          <p className="text-[10px] font-semibold uppercase text-slate-500">
                            Rakip Skoru
                          </p>
                          <p className="mt-0.5 text-sm font-bold text-slate-900">
                            {duel.challengerScore} / {duel.questions?.length || 5} Doğru
                          </p>
                        </div>
                        <div className="rounded-xl bg-[#FAF8F4] px-3 py-2">
                          <p className="text-[10px] font-semibold uppercase text-slate-500">
                            Rakip Süresi
                          </p>
                          <p className="mt-0.5 text-sm font-bold text-slate-900">
                            {duel.challengerTimeSeconds} saniye
                          </p>
                        </div>
                      </div>
                    </div>

                    <div className="mt-4 border-t border-stone-100 pt-3.5">
                      <Button
                        onClick={() => startAcceptMatch(duel)}
                        className="w-full bg-rose-600 hover:bg-rose-700 focus-visible:ring-rose-500"
                      >
                        <Swords className="h-4 w-4" />
                        Düelloyu Kabul Et ve Geç!
                      </Button>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </section>

          <section className="rounded-3xl border border-stone-200/90 bg-white p-5 shadow-xs sm:p-6">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <div>
                <span className="inline-flex items-center gap-1.5 text-xs font-bold uppercase tracking-wider text-indigo-600">
                  <Trophy className="h-3.5 w-3.5" />
                  Sınıf Arena Sıralaması
                </span>
                <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">
                  {arena.classroomName} • Galibiyet / Mağlubiyet Tablosu
                </h2>
              </div>
              <span className="rounded-full bg-stone-100 px-3 py-1 text-xs font-semibold text-slate-600">
                {standings.length} oyuncu
              </span>
            </div>

            {standings.length === 0 ? (
              <div className="mt-4">
                <EmptyState
                  icon={Users}
                  title="Henüz sıralama verisi yok"
                  description="Sınıfta öğrenciler yer aldığında arena sıralaması burada görünecek."
                />
              </div>
            ) : (
              <div className="mt-4 overflow-x-auto">
                <table className="min-w-full divide-y divide-stone-200 text-left text-sm">
                  <thead>
                    <tr className="text-[11px] font-semibold uppercase tracking-wider text-slate-500">
                      <th className="pb-3 pr-3">Sıra</th>
                      <th className="pb-3 pr-4">Oyuncu</th>
                      <th className="pb-3 pr-4 text-right">Galibiyet</th>
                      <th className="pb-3 pr-4 text-right">Mağlubiyet</th>
                      <th className="pb-3 pr-4 text-right">Oran</th>
                      <th className="pb-3 pr-4 text-right">Lig / Seviye</th>
                      <th className="pb-3 text-right">Düello</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-stone-100">
                    {standings.map((row) => {
                      const isThroneHolder = row.rank === 1 && row.wins > 0;
                      return (
                        <tr
                          key={row.studentId}
                          className={
                            row.isCurrentUser
                              ? 'bg-indigo-50/55 font-medium'
                              : 'hover:bg-stone-50/80'
                          }
                        >
                          <td className="py-3.5 pr-3">
                            <span
                              className={`inline-flex h-7 w-7 items-center justify-center rounded-full border text-xs font-bold ${
                                row.rank === 1
                                  ? 'border-amber-300 bg-amber-50 text-amber-900'
                                  : 'border-stone-200 bg-white text-slate-600'
                              }`}
                            >
                              {row.rank}
                            </span>
                          </td>
                          <td className="py-3.5 pr-4">
                            <div className="flex flex-wrap items-center gap-1.5">
                              <span className="font-bold text-slate-900">{row.studentName}</span>
                              {row.isCurrentUser && (
                                <span className="rounded-full bg-indigo-600 px-2 py-0.5 text-[10px] font-bold text-white">
                                  Sen
                                </span>
                              )}
                              {isThroneHolder && (
                                <span className="inline-flex items-center gap-1 rounded-full border border-amber-300 bg-amber-50 px-2 py-0.5 text-[10px] font-bold text-amber-900">
                                  <Crown className="h-3 w-3 text-amber-600" />
                                  Taht Sahibi
                                </span>
                              )}
                            </div>
                          </td>
                          <td className="py-3.5 pr-4 text-right font-bold text-emerald-700">
                            {row.wins} G
                          </td>
                          <td className="py-3.5 pr-4 text-right font-semibold text-rose-600">
                            {row.losses} M
                          </td>
                          <td className="py-3.5 pr-4 text-right text-xs font-semibold text-slate-600">
                            %{Number(row.winRate || 0).toFixed(0)}
                          </td>
                          <td className="py-3.5 pr-4 text-right text-xs font-semibold text-slate-600">
                            {row.leagueDisplayName} • Sv. {row.level}
                          </td>
                          <td className="py-3.5 text-right">
                            {row.isCurrentUser ? (
                              <span className="text-xs font-medium text-slate-400">—</span>
                            ) : (
                              <button
                                type="button"
                                onClick={() => startCreateMatch(row)}
                                className="inline-flex items-center gap-1.5 rounded-xl border border-rose-200 bg-rose-50 px-3 py-1.5 text-xs font-bold text-rose-700 transition-colors hover:bg-rose-600 hover:text-white"
                              >
                                <Swords className="h-3.5 w-3.5" />
                                Meydan Oku
                              </button>
                            )}
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              </div>
            )}
          </section>

          <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
            <section className="rounded-3xl border border-stone-200/90 bg-white p-5 shadow-xs sm:p-6">
              <h2 className="flex items-center gap-2 font-serif text-lg font-semibold text-slate-900">
                <Send className="h-4 w-4 text-indigo-600" />
                Gönderdiğin Meydan Okumalar ({outgoingChallenges.length})
              </h2>
              <div className="mt-4">
                {outgoingChallenges.length === 0 ? (
                  <p className="rounded-2xl bg-[#FAF8F4] p-4 text-center text-xs text-slate-500">
                    Beklemede olan bir meydan okuman bulunmuyor.
                  </p>
                ) : (
                  <div className="space-y-3">
                    {outgoingChallenges.map((duel) => (
                      <div
                        key={duel.id}
                        className="flex flex-wrap items-center justify-between gap-2 rounded-2xl border border-stone-200 bg-[#FAF8F4] p-3.5"
                      >
                        <div>
                          <p className="text-sm font-bold text-slate-900">
                            Rakip: {duel.opponentName}
                          </p>
                          <p className="text-xs text-slate-500">{duel.topicTitle}</p>
                        </div>
                        <div className="text-right text-xs font-bold">
                          <p className="text-indigo-700">
                            {duel.challengerScore} / 5 • {duel.challengerTimeSeconds} sn
                          </p>
                          <span className="mt-1 inline-flex rounded-full bg-amber-100 px-2 py-0.5 text-[10px] text-amber-800">
                            Rakip Bekleniyor
                          </span>
                        </div>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </section>

            <section className="rounded-3xl border border-stone-200/90 bg-white p-5 shadow-xs sm:p-6">
              <h2 className="flex items-center gap-2 font-serif text-lg font-semibold text-slate-900">
                <Shield className="h-4 w-4 text-emerald-600" />
                Son Tamamlanan Düellolar ({completedDuels.length})
              </h2>
              <div className="mt-4">
                {completedDuels.length === 0 ? (
                  <p className="rounded-2xl bg-[#FAF8F4] p-4 text-center text-xs text-slate-500">
                    Bu sınıfta henüz tamamlanmış bir bilgi düellosu bulunmuyor.
                  </p>
                ) : (
                  <div className="space-y-3">
                    {completedDuels.slice(0, 6).map((duel) => (
                      <div
                        key={duel.id}
                        className="rounded-2xl border border-stone-200 bg-[#FAF8F4] p-3.5 text-xs"
                      >
                        <div className="flex flex-wrap items-center justify-between gap-2">
                          <span className="font-bold text-slate-900">
                            {duel.challengerName} ({duel.challengerScore}/5) vs{' '}
                            {duel.opponentName} ({duel.opponentScore ?? 0}/5)
                          </span>
                          {duel.winnerName ? (
                            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-100 px-2.5 py-0.5 text-[11px] font-bold text-emerald-800">
                              <Sparkles className="h-3 w-3" />
                              {duel.winnerName}
                            </span>
                          ) : (
                            <span className="rounded-full bg-amber-100 px-2.5 py-0.5 text-[11px] font-bold text-amber-800">
                              Berabere
                            </span>
                          )}
                        </div>
                        <p className="mt-1 text-[11px] text-slate-500">
                          {duel.topicTitle} • {duel.challengerTimeSeconds}sn vs{' '}
                          {duel.opponentTimeSeconds ?? 0}sn • +{duel.stakeXp} XP
                        </p>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </section>
          </div>
        </>
      )}
    </div>
  );
}

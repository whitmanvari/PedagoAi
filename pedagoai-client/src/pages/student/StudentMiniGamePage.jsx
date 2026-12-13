import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  ArrowRight,
  BookOpen,
  CheckCircle2,
  Flame,
  Gamepad2,
  Heart,
  Lightbulb,
  RotateCcw,
  Shield,
  Sparkles,
  Star,
  Trophy,
  Zap,
} from 'lucide-react';
import { fetchClassrooms } from '../../store/classroomSlice';
import { assessmentService } from '../../services/assessmentService';
import Button from '../../components/common/Button';
import GameCharacterSprite from '../../features/game/GameCharacterSprite';
import {
  buildQuizDeckFromAnswers,
  getRoundSlice,
  shuffleArray,
  THEMED_DECKS,
} from '../../features/game/gameDecks';

const MAX_HERO_ENERGY = 100;
const MISTAKE_ENERGY_COST = 15;
const COMBO_HEAL_BONUS = 5;

const VICTORY_MESSAGES = [
  'Harika odaklandın! Bulmaca Muhafızının kalkanı tamamen açıldı.',
  'Kavramlar arasındaki bağlantıları ustalıkla kurdun!',
  'Müthiş bir seri yakaladın; yeni bulmacaya hazırsın!',
];

export default function StudentMiniGamePage() {
  const dispatch = useDispatch();
  const { items: classrooms } = useSelector((state) => state.classrooms);

  const [quizDecks, setQuizDecks] = useState([]);
  const [lockedQuizCount, setLockedQuizCount] = useState(0);
  const [loadingQuizDecks, setLoadingQuizDecks] = useState(false);

  const [selectedDeckId, setSelectedDeckId] = useState(THEMED_DECKS[0].id);
  const [roundIndex, setRoundIndex] = useState(0);

  const [conceptCards, setConceptCards] = useState([]);
  const [answerCards, setAnswerCards] = useState([]);
  const [matchedIds, setMatchedIds] = useState([]);
  const [selectedConceptId, setSelectedConceptId] = useState(null);
  const [selectedAnswerId, setSelectedAnswerId] = useState(null);
  const [wrongPair, setWrongPair] = useState(null);
  const [hintedPairId, setHintedPairId] = useState(null);

  const [score, setScore] = useState(0);
  const [combo, setCombo] = useState(0);
  const [maxCombo, setMaxCombo] = useState(0);
  const [attempts, setAttempts] = useState(0);
  const [correctCount, setCorrectCount] = useState(0);
  const [hintsUsed, setHintsUsed] = useState(0);
  const [heroEnergy, setHeroEnergy] = useState(MAX_HERO_ENERGY);

  const [heroState, setHeroState] = useState('idle');
  const [guardianState, setGuardianState] = useState('idle');
  const [owlState, setOwlState] = useState('idle');
  const [beamEffect, setBeamEffect] = useState(null);
  const [owlMessage, setOwlMessage] = useState(
    'Merhaba Kaşif! Soldan bir kavram, sağdan eşleşen tanımı seçerek Muhafızın kalkanını aş.'
  );
  const [owlHighlight, setOwlHighlight] = useState(false);

  const timersRef = useRef([]);
  const autoSelectedQuizRef = useRef(false);

  const clearScheduledTimers = useCallback(() => {
    timersRef.current.forEach((timerId) => clearTimeout(timerId));
    timersRef.current = [];
  }, []);

  const scheduleTimer = useCallback((fn, delay) => {
    const id = setTimeout(() => {
      timersRef.current = timersRef.current.filter((t) => t !== id);
      fn();
    }, delay);
    timersRef.current.push(id);
    return id;
  }, []);

  useEffect(() => {
    dispatch(fetchClassrooms());
  }, [dispatch]);

  useEffect(() => {
    return () => clearScheduledTimers();
  }, [clearScheduledTimers]);

  useEffect(() => {
    const activeClassrooms = (classrooms || []).filter((c) => !c.isArchived);
    if (activeClassrooms.length === 0) {
      setQuizDecks([]);
      setLockedQuizCount(0);
      return;
    }

    let cancelled = false;
    setLoadingQuizDecks(true);

    const loadClassroomQuizDecks = async () => {
      try {
        const quizResults = await Promise.allSettled(
          activeClassrooms.map(async (cls) => {
            const res = await assessmentService.getPublishedQuizzesByClassroom(cls.id);
            return {
              classroom: cls,
              quizzes: res?.success && Array.isArray(res.data) ? res.data : [],
            };
          })
        );

        const submittedTasks = [];
        let unsubmittedCount = 0;

        for (const outcome of quizResults) {
          if (outcome.status !== 'fulfilled') continue;
          const { classroom, quizzes } = outcome.value;
          for (const quiz of quizzes) {
            if (quiz.hasCurrentStudentSubmitted) {
              submittedTasks.push({ classroom, quiz });
            } else {
              unsubmittedCount += 1;
            }
          }
        }

        const builtDecks = [];
        const submissionResults = await Promise.allSettled(
          submittedTasks.map(async ({ classroom, quiz }) => {
            const subRes = await assessmentService.getMySubmission(quiz.id);
            if (!subRes?.success || !subRes?.data?.answers) return null;
            return buildQuizDeckFromAnswers({
              quiz,
              classroomName: classroom.name,
              answers: subRes.data.answers,
            });
          })
        );

        for (const res of submissionResults) {
          if (res.status === 'fulfilled' && res.value) {
            builtDecks.push(res.value);
          }
        }

        if (!cancelled) {
          setQuizDecks(builtDecks);
          setLockedQuizCount(unsubmittedCount);
          if (builtDecks.length > 0 && !autoSelectedQuizRef.current) {
            autoSelectedQuizRef.current = true;
            setSelectedDeckId(builtDecks[0].id);
            setRoundIndex(0);
          }
        }
      } finally {
        if (!cancelled) {
          setLoadingQuizDecks(false);
        }
      }
    };

    loadClassroomQuizDecks();
    return () => {
      cancelled = true;
    };
  }, [classrooms]);

  const allDecks = useMemo(() => [...quizDecks, ...THEMED_DECKS], [quizDecks]);

  const activeDeck = useMemo(
    () => allDecks.find((d) => d.id === selectedDeckId) || THEMED_DECKS[0],
    [allDecks, selectedDeckId]
  );

  const { roundPairs, totalRounds, safeRoundIndex } = useMemo(
    () => getRoundSlice(activeDeck.pairs, roundIndex, 4),
    [activeDeck, roundIndex]
  );

  const initializeRound = useCallback(
    (pairsToLoad, deckTitle) => {
      clearScheduledTimers();
      setConceptCards(shuffleArray(pairsToLoad));
      setAnswerCards(shuffleArray(pairsToLoad));
      setMatchedIds([]);
      setSelectedConceptId(null);
      setSelectedAnswerId(null);
      setWrongPair(null);
      setHintedPairId(null);
      setScore(0);
      setCombo(0);
      setMaxCombo(0);
      setAttempts(0);
      setCorrectCount(0);
      setHintsUsed(0);
      setHeroEnergy(MAX_HERO_ENERGY);
      setHeroState('idle');
      setGuardianState('idle');
      setOwlState('idle');
      setBeamEffect(null);
      setOwlHighlight(false);
      setOwlMessage(
        `"${deckTitle}" destesi hazır! Kavramlarla doğru tanımları eşleştir, takılırsan benden ipucu iste.`
      );
    },
    [clearScheduledTimers]
  );

  useEffect(() => {
    initializeRound(roundPairs, activeDeck.title);
  }, [roundPairs, activeDeck.title, initializeRound]);

  const totalPairs = roundPairs.length;
  const remainingPairs = Math.max(0, totalPairs - matchedIds.length);
  const guardianShield =
    totalPairs > 0 ? Math.round((remainingPairs / totalPairs) * 100) : 0;
  const isVictory = totalPairs > 0 && matchedIds.length === totalPairs;
  const isDefeated = !isVictory && heroEnergy <= 0;
  const accuracy = attempts > 0 ? Math.round((correctCount / attempts) * 100) : 100;
  const earnedStars = accuracy >= 90 && hintsUsed <= 1 ? 3 : accuracy >= 70 ? 2 : 1;

  const evaluateMatch = useCallback(
    (conceptId, answerId) => {
      setAttempts((prev) => prev + 1);

      if (conceptId === answerId) {
        const nextCombo = combo + 1;
        const pointsGained = 100 * nextCombo;
        const shieldDamage = totalPairs > 0 ? Math.round(100 / totalPairs) : 25;
        const nextMatchedCount = matchedIds.length + 1;
        const willWin = nextMatchedCount >= totalPairs;

        setMatchedIds((prev) => (prev.includes(conceptId) ? prev : [...prev, conceptId]));
        setSelectedConceptId(null);
        setSelectedAnswerId(null);
        setWrongPair(null);
        if (hintedPairId === conceptId) {
          setHintedPairId(null);
        }

        setCombo(nextCombo);
        setMaxCombo((prev) => Math.max(prev, nextCombo));
        setScore((prev) => prev + pointsGained);
        setCorrectCount((prev) => prev + 1);
        if (nextCombo >= 2) {
          setHeroEnergy((prev) => Math.min(MAX_HERO_ENERGY, prev + COMBO_HEAL_BONUS));
        }

        setHeroState('attack');
        setGuardianState('hit');
        setOwlState('cheer');
        setOwlHighlight(false);
        setBeamEffect({
          key: Date.now(),
          pointsGained,
          shieldDamage,
          combo: nextCombo,
        });

        if (willWin) {
          const msg = VICTORY_MESSAGES[safeRoundIndex % VICTORY_MESSAGES.length];
          setOwlMessage(msg);
          scheduleTimer(() => {
            setHeroState('cheer');
            setGuardianState('idle');
            setOwlState('cheer');
            setBeamEffect(null);
          }, 680);
        } else {
          setOwlMessage(
            nextCombo >= 2
              ? `Süper! x${nextCombo} kombo ile +${pointsGained} puan kazandın. Muhafızın kalkanı zayıflıyor!`
              : `Doğru eşleştirme! Enerji ışını Muhafıza ulaştı (+${pointsGained} puan).`
          );
          scheduleTimer(() => {
            setHeroState('idle');
            setGuardianState('idle');
            setOwlState('idle');
            setBeamEffect(null);
          }, 700);
        }
      } else {
        const conceptObj = roundPairs.find((p) => p.id === conceptId);
        setWrongPair({ conceptId, answerId });
        setCombo(0);
        setHeroEnergy((prev) => Math.max(0, prev - MISTAKE_ENERGY_COST));
        setHeroState('hit');
        setGuardianState('attack');
        setOwlState('cheer');
        setOwlHighlight(true);
        setOwlMessage(
          conceptObj?.hint
            ? `İpucu (${conceptObj.concept}): ${conceptObj.hint}`
            : 'Tam eşleşmedi! Kartlardaki anahtar kelimeleri tekrar inceleyelim.'
        );

        scheduleTimer(() => {
          setWrongPair(null);
          setSelectedConceptId(null);
          setSelectedAnswerId(null);
          setHeroState('idle');
          setGuardianState('idle');
          setOwlState('idle');
        }, 680);
      }
    },
    [combo, hintedPairId, matchedIds.length, roundPairs, safeRoundIndex, scheduleTimer, totalPairs]
  );

  const handleSelectConcept = (id) => {
    if (isVictory || isDefeated || wrongPair || matchedIds.includes(id)) return;
    if (selectedConceptId === id) {
      setSelectedConceptId(null);
      return;
    }
    setSelectedConceptId(id);
    if (selectedAnswerId) {
      evaluateMatch(id, selectedAnswerId);
    }
  };

  const handleSelectAnswer = (id) => {
    if (isVictory || isDefeated || wrongPair || matchedIds.includes(id)) return;
    if (selectedAnswerId === id) {
      setSelectedAnswerId(null);
      return;
    }
    setSelectedAnswerId(id);
    if (selectedConceptId) {
      evaluateMatch(selectedConceptId, id);
    }
  };

  const handleRequestOwlHint = () => {
    if (isVictory || isDefeated) return;
    const unmatched = roundPairs.filter((pair) => !matchedIds.includes(pair.id));
    if (unmatched.length === 0) return;

    const target =
      (selectedConceptId && unmatched.find((p) => p.id === selectedConceptId)) || unmatched[0];

    setHintsUsed((prev) => prev + 1);
    setHintedPairId(target.id);
    setSelectedConceptId(target.id);
    setOwlState('cheer');
    setOwlHighlight(true);
    setOwlMessage(`İpucu (${target.concept}): ${target.hint}`);

    scheduleTimer(() => {
      setOwlState('idle');
    }, 1100);
  };

  const handleSelectDeck = (deckId) => {
    setSelectedDeckId(deckId);
    setRoundIndex(0);
  };

  const handleReplayRound = () => {
    initializeRound(roundPairs, activeDeck.title);
  };

  const handleNextPuzzle = () => {
    if (safeRoundIndex + 1 < totalRounds) {
      setRoundIndex((prev) => prev + 1);
      return;
    }

    const currentIdx = allDecks.findIndex((d) => d.id === activeDeck.id);
    const nextDeck = allDecks[(currentIdx + 1) % allDecks.length];
    setSelectedDeckId(nextDeck.id);
    setRoundIndex(0);
  };

  return (
    <div className="space-y-6">
      <div className="relative overflow-hidden rounded-3xl border border-indigo-200/80 bg-gradient-to-br from-[#312E81] via-[#4338CA] to-[#0F4C45] p-5 text-white shadow-sm sm:p-6">
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -right-12 -top-12 h-52 w-52 rounded-full bg-amber-300/20 blur-3xl"
        />
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -bottom-16 left-1/4 h-44 w-44 rounded-full bg-emerald-300/20 blur-3xl"
        />

        <div className="relative z-10 flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
          <div>
            <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-1 text-xs font-semibold text-amber-200 ring-1 ring-white/20">
              <Gamepad2 className="h-3.5 w-3.5" />
              Etkileşimli Öğrenme Arenası
            </span>
            <h1 className="mt-2.5 font-serif text-2xl font-semibold tracking-tight text-white sm:text-3xl">
              Kavram Muhafızı: Bulmaca Macerası
            </h1>
            <p className="mt-1 max-w-2xl text-sm text-indigo-100/90">
              Doğru kavram-tanım çiftlerini eşleştir, enerji ışınlarıyla Muhafızın kalkanını aç ve
              kombo serini büyüt!
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-2.5">
            <div
              className={`flex items-center gap-1.5 rounded-2xl border px-3.5 py-2 text-sm font-bold backdrop-blur-sm transition-all ${
                combo >= 2
                  ? 'border-amber-300/70 bg-amber-400/25 text-amber-100 shadow-sm'
                  : 'border-white/15 bg-white/10 text-indigo-100'
              }`}
            >
              <Flame
                className={`h-4 w-4 ${combo >= 2 ? 'fill-amber-300 text-amber-300' : 'text-indigo-200'}`}
              />
              <span>Kombo</span>
              <span className="rounded-lg bg-white/15 px-1.5 py-0.5 text-xs">
                x{Math.max(1, combo)}
              </span>
            </div>

            <div className="flex items-center gap-1.5 rounded-2xl border border-white/15 bg-white/10 px-3.5 py-2 text-sm font-bold text-white backdrop-blur-sm">
              <Zap className="h-4 w-4 text-amber-300" />
              <span>{score} Puan</span>
            </div>

            <button
              type="button"
              onClick={handleReplayRound}
              className="inline-flex items-center gap-1.5 rounded-2xl border border-white/20 bg-white/10 px-3 py-2 text-xs font-semibold text-white transition-colors hover:bg-white/20"
            >
              <RotateCcw className="h-3.5 w-3.5" />
              Yenile
            </button>
          </div>
        </div>
      </div>

      <section className="rounded-3xl border border-stone-200/90 bg-white/95 p-4 shadow-xs sm:p-5">
        <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
          <div className="min-w-0">
            <div className="flex flex-wrap items-center gap-2">
              <span className="text-xs font-bold uppercase tracking-wider text-slate-500">
                İçerik Kaynağı &amp; Deste Seçimi
              </span>
              {loadingQuizDecks && (
                <span className="rounded-full bg-indigo-50 px-2 py-0.5 text-[11px] font-semibold text-indigo-700">
                  Sınıf quizleri taranıyor...
                </span>
              )}
              {totalRounds > 1 && (
                <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-[11px] font-bold text-emerald-700">
                  Bulmaca {safeRoundIndex + 1} / {totalRounds}
                </span>
              )}
            </div>
            <p className="mt-0.5 text-xs text-slate-500">{activeDeck.subtitle}</p>
          </div>

          <div className="w-full sm:w-72">
            <select
              value={activeDeck.id}
              onChange={(e) => handleSelectDeck(e.target.value)}
              aria-label="Oyun destesi seç"
              className="w-full rounded-xl border border-stone-300 bg-[#FAF8F4] px-3.5 py-2 text-sm font-semibold text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            >
              {quizDecks.length > 0 && (
                <optgroup label="Sınıf Quizlerim">
                  {quizDecks.map((deck) => (
                    <option key={deck.id} value={deck.id}>
                      {deck.title} ({deck.pairs.length} kart)
                    </option>
                  ))}
                </optgroup>
              )}
              <optgroup label="Hazır Eğitim Desteleri">
                {THEMED_DECKS.map((deck) => (
                  <option key={deck.id} value={deck.id}>
                    {deck.title} ({deck.pairs.length} kart)
                  </option>
                ))}
              </optgroup>
            </select>
          </div>
        </div>

        <div className="mt-3 flex flex-wrap gap-2">
          {allDecks.map((deck) => {
            const isSelected = deck.id === activeDeck.id;
            return (
              <button
                key={deck.id}
                type="button"
                onClick={() => handleSelectDeck(deck.id)}
                className={`inline-flex items-center gap-1.5 rounded-full border px-3 py-1.5 text-xs font-semibold transition-all ${
                  isSelected
                    ? 'border-indigo-600 bg-indigo-600 text-white shadow-xs'
                    : 'border-stone-200 bg-[#FAF8F4] text-slate-700 hover:border-indigo-300 hover:bg-indigo-50/60'
                }`}
              >
                <BookOpen className="h-3.5 w-3.5" />
                <span className="max-w-[180px] truncate">{deck.title}</span>
                <span
                  className={`rounded-full px-1.5 py-0.5 text-[10px] ${
                    isSelected ? 'bg-white/20 text-white' : 'bg-white text-slate-500'
                  }`}
                >
                  {deck.sourceType === 'quiz' ? 'Quiz' : 'Tema'}
                </span>
              </button>
            );
          })}
        </div>

        {lockedQuizCount > 0 && quizDecks.length === 0 && (
          <p className="mt-3 rounded-xl border border-sky-200/80 bg-sky-50/70 px-3.5 py-2 text-xs text-sky-900">
            Sınıflarında henüz tamamlamadığın <strong>{lockedQuizCount}</strong> yayınlanmış quiz
            var. Quizi çözdüğünde kavram kartları burada otomatik açılır; şimdi hazır destelerle
            hemen oynayabilirsin.
          </p>
        )}
      </section>

      <section className="relative overflow-hidden rounded-3xl border border-stone-200/90 bg-gradient-to-b from-[#F5F3FF]/85 via-[#FDFCF9] to-[#ECFDF5]/60 p-4 shadow-sm sm:p-6">
        <div
          aria-hidden="true"
          className="brisk-grid pointer-events-none absolute inset-0 opacity-45"
        />

        <div className="relative z-10 grid grid-cols-2 items-end gap-3 sm:gap-6">
          <div className="flex flex-col items-center rounded-2xl border border-indigo-200/70 bg-white/85 p-3 shadow-2xs backdrop-blur-xs sm:p-4">
            <div className="flex w-full items-center justify-between gap-2 text-xs font-bold text-slate-800">
              <span className="truncate">Kaşif Kahraman</span>
              <span className="inline-flex shrink-0 items-center gap-1 text-emerald-700">
                <Heart className="h-3.5 w-3.5 fill-emerald-500 text-emerald-600" />
                {heroEnergy}%
              </span>
            </div>
            <div className="mt-1.5 h-2.5 w-full overflow-hidden rounded-full bg-stone-200">
              <div
                className={`h-full rounded-full transition-all duration-300 ${
                  heroEnergy > 45
                    ? 'bg-gradient-to-r from-emerald-500 to-teal-400'
                    : heroEnergy > 20
                      ? 'bg-gradient-to-r from-amber-500 to-orange-400'
                      : 'bg-rose-500'
                }`}
                style={{ width: `${heroEnergy}%` }}
              />
            </div>

            <div className="mt-3 flex items-center justify-center">
              <GameCharacterSprite
                character="kahraman"
                state={heroState}
                size="lg"
                direction="right"
              />
            </div>
          </div>

          <div className="flex flex-col items-center rounded-2xl border border-violet-200/70 bg-white/85 p-3 shadow-2xs backdrop-blur-xs sm:p-4">
            <div className="flex w-full items-center justify-between gap-2 text-xs font-bold text-slate-800">
              <span className="truncate">Bulmaca Muhafızı</span>
              <span className="inline-flex shrink-0 items-center gap-1 text-violet-700">
                <Shield className="h-3.5 w-3.5 fill-violet-200 text-violet-600" />
                {guardianShield}%
              </span>
            </div>
            <div className="mt-1.5 h-2.5 w-full overflow-hidden rounded-full bg-stone-200">
              <div
                className="h-full rounded-full bg-gradient-to-r from-violet-600 via-indigo-500 to-sky-400 transition-all duration-500"
                style={{ width: `${guardianShield}%` }}
              />
            </div>

            <div className="mt-3 flex items-center justify-center">
              <GameCharacterSprite
                character="muhafiz"
                state={guardianState}
                size="lg"
                direction="left"
              />
            </div>
          </div>

          {beamEffect && (
            <div
              key={beamEffect.key}
              aria-hidden="true"
              className="pointer-events-none absolute inset-x-[18%] top-[56%] z-20 flex -translate-y-1/2 items-center"
            >
              <div className="animate-game-beam relative h-3 w-full rounded-full bg-gradient-to-r from-indigo-400 via-amber-300 to-emerald-400 shadow-[0_0_24px_rgba(99,102,241,0.7)]">
                <span className="animate-game-orb absolute top-1/2 h-6 w-6 rounded-full bg-white shadow-[0_0_20px_rgba(250,204,21,0.95)] ring-4 ring-amber-300/80" />
              </div>
              <span className="absolute -top-9 left-1/2 -translate-x-1/2 whitespace-nowrap rounded-full bg-slate-900/90 px-3 py-1 text-xs font-bold text-amber-200 shadow-md">
                -{beamEffect.shieldDamage}% Kalkan • +{beamEffect.pointsGained} Puan
              </span>
            </div>
          )}
        </div>

        <div className="relative z-10 mt-6">
          {isVictory ? (
            <div className="animate-modal-pop rounded-3xl border border-emerald-200 bg-gradient-to-br from-emerald-50/95 via-white to-amber-50/80 p-6 text-center shadow-md sm:p-8">
              <div className="mx-auto flex items-center justify-center gap-4">
                <GameCharacterSprite character="kahraman" state="cheer" size="sm" />
                <GameCharacterSprite character="rehber" state="cheer" size="sm" />
              </div>

              <span className="mt-4 inline-flex items-center gap-1.5 rounded-full border border-emerald-200 bg-emerald-100/80 px-3 py-1 text-xs font-bold text-emerald-800">
                <Trophy className="h-3.5 w-3.5" />
                Bulmaca Tamamlandı!
              </span>

              <h2 className="mt-2.5 font-serif text-2xl font-semibold text-slate-900 sm:text-3xl">
                Muhafızın Kalkanını Aştın!
              </h2>
              <p className="mx-auto mt-1.5 max-w-lg text-sm text-slate-600">{owlMessage}</p>

              <div className="mt-4 flex items-center justify-center gap-1.5">
                {[1, 2, 3].map((starNum) => (
                  <Star
                    key={starNum}
                    className={`h-7 w-7 transition-transform ${
                      starNum <= earnedStars
                        ? 'fill-amber-400 text-amber-500 drop-shadow-xs'
                        : 'text-stone-300'
                    }`}
                  />
                ))}
              </div>

              <div className="mx-auto mt-5 grid max-w-xl grid-cols-2 gap-3 sm:grid-cols-4">
                <div className="rounded-2xl border border-stone-200 bg-white p-3">
                  <p className="text-[11px] font-semibold text-slate-500">Kazanılan Puan</p>
                  <p className="mt-1 text-xl font-bold text-indigo-700">{score}</p>
                </div>
                <div className="rounded-2xl border border-stone-200 bg-white p-3">
                  <p className="text-[11px] font-semibold text-slate-500">En Yüksek Kombo</p>
                  <p className="mt-1 text-xl font-bold text-amber-700">x{Math.max(1, maxCombo)}</p>
                </div>
                <div className="rounded-2xl border border-stone-200 bg-white p-3">
                  <p className="text-[11px] font-semibold text-slate-500">Doğruluk</p>
                  <p className="mt-1 text-xl font-bold text-emerald-700">%{accuracy}</p>
                </div>
                <div className="rounded-2xl border border-stone-200 bg-white p-3">
                  <p className="text-[11px] font-semibold text-slate-500">Alınan İpucu</p>
                  <p className="mt-1 text-xl font-bold text-slate-800">{hintsUsed}</p>
                </div>
              </div>

              <div className="mt-6 flex flex-wrap items-center justify-center gap-3">
                <Button variant="secondary" onClick={handleReplayRound}>
                  <RotateCcw className="h-4 w-4" />
                  Tekrar Oyna
                </Button>
                <Button onClick={handleNextPuzzle}>
                  Sonraki Bulmaca
                  <ArrowRight className="h-4 w-4" />
                </Button>
              </div>
            </div>
          ) : isDefeated ? (
            <div className="animate-modal-pop rounded-3xl border border-amber-200 bg-gradient-to-br from-amber-50/90 via-white to-rose-50/70 p-6 text-center shadow-sm">
              <div className="mx-auto flex justify-center">
                <GameCharacterSprite character="rehber" state="cheer" size="sm" />
              </div>
              <h2 className="mt-3 font-serif text-2xl font-semibold text-slate-900">
                Kahramanın Enerjisi Tükendi
              </h2>
              <p className="mx-auto mt-1.5 max-w-md text-sm text-slate-600">
                Endişelenme! İpuçlarını kullanarak kavramları tekrar eşleştirebilir ve muhafızın
                kalkanını bu kez rahatça aşabilirsin.
              </p>
              <div className="mt-5 flex flex-wrap items-center justify-center gap-3">
                <Button onClick={handleReplayRound}>
                  <RotateCcw className="h-4 w-4" />
                  Tekrar Oyna
                </Button>
                <Button variant="secondary" onClick={handleNextPuzzle}>
                  Farklı Bulmaca Dene
                </Button>
              </div>
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
              <div className="space-y-2.5 rounded-2xl border border-indigo-200/70 bg-white/90 p-3.5 shadow-2xs sm:p-4">
                <div className="flex items-center justify-between">
                  <h2 className="font-serif text-base font-semibold text-slate-900">
                    Kavramlar / Sorular
                  </h2>
                  <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-[11px] font-bold text-indigo-700">
                    {matchedIds.length} / {totalPairs} eşleşti
                  </span>
                </div>

                <div className="space-y-2.5">
                  {conceptCards.map((card) => {
                    const isMatched = matchedIds.includes(card.id);
                    const isSelected = selectedConceptId === card.id;
                    const isWrong = wrongPair?.conceptId === card.id;
                    const isHinted = hintedPairId === card.id && !isMatched;

                    return (
                      <button
                        key={`concept-${card.id}`}
                        type="button"
                        disabled={isMatched}
                        onClick={() => handleSelectConcept(card.id)}
                        className={`flex w-full items-start justify-between gap-3 rounded-2xl border p-3.5 text-left text-sm transition-all duration-150 ${
                          isMatched
                            ? 'cursor-default border-emerald-200 bg-emerald-50/75 text-emerald-900 opacity-75'
                            : isWrong
                              ? 'animate-game-card-shake border-rose-400 bg-rose-50 text-rose-900 ring-2 ring-rose-200'
                              : isSelected
                                ? 'border-indigo-500 bg-indigo-50 text-indigo-950 ring-2 ring-indigo-200 shadow-xs'
                                : isHinted
                                  ? 'border-amber-400 bg-amber-50/80 text-slate-900 ring-2 ring-amber-200'
                                  : 'border-stone-200 bg-[#FDFCF9] text-slate-800 hover:border-indigo-300 hover:bg-indigo-50/35'
                        }`}
                      >
                        <span className="font-semibold leading-snug">{card.concept}</span>
                        {isMatched ? (
                          <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-emerald-600" />
                        ) : isHinted ? (
                          <Lightbulb className="mt-0.5 h-4 w-4 shrink-0 text-amber-500" />
                        ) : null}
                      </button>
                    );
                  })}
                </div>
              </div>

              <div className="space-y-2.5 rounded-2xl border border-emerald-200/70 bg-white/90 p-3.5 shadow-2xs sm:p-4">
                <div className="flex items-center justify-between">
                  <h2 className="font-serif text-base font-semibold text-slate-900">
                    Tanımlar / Cevaplar
                  </h2>
                  <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-[11px] font-bold text-emerald-700">
                    Eşleştir
                  </span>
                </div>

                <div className="space-y-2.5">
                  {answerCards.map((card) => {
                    const isMatched = matchedIds.includes(card.id);
                    const isSelected = selectedAnswerId === card.id;
                    const isWrong = wrongPair?.answerId === card.id;

                    return (
                      <button
                        key={`answer-${card.id}`}
                        type="button"
                        disabled={isMatched}
                        onClick={() => handleSelectAnswer(card.id)}
                        className={`flex w-full items-start justify-between gap-3 rounded-2xl border p-3.5 text-left text-sm transition-all duration-150 ${
                          isMatched
                            ? 'cursor-default border-emerald-200 bg-emerald-50/75 text-emerald-900 opacity-75'
                            : isWrong
                              ? 'animate-game-card-shake border-rose-400 bg-rose-50 text-rose-900 ring-2 ring-rose-200'
                              : isSelected
                                ? 'border-emerald-500 bg-emerald-50 text-emerald-950 ring-2 ring-emerald-200 shadow-xs'
                                : 'border-stone-200 bg-[#FDFCF9] text-slate-700 hover:border-emerald-300 hover:bg-emerald-50/35'
                        }`}
                      >
                        <span className="leading-snug">{card.answer}</span>
                        {isMatched && (
                          <CheckCircle2 className="mt-0.5 h-4 w-4 shrink-0 text-emerald-600" />
                        )}
                      </button>
                    );
                  })}
                </div>
              </div>
            </div>
          )}
        </div>

        <div className="relative z-10 mt-6 flex flex-col items-stretch justify-between gap-4 rounded-2xl border border-amber-200/80 bg-[#FFFBEB]/90 p-4 shadow-2xs sm:flex-row sm:items-center">
          <div className="flex items-center gap-3.5">
            <GameCharacterSprite
              character="rehber"
              state={owlState}
              size="sm"
              className="shrink-0"
            />
            <div
              className={`relative rounded-2xl border bg-white px-4 py-3 text-xs leading-relaxed text-slate-700 shadow-2xs transition-colors sm:text-sm ${
                owlHighlight ? 'border-amber-400 ring-2 ring-amber-200/70' : 'border-amber-200/80'
              }`}
            >
              <p className="flex items-center gap-1.5 text-[11px] font-bold uppercase tracking-wide text-amber-700">
                <Sparkles className="h-3.5 w-3.5" />
                Bilge Baykuş Rehber
              </p>
              <p className="mt-1 font-medium text-slate-800">{owlMessage}</p>
            </div>
          </div>

          <div className="flex shrink-0 flex-wrap items-center gap-2 sm:flex-col sm:items-end">
            <Button
              variant="secondary"
              onClick={handleRequestOwlHint}
              disabled={isVictory || isDefeated || remainingPairs === 0}
              className="w-full border-amber-300 bg-white text-amber-900 hover:bg-amber-50 sm:w-auto"
            >
              <Lightbulb className="h-4 w-4 text-amber-500" />
              Baykuştan İpucu Al
            </Button>
            <Link
              to="/student/journey"
              className="inline-flex items-center gap-1 text-xs font-semibold text-indigo-700 hover:text-indigo-800"
            >
              Yolculuk &amp; Başarılara Dön
              <ArrowRight className="h-3.5 w-3.5" />
            </Link>
          </div>
        </div>
      </section>
    </div>
  );
}

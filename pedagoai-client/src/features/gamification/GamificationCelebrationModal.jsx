import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { Award, CheckCircle2, Coins, Sparkles, Trophy, X, Zap } from 'lucide-react';
import { dismissCelebration } from '../../store/gamificationSlice';
import PedagoMascot from '../../components/common/PedagoMascot';
import Button from '../../components/common/Button';

const CONFETTI_PIECES = [
  { left: '12%', delay: '0s', color: 'bg-amber-400' },
  { left: '24%', delay: '0.25s', color: 'bg-emerald-400' },
  { left: '38%', delay: '0.1s', color: 'bg-indigo-400' },
  { left: '54%', delay: '0.35s', color: 'bg-rose-400' },
  { left: '68%', delay: '0.15s', color: 'bg-sky-400' },
  { left: '82%', delay: '0.4s', color: 'bg-violet-400' },
];

export default function GamificationCelebrationModal() {
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const celebration = useSelector((state) => state.gamification.celebrationQueue[0] || null);
  const role = useSelector((state) => state.auth.role);

  useEffect(() => {
    if (!celebration) return;
    const handleKeyDown = (event) => {
      if (event.key === 'Escape') {
        dispatch(dismissCelebration());
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [celebration, dispatch]);

  if (!celebration || role !== 'Student') {
    return null;
  }

  const handleGoToJourney = () => {
    dispatch(dismissCelebration());
    navigate('/student/journey');
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
      <div
        className="fixed inset-0 bg-slate-900/45 backdrop-blur-xs"
        onClick={() => dispatch(dismissCelebration())}
        aria-hidden="true"
      />

      <div
        role="dialog"
        aria-modal="true"
        className="animate-modal-pop relative z-10 w-full max-w-md overflow-hidden rounded-3xl border border-stone-200 bg-[#FDFCF9] p-6 text-center shadow-2xl"
      >
        <div
          aria-hidden="true"
          className="pointer-events-none absolute inset-x-0 top-0 h-28 overflow-hidden"
        >
          {CONFETTI_PIECES.map((piece, idx) => (
            <span
              key={idx}
              style={{ left: piece.left, animationDelay: piece.delay }}
              className={`animate-confetti-fall absolute top-0 h-2.5 w-2.5 rounded-sm ${piece.color}`}
            />
          ))}
        </div>

        <button
          type="button"
          onClick={() => dispatch(dismissCelebration())}
          className="absolute right-4 top-4 rounded-xl p-1.5 text-slate-400 transition-colors hover:bg-stone-100 hover:text-slate-700"
          aria-label="Kutlamayı kapat"
        >
          <X className="h-5 w-5" />
        </button>

        <div className="relative z-10 flex flex-col items-center">
          <div className="flex h-28 w-28 items-center justify-center rounded-full bg-gradient-to-br from-amber-50 via-indigo-50 to-emerald-50 ring-4 ring-white shadow-sm">
            <PedagoMascot size="lg" mood="celebrating" />
          </div>

          <span className="mt-4 inline-flex items-center gap-1.5 rounded-full border border-amber-200 bg-amber-50 px-3 py-1 text-xs font-semibold text-amber-800">
            <Sparkles className="h-3.5 w-3.5 text-amber-600" />
            Başarı Kutlaması
          </span>

          <h2 className="mt-3 font-serif text-2xl font-semibold tracking-tight text-slate-900">
            {celebration.title}
          </h2>
          {celebration.subtitle && (
            <p className="mt-1.5 max-w-sm text-sm leading-relaxed text-slate-600">
              {celebration.subtitle}
            </p>
          )}

          {(celebration.xpGained > 0 || celebration.coinsGained > 0) && (
            <div className="mt-5 flex flex-wrap items-center justify-center gap-3">
              {celebration.xpGained > 0 && (
                <div className="inline-flex items-center gap-1.5 rounded-2xl border border-indigo-200 bg-indigo-50 px-4 py-2 text-sm font-bold text-indigo-700">
                  <Zap className="h-4 w-4 text-indigo-600" />
                  +{celebration.xpGained} XP
                </div>
              )}
              {celebration.coinsGained > 0 && (
                <div className="inline-flex items-center gap-1.5 rounded-2xl border border-amber-200 bg-amber-50 px-4 py-2 text-sm font-bold text-amber-800">
                  <Coins className="h-4 w-4 text-amber-600" />
                  +{celebration.coinsGained} PedagoPuan
                </div>
              )}
            </div>
          )}

          {(celebration.leveledUp || celebration.leaguePromoted) && (
            <div className="mt-4 w-full rounded-2xl border border-emerald-200 bg-emerald-50/75 px-4 py-3 text-xs font-semibold text-emerald-900">
              {celebration.leaguePromoted && (
                <p className="flex items-center justify-center gap-1.5">
                  <Trophy className="h-4 w-4 text-emerald-600" />
                  Yeni Lig: {celebration.newLeagueDisplayName}
                </p>
              )}
              {celebration.leveledUp && (
                <p className="mt-1 flex items-center justify-center gap-1.5">
                  <Award className="h-4 w-4 text-emerald-600" />
                  Yeni Seviye: Seviye {celebration.newLevel}
                </p>
              )}
            </div>
          )}

          {celebration.badges?.length > 0 && (
            <div className="mt-4 w-full rounded-2xl border border-violet-200 bg-violet-50/70 p-3.5 text-left">
              <p className="flex items-center gap-1.5 text-xs font-bold text-violet-900">
                <Award className="h-4 w-4 text-violet-600" />
                Kazanılan Yeni Rozetler
              </p>
              <div className="mt-2 flex flex-wrap gap-1.5">
                {celebration.badges.map((badgeName) => (
                  <span
                    key={badgeName}
                    className="rounded-full bg-white px-2.5 py-1 text-xs font-semibold text-violet-800 shadow-2xs ring-1 ring-violet-200"
                  >
                    {badgeName}
                  </span>
                ))}
              </div>
            </div>
          )}

          {celebration.completedQuests?.length > 0 && (
            <div className="mt-4 w-full rounded-2xl border border-emerald-200 bg-emerald-50/70 p-3.5 text-left">
              <p className="flex items-center gap-1.5 text-xs font-bold text-emerald-900">
                <CheckCircle2 className="h-4 w-4 text-emerald-600" />
                Ödül Bekleyen Tamamlanmış Görevler
              </p>
              <ul className="mt-1.5 space-y-1 text-xs text-emerald-800">
                {celebration.completedQuests.map((title) => (
                  <li key={title} className="font-medium">
                    • {title}
                  </li>
                ))}
              </ul>
            </div>
          )}

          <div className="mt-6 flex w-full flex-col gap-2 sm:flex-row">
            {celebration.completedQuests?.length > 0 && (
              <Button variant="secondary" onClick={handleGoToJourney} className="flex-1">
                <Trophy className="h-4 w-4" />
                Ödülü Topla
              </Button>
            )}
            <Button onClick={() => dispatch(dismissCelebration())} className="flex-1">
              Harika, Devam Et
            </Button>
          </div>
        </div>
      </div>
    </div>
  );
}

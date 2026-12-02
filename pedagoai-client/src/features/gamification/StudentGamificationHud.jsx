import { Link } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { Coins, Flame, Sparkles, Trophy } from 'lucide-react';
import { getLeagueMeta } from './gamificationMeta';

export default function StudentGamificationHud() {
  const { role } = useSelector((state) => state.auth);
  const { profile, profileLoading } = useSelector((state) => state.gamification);

  if (role !== 'Student') {
    return null;
  }

  if (profileLoading && !profile) {
    return (
      <div className="hidden items-center gap-2 md:flex" aria-hidden="true">
        <div className="h-8 w-28 animate-pulse rounded-full bg-stone-200/70" />
        <div className="h-8 w-16 animate-pulse rounded-full bg-stone-200/70" />
        <div className="h-8 w-16 animate-pulse rounded-full bg-stone-200/70" />
      </div>
    );
  }

  if (!profile) {
    return null;
  }

  const league = getLeagueMeta(profile.league);
  const claimableCount = (profile.activeQuests || []).filter(
    (q) => q.isCompleted && !q.isClaimed
  ).length;
  const progressPct = Math.min(100, Math.max(0, Number(profile.levelProgressPercentage || 0)));

  return (
    <Link
      to="/student/journey"
      title={`${profile.leagueDisplayName} Ligi • Seviye ${profile.level} (${profile.currentLevelXp}/${profile.nextLevelXpRequired} XP)`}
      className="group flex items-center gap-1.5 rounded-2xl border border-stone-200/90 bg-white/95 px-2.5 py-1.5 shadow-2xs transition-all hover:border-indigo-300 hover:bg-indigo-50/35 sm:gap-2.5 sm:px-3"
    >
      <div className="flex items-center gap-2">
        <span
          className={`inline-flex items-center gap-1 rounded-full border px-2 py-0.5 text-[11px] font-bold ${league.badgeClass}`}
        >
          <Trophy className="h-3 w-3" />
          <span>Sv. {profile.level}</span>
        </span>

        <div className="hidden w-20 flex-col xl:flex">
          <div className="flex items-center justify-between text-[10px] font-semibold text-slate-500">
            <span className="truncate">{profile.leagueDisplayName}</span>
            <span>{profile.totalXp} XP</span>
          </div>
          <div className="mt-0.5 h-1.5 w-full overflow-hidden rounded-full bg-stone-200/80">
            <div
              className="h-full rounded-full bg-gradient-to-r from-indigo-500 to-emerald-500 transition-all duration-300"
              style={{ width: `${progressPct}%` }}
            />
          </div>
        </div>
      </div>

      <span className="h-4 w-px bg-stone-200" aria-hidden="true" />

      <div
        className="flex items-center gap-1 text-xs font-bold text-amber-700"
        title={`Günlük seri: ${profile.currentStreak} gün (En uzun: ${profile.longestStreak} gün)`}
      >
        <Flame
          className={`h-3.5 w-3.5 ${
            profile.currentStreak > 0 ? 'fill-orange-400 text-orange-500' : 'text-slate-400'
          }`}
        />
        <span>{profile.currentStreak}</span>
      </div>

      <span className="h-4 w-px bg-stone-200" aria-hidden="true" />

      <div
        className="flex items-center gap-1 text-xs font-bold text-amber-800"
        title="PedagoPuan bakiyen"
      >
        <Coins className="h-3.5 w-3.5 text-amber-500" />
        <span>{profile.coins}</span>
      </div>

      {claimableCount > 0 && (
        <span
          className="inline-flex items-center gap-0.5 rounded-full bg-emerald-600 px-1.5 py-0.5 text-[10px] font-bold text-white shadow-2xs"
          title={`${claimableCount} görev ödülü seni bekliyor`}
        >
          <Sparkles className="h-2.5 w-2.5" />
          {claimableCount}
        </span>
      )}
    </Link>
  );
}

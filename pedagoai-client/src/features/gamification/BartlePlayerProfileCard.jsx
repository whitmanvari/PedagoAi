import { Link } from 'react-router-dom';
import { ArrowRight, Compass, Flame, Swords, Trophy, Users } from 'lucide-react';

const clampPercent = (value) => Math.max(8, Math.min(100, Math.round(value)));

export default function BartlePlayerProfileCard({ profile }) {
  if (!profile) return null;

  const badges = profile.badges || [];
  const quests = profile.activeQuests || [];
  const rewards = profile.rewards || [];
  const transactions = profile.recentTransactions || [];

  const earnedBadges = profile.earnedBadgeCount ?? badges.filter((b) => b.isEarned).length;
  const totalBadges = Math.max(1, profile.totalBadgeCount ?? badges.length ?? 1);
  const completedQuests = quests.filter((q) => q.isCompleted).length;
  const unlockedRewards = rewards.filter((r) => r.isUnlocked).length;

  const socraticEvents = transactions.filter(
    (t) => t.sourceType === 'SocraticInteraction' || t.sourceType === 'MisconceptionReview'
  ).length;
  const duelWinsFromTx = transactions.filter((t) => t.sourceType === 'DuelVictory').length;
  const hasDuelBadge = badges.some((b) => b.code === 'DUEL_CHAMPION' && b.isEarned);
  const teacherBonusEvents = transactions.filter((t) => t.sourceType === 'TeacherBonus').length;

  const achieverScore = clampPercent(
    (earnedBadges / totalBadges) * 55 +
      Math.min(1, (profile.level || 1) / 8) * 30 +
      Math.min(1, completedQuests / Math.max(1, quests.length)) * 15
  );

  const explorerScore = clampPercent(
    Math.min(1, unlockedRewards / Math.max(1, rewards.length)) * 45 +
      Math.min(1, socraticEvents / 5) * 40 +
      (profile.hasCompletedOnboarding ? 15 : 0)
  );

  const socializerScore = clampPercent(
    Math.min(1, (profile.longestStreak || 0) / 7) * 50 +
      Math.min(1, (profile.currentStreak || 0) / 5) * 25 +
      Math.min(1, teacherBonusEvents / 3) * 25
  );

  const killerScore = clampPercent(
    Math.min(1, duelWinsFromTx / 4) * 60 +
      (hasDuelBadge ? 25 : 0) +
      Math.min(1, (profile.totalXp || 0) / 1000) * 15
  );

  const dimensions = [
    {
      key: 'achiever',
      title: 'Başarıcı',
      subtitle: 'Rozet, seviye ve görev ustalığı',
      score: achieverScore,
      metric: `${earnedBadges}/${totalBadges} rozet • Sv. ${profile.level ?? 1}`,
      icon: Trophy,
      iconClass: 'bg-amber-100 text-amber-800',
      barClass: 'bg-amber-500',
      cardClass: 'border-amber-200/80 bg-amber-50/40',
      to: '/student/progress',
      cta: 'Gelişimi Gör',
    },
    {
      key: 'explorer',
      title: 'Kaşif',
      subtitle: 'Sokratik sorgulama & gardırop keşfi',
      score: explorerScore,
      metric: `${unlockedRewards} ödül açıldı • ${socraticEvents} keşif adımı`,
      icon: Compass,
      iconClass: 'bg-emerald-100 text-emerald-700',
      barClass: 'bg-emerald-500',
      cardClass: 'border-emerald-200/80 bg-emerald-50/40',
      to: '/student/socratic',
      cta: 'Sokratik Keşif',
    },
    {
      key: 'socializer',
      title: 'Sosyalleşici',
      subtitle: 'Sınıf içi etkileşim ve istikrarlı seri',
      score: socializerScore,
      metric: `${profile.currentStreak ?? 0} gün seri • Rekor ${profile.longestStreak ?? 0}g`,
      icon: Users,
      iconClass: 'bg-sky-100 text-sky-700',
      barClass: 'bg-sky-500',
      cardClass: 'border-sky-200/80 bg-sky-50/40',
      to: '/student/classrooms',
      cta: 'Sınıflarım',
    },
    {
      key: 'killer',
      title: 'Rekabetçi',
      subtitle: '1v1 bilgi düellosu & arena mücadelesi',
      score: killerScore,
      metric: `${duelWinsFromTx} son galibiyet${hasDuelBadge ? ' • Şampiyon' : ''}`,
      icon: Swords,
      iconClass: 'bg-rose-100 text-rose-700',
      barClass: 'bg-rose-500',
      cardClass: 'border-rose-200/80 bg-rose-50/40',
      to: '/student/duels',
      cta: 'Düello Arenası',
    },
  ];

  const dominant = [...dimensions].sort((a, b) => b.score - a.score)[0];

  return (
    <section className="rounded-3xl border border-stone-200/90 bg-white/95 p-6 shadow-xs">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <span className="inline-flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wider text-indigo-600">
            <Flame className="h-3.5 w-3.5" />
            Bartle 4 Oyuncu Profili
          </span>
          <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">
            Öğrenme Tarzın ve 4 Boyutlu İlerlemen
          </h2>
          <p className="mt-0.5 text-xs text-slate-500">
            Başarıcı, Kaşif, Sosyalleşici ve Rekabetçi boyutlarındaki güncel dengen.
          </p>
        </div>

        {dominant && (
          <span className="inline-flex items-center gap-1.5 rounded-full border border-indigo-200 bg-indigo-50 px-3 py-1 text-xs font-bold text-indigo-800">
            Öne Çıkan Profil: {dominant.title} (%{dominant.score})
          </span>
        )}
      </div>

      <div className="mt-5 grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {dimensions.map((item) => {
          const Icon = item.icon;
          return (
            <div
              key={item.key}
              className={`flex flex-col justify-between rounded-2xl border p-4 ${item.cardClass}`}
            >
              <div>
                <div className="flex items-center justify-between gap-2">
                  <span
                    className={`flex h-9 w-9 items-center justify-center rounded-xl ${item.iconClass}`}
                  >
                    <Icon className="h-4.5 w-4.5" />
                  </span>
                  <span className="text-sm font-extrabold text-slate-900">%{item.score}</span>
                </div>

                <h3 className="mt-3 text-sm font-bold text-slate-900">{item.title}</h3>
                <p className="mt-0.5 text-xs text-slate-600">{item.subtitle}</p>

                <div className="mt-3 h-2 w-full overflow-hidden rounded-full bg-white/90 ring-1 ring-stone-200/70">
                  <div
                    className={`h-full rounded-full transition-all duration-500 ${item.barClass}`}
                    style={{ width: `${item.score}%` }}
                  />
                </div>

                <p className="mt-2 text-[11px] font-semibold text-slate-600">{item.metric}</p>
              </div>

              <div className="mt-3 border-t border-stone-200/60 pt-2.5">
                <Link
                  to={item.to}
                  className="inline-flex items-center gap-1 text-xs font-bold text-indigo-700 hover:text-indigo-800"
                >
                  {item.cta}
                  <ArrowRight className="h-3.5 w-3.5" />
                </Link>
              </div>
            </div>
          );
        })}
      </div>
    </section>
  );
}

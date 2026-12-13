import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  Award,
  Check,
  CheckCircle2,
  Clock,
  Coins,
  Flame,
  Gift,
  Lock,
  RefreshCw,
  SlidersHorizontal,
  Sparkles,
  Trophy,
  Zap,
} from 'lucide-react';
import {
  claimStudentQuest,
  equipGamificationReward,
  fetchMyGamificationProfile,
  unlockGamificationReward,
} from '../../store/gamificationSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import PedagoMascot from '../../components/common/PedagoMascot';
import GamificationOnboardingModal from '../../features/gamification/GamificationOnboardingModal';
import BartlePlayerProfileCard from '../../features/gamification/BartlePlayerProfileCard';
import MiniGameInviteBanner from '../../features/game/MiniGameInviteBanner';
import {
  getBadgeVisual,
  getLeagueMeta,
  LEAGUE_TIERS,
  REWARD_CATEGORY_META,
  TRANSACTION_SOURCE_LABELS,
} from '../../features/gamification/gamificationMeta';

const formatDateShort = (value) => {
  if (!value) return '';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
};

const formatDateTime = (value) => {
  if (!value) return '';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  });
};

export default function StudentGamificationPage() {
  const dispatch = useDispatch();
  const {
    profile,
    profileLoading,
    profileError,
    actionLoading,
    activeActionId,
  } = useSelector((state) => state.gamification);

  const [questFilter, setQuestFilter] = useState('All');
  const [rewardFilter, setRewardFilter] = useState('All');
  const [preferencesOpen, setPreferencesOpen] = useState(false);

  useEffect(() => {
    dispatch(fetchMyGamificationProfile());
  }, [dispatch]);

  const handleClaimQuest = async (quest) => {
    const result = await dispatch(
      claimStudentQuest({
        studentQuestId: quest.studentQuestId,
        questTitle: quest.title,
      })
    );

    if (claimStudentQuest.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: result.payload?.message || `"${quest.title}" ödülü toplandı!`,
        })
      );
    } else {
      dispatch(
        addToast({
          type: 'error',
          message: result.payload?.message || 'Görev ödülü toplanamadı.',
        })
      );
    }
  };

  const handleUnlockReward = async (item) => {
    const result = await dispatch(unlockGamificationReward(item.rewardItemId));
    if (unlockGamificationReward.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: result.payload?.message || `"${item.name}" başarıyla açıldı!`,
        })
      );
    } else {
      dispatch(
        addToast({
          type: 'error',
          message: result.payload?.message || 'Ödül açılamadı.',
        })
      );
    }
  };

  const handleEquipReward = async (item) => {
    const result = await dispatch(equipGamificationReward(item.rewardItemId));
    if (equipGamificationReward.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: result.payload?.message || `"${item.name}" profilinde etkinleştirildi.`,
        })
      );
    } else {
      dispatch(
        addToast({
          type: 'error',
          message: result.payload?.message || 'Ödül kuşanılamadı.',
        })
      );
    }
  };

  if (profileLoading && !profile) {
    return <LoadingSpinner message="Yolculuk ve başarı verilerin yükleniyor..." />;
  }

  if (profileError && !profile) {
    return (
      <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-6 sm:flex-row sm:items-center">
        <div className="flex items-start gap-3">
          <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
          <div>
            <h2 className="text-base font-bold text-rose-900">Yolculuk verilerin yüklenemedi</h2>
            <p className="mt-1 text-sm text-rose-700">{profileError}</p>
          </div>
        </div>
        <Button variant="secondary" onClick={() => dispatch(fetchMyGamificationProfile())}>
          <RefreshCw className="h-4 w-4" />
          Tekrar Dene
        </Button>
      </div>
    );
  }

  if (!profile) {
    return null;
  }

  const activeLeague = getLeagueMeta(profile.league);
  const currentLeagueIndex = Math.max(
    0,
    LEAGUE_TIERS.findIndex((tier) => tier.key === activeLeague.key)
  );
  const nextLeague = LEAGUE_TIERS[currentLeagueIndex + 1] || null;
  const xpToNextLevel = Math.max(
    0,
    (profile.nextLevelXpRequired || 0) - (profile.currentLevelXp || 0)
  );
  const xpToNextLeague = nextLeague ? Math.max(0, nextLeague.minXp - (profile.totalXp || 0)) : 0;

  const activeQuests = profile.activeQuests || [];
  const filteredQuests =
    questFilter === 'All'
      ? activeQuests
      : activeQuests.filter((q) => q.period === questFilter);
  const claimableQuestsCount = activeQuests.filter((q) => q.isCompleted && !q.isClaimed).length;

  const badges = profile.badges || [];
  const rewards = profile.rewards || [];
  const filteredRewards =
    rewardFilter === 'All'
      ? rewards
      : rewards.filter((r) => r.category === rewardFilter);
  const transactions = profile.recentTransactions || [];

  return (
    <div className="space-y-8">
      <div className="relative overflow-hidden rounded-3xl border border-indigo-200/70 bg-gradient-to-br from-[#1E1B4B] via-[#312E81] to-[#0F4C45] p-6 text-white shadow-sm sm:p-7">
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -right-12 -top-12 h-64 w-64 rounded-full bg-amber-300/20 blur-3xl"
        />
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -bottom-16 left-1/3 h-48 w-48 rounded-full bg-emerald-300/15 blur-3xl"
        />

        <div className="relative z-10 flex flex-col gap-6 lg:flex-row lg:items-center lg:justify-between">
          <div className="flex flex-col items-start gap-5 sm:flex-row sm:items-center">
            <div className="flex h-28 w-28 shrink-0 items-center justify-center rounded-3xl border border-white/20 bg-white/10 backdrop-blur-sm shadow-inner">
              <PedagoMascot size="lg" mood="happy" />
            </div>

            <div>
              <div className="flex flex-wrap items-center gap-2">
                <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-1 text-xs font-semibold text-amber-200 ring-1 ring-white/20">
                  <Trophy className="h-3.5 w-3.5" />
                  {profile.leagueDisplayName} Ligi
                </span>
                <span className="inline-flex items-center gap-1 rounded-full bg-emerald-400/20 px-3 py-1 text-xs font-semibold text-emerald-100 ring-1 ring-emerald-300/25">
                  Seviye {profile.level} • {profile.title}
                </span>
              </div>

              <h1 className="mt-3 font-serif text-3xl font-semibold tracking-tight text-white">
                Öğrenme Yolculuğum &amp; Başarılarım
              </h1>
              <p className="mt-1.5 max-w-2xl text-sm leading-relaxed text-indigo-100/90">
                Quiz tamamlama, Sokratik sorgulama ve kavram yanılgısı incelemelerinle XP kazan;
                görev ödüllerini toplayarak maskotunu ve profilini özelleştir.
              </p>

              <div className="mt-4 max-w-md">
                <div className="flex items-center justify-between text-xs font-semibold text-indigo-100">
                  <span>
                    Seviye {profile.level ?? 1} İlerlemesi ({profile.currentLevelXp ?? 0} /{' '}
                    {profile.nextLevelXpRequired ?? 100} XP)
                  </span>
                  <span>%{Number(profile.levelProgressPercentage || 0).toFixed(0)}</span>
                </div>
                <div className="mt-1.5 h-2.5 w-full overflow-hidden rounded-full bg-white/15">
                  <div
                    className="h-full rounded-full bg-gradient-to-r from-amber-300 via-emerald-300 to-sky-300 transition-all duration-500"
                    style={{
                      width: `${Math.min(100, Math.max(0, Number(profile.levelProgressPercentage || 0)))}%`,
                    }}
                  />
                </div>
                <p className="mt-1.5 text-xs text-indigo-100/80">
                  Seviye {(profile.level ?? 1) + 1} için <strong>{xpToNextLevel} XP</strong> kaldı.
                </p>
              </div>
            </div>
          </div>

          <div className="flex flex-col gap-3 sm:flex-row lg:flex-col lg:items-end">
            <div className="grid grid-cols-3 gap-2.5 sm:gap-3">
              <div className="rounded-2xl border border-white/15 bg-white/10 px-3.5 py-2.5 text-center backdrop-blur-sm">
                <p className="flex items-center justify-center gap-1 text-[11px] font-semibold text-indigo-100">
                  <Zap className="h-3.5 w-3.5 text-amber-300" />
                  Toplam XP
                </p>
                <p className="mt-1 text-xl font-bold text-white">{profile.totalXp}</p>
              </div>
              <div className="rounded-2xl border border-white/15 bg-white/10 px-3.5 py-2.5 text-center backdrop-blur-sm">
                <p className="flex items-center justify-center gap-1 text-[11px] font-semibold text-indigo-100">
                  <Coins className="h-3.5 w-3.5 text-amber-300" />
                  PedagoPuan
                </p>
                <p className="mt-1 text-xl font-bold text-white">{profile.coins}</p>
              </div>
              <div className="rounded-2xl border border-white/15 bg-white/10 px-3.5 py-2.5 text-center backdrop-blur-sm">
                <p className="flex items-center justify-center gap-1 text-[11px] font-semibold text-indigo-100">
                  <Flame className="h-3.5 w-3.5 text-orange-300" />
                  Seri
                </p>
                <p className="mt-1 text-xl font-bold text-white">{profile.currentStreak}g</p>
                <p className="text-[10px] text-indigo-200/80">Rekor: {profile.longestStreak}g</p>
              </div>
            </div>

            <button
              type="button"
              onClick={() => setPreferencesOpen(true)}
              className="inline-flex items-center justify-center gap-1.5 rounded-xl border border-white/20 bg-white/10 px-3.5 py-2 text-xs font-semibold text-white transition-colors hover:bg-white/20"
            >
              <SlidersHorizontal className="h-3.5 w-3.5" />
              Öğrenme Tercihlerini Güncelle
            </button>
          </div>
        </div>
      </div>

      <BartlePlayerProfileCard profile={profile} />

      <MiniGameInviteBanner compact />

      <section className="rounded-3xl border border-stone-200/90 bg-white/95 p-6 shadow-xs">
        <div className="flex flex-wrap items-start justify-between gap-3">
          <div>
            <span className="inline-flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wider text-indigo-600">
              <Trophy className="h-3.5 w-3.5" />
              Lig &amp; Seviye Yolu
            </span>
            <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">
              {nextLeague
                ? `${nextLeague.displayName} Ligine ${xpToNextLeague} XP Kaldı`
                : 'Zirve Ligindesin: Efsane!'}
            </h2>
          </div>
          <span
            className={`inline-flex items-center gap-1.5 rounded-full border px-3 py-1 text-xs font-bold ${activeLeague.badgeClass}`}
          >
            Mevcut Lig: {profile.leagueDisplayName}
          </span>
        </div>

        <div className="mt-6 grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {LEAGUE_TIERS.map((tier, index) => {
            const Icon = tier.icon;
            const isCompleted = index < currentLeagueIndex;
            const isCurrent = index === currentLeagueIndex;
            const isLocked = index > currentLeagueIndex;

            let tierProgress = 0;
            if (isCompleted) {
              tierProgress = 100;
            } else if (isCurrent) {
              if (!tier.nextXp) {
                tierProgress = 100;
              } else {
                const span = tier.nextXp - tier.minXp;
                tierProgress = Math.min(
                  100,
                  Math.max(0, Math.round((((profile.totalXp || 0) - tier.minXp) / span) * 100))
                );
              }
            }

            return (
              <div
                key={tier.key}
                className={`relative rounded-2xl border p-4 transition-all ${
                  isCurrent
                    ? `border-indigo-300 ${tier.softBg} ring-2 ${tier.ringClass} shadow-xs`
                    : isCompleted
                      ? 'border-emerald-200 bg-emerald-50/40'
                      : 'border-stone-200 bg-stone-50/60 opacity-80'
                }`}
              >
                <div className="flex items-center justify-between gap-2">
                  <span
                    className={`flex h-10 w-10 items-center justify-center rounded-xl border ${
                      isLocked
                        ? 'border-stone-200 bg-white text-slate-400'
                        : `${tier.badgeClass}`
                    }`}
                  >
                    <Icon className="h-5 w-5" />
                  </span>
                  {isCompleted && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-emerald-100 px-2.5 py-0.5 text-[11px] font-bold text-emerald-700">
                      <Check className="h-3 w-3" />
                      Tamamlandı
                    </span>
                  )}
                  {isCurrent && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-indigo-600 px-2.5 py-0.5 text-[11px] font-bold text-white">
                      Aktif Lig
                    </span>
                  )}
                  {isLocked && (
                    <span className="inline-flex items-center gap-1 rounded-full bg-stone-200/80 px-2.5 py-0.5 text-[11px] font-semibold text-slate-500">
                      <Lock className="h-3 w-3" />
                      {tier.minXp} XP
                    </span>
                  )}
                </div>

                <h3 className="mt-3 text-base font-bold text-slate-900">{tier.displayName}</h3>
                <p className="mt-1 text-xs leading-relaxed text-slate-600">{tier.tagline}</p>

                <div className="mt-3.5">
                  <div className="flex items-center justify-between text-[11px] font-semibold text-slate-500">
                    <span>{tier.minXp} XP</span>
                    <span>{tier.nextXp ? `${tier.nextXp} XP` : '1500+ XP'}</span>
                  </div>
                  <div className="mt-1 h-1.5 w-full overflow-hidden rounded-full bg-stone-200">
                    <div
                      className={`h-full rounded-full transition-all duration-500 ${
                        isLocked ? 'bg-stone-300' : tier.accentBg
                      }`}
                      style={{ width: `${tierProgress}%` }}
                    />
                  </div>
                </div>
              </div>
            );
          })}
        </div>
      </section>

      <section className="space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <div className="flex items-center gap-2">
              <h2 className="font-serif text-xl font-semibold text-slate-900">
                Günlük &amp; Haftalık Görevler
              </h2>
              {claimableQuestsCount > 0 && (
                <span className="inline-flex items-center gap-1 rounded-full bg-emerald-600 px-2.5 py-0.5 text-xs font-bold text-white">
                  <Gift className="h-3.5 w-3.5" />
                  {claimableQuestsCount} ödül hazır
                </span>
              )}
            </div>
            <p className="mt-0.5 text-xs text-slate-500">
              Düzenli öğrenme alışkanlığı kazanmak için görevleri tamamla ve ödüllerini topla.
            </p>
          </div>

          <div className="inline-flex rounded-xl border border-stone-200 bg-white p-1">
            {[
              { id: 'All', label: 'Tümü' },
              { id: 'Daily', label: 'Günlük' },
              { id: 'Weekly', label: 'Haftalık' },
            ].map((tab) => (
              <button
                key={tab.id}
                type="button"
                onClick={() => setQuestFilter(tab.id)}
                className={`rounded-lg px-3 py-1.5 text-xs font-semibold transition-colors ${
                  questFilter === tab.id
                    ? 'bg-slate-900 text-white'
                    : 'text-slate-600 hover:bg-stone-100'
                }`}
              >
                {tab.label}
              </button>
            ))}
          </div>
        </div>

        {filteredQuests.length === 0 ? (
          <EmptyState
            icon={Gift}
            title="Bu kategoride aktif görev bulunamadı"
            description="Yeni günlük veya haftalık görevler otomatik olarak tanımlanacaktır."
          />
        ) : (
          <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
            {filteredQuests.map((quest) => {
              const isClaimable = quest.isCompleted && !quest.isClaimed;
              const isBusy = actionLoading && activeActionId === quest.studentQuestId;
              const pct = Math.min(100, Math.max(0, Number(quest.progressPercentage || 0)));

              return (
                <div
                  key={quest.studentQuestId}
                  className={`flex flex-col justify-between rounded-2xl border p-5 transition-all ${
                    isClaimable
                      ? 'border-emerald-300 bg-gradient-to-br from-emerald-50/80 via-white to-[#FDFCF9] shadow-sm'
                      : quest.isClaimed
                        ? 'border-stone-200 bg-stone-50/70'
                        : 'border-stone-200/90 bg-white shadow-2xs'
                  }`}
                >
                  <div>
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <span
                        className={`rounded-full px-2.5 py-0.5 text-[11px] font-bold ${
                          quest.period === 'Daily'
                            ? 'bg-sky-50 text-sky-700 ring-1 ring-sky-200'
                            : 'bg-violet-50 text-violet-700 ring-1 ring-violet-200'
                        }`}
                      >
                        {quest.period === 'Daily' ? 'Günlük Görev' : 'Haftalık Görev'}
                      </span>

                      <div className="flex items-center gap-2 text-xs font-bold">
                        <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2 py-0.5 text-indigo-700">
                          <Zap className="h-3 w-3" />+{quest.xpReward} XP
                        </span>
                        <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2 py-0.5 text-amber-800">
                          <Coins className="h-3 w-3" />+{quest.coinReward}
                        </span>
                      </div>
                    </div>

                    <h3 className="mt-3 text-base font-bold text-slate-900">{quest.title}</h3>
                    <p className="mt-1 text-xs leading-relaxed text-slate-600">{quest.description}</p>

                    <div className="mt-4">
                      <div className="flex items-center justify-between text-xs font-semibold text-slate-600">
                        <span>İlerleme</span>
                        <span>
                          {quest.currentCount} / {quest.targetCount}
                        </span>
                      </div>
                      <div className="mt-1.5 h-2 w-full overflow-hidden rounded-full bg-stone-200/80">
                        <div
                          className={`h-full rounded-full transition-all duration-500 ${
                            quest.isCompleted
                              ? 'bg-emerald-500'
                              : 'bg-gradient-to-r from-indigo-500 to-sky-500'
                          }`}
                          style={{ width: `${pct}%` }}
                        />
                      </div>
                    </div>
                  </div>

                  <div className="mt-4 flex items-center justify-between border-t border-stone-200/70 pt-3.5">
                    {quest.isClaimed ? (
                      <span className="inline-flex items-center gap-1.5 text-xs font-semibold text-emerald-700">
                        <CheckCircle2 className="h-4 w-4" />
                        Ödül Toplandı
                        {quest.claimedAt && (
                          <span className="font-normal text-slate-400">
                            • {formatDateShort(quest.claimedAt)}
                          </span>
                        )}
                      </span>
                    ) : isClaimable ? (
                      <Button
                        onClick={() => handleClaimQuest(quest)}
                        loading={isBusy}
                        disabled={actionLoading && !isBusy}
                        className="animate-quest-claim w-full bg-emerald-600 hover:bg-emerald-700 focus-visible:ring-emerald-500"
                      >
                        <Gift className="h-4 w-4" />
                        Ödülü Topla (+{quest.xpReward} XP, +{quest.coinReward} Puan)
                      </Button>
                    ) : (
                      <span className="inline-flex items-center gap-1.5 text-xs font-medium text-slate-500">
                        <Clock className="h-3.5 w-3.5 text-slate-400" />
                        Tamamlamak için {Math.max(0, quest.targetCount - quest.currentCount)} adım
                        kaldı
                      </span>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </section>

      <section className="space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="font-serif text-xl font-semibold text-slate-900">Rozet Vitrini</h2>
            <p className="mt-0.5 text-xs text-slate-500">
              Başarılarını simgeleyen rozetler. Kilitli rozetlerin koşullarını inceleyerek hedef
              belirleyebilirsin.
            </p>
          </div>
          <span className="inline-flex items-center gap-1.5 rounded-full border border-indigo-200 bg-indigo-50 px-3 py-1 text-xs font-bold text-indigo-700">
            <Award className="h-3.5 w-3.5" />
            {profile.earnedBadgeCount} / {profile.totalBadgeCount} Rozet Açıldı
          </span>
        </div>

        {badges.length === 0 ? (
          <EmptyState
            icon={Award}
            title="Henüz rozet tanımlı değil"
            description="Yeni rozetler eklendiğinde burada listelenecektir."
          />
        ) : (
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {badges.map((badge) => {
              const visual = getBadgeVisual(badge.iconKey);
              const Icon = visual.icon;

              return (
                <div
                  key={badge.badgeId}
                  className={`flex flex-col justify-between rounded-2xl border p-5 transition-all ${
                    badge.isEarned
                      ? `${visual.cardClass} shadow-xs`
                      : 'border-dashed border-stone-300 bg-stone-50/70 opacity-75'
                  }`}
                >
                  <div>
                    <div className="flex items-start justify-between gap-2">
                      <span
                        className={`flex h-11 w-11 items-center justify-center rounded-2xl ${
                          badge.isEarned ? visual.tone : 'bg-stone-200/80 text-slate-400'
                        }`}
                      >
                        <Icon className="h-5 w-5" />
                      </span>

                      {badge.isEarned ? (
                        <span className="inline-flex items-center gap-1 rounded-full bg-emerald-100 px-2.5 py-0.5 text-[11px] font-bold text-emerald-700">
                          <CheckCircle2 className="h-3 w-3" />
                          Kazanıldı
                        </span>
                      ) : (
                        <span className="inline-flex items-center gap-1 rounded-full bg-stone-200/80 px-2.5 py-0.5 text-[11px] font-semibold text-slate-500">
                          <Lock className="h-3 w-3" />
                          Kilitli
                        </span>
                      )}
                    </div>

                    <div className="mt-3 flex items-center gap-2">
                      <h3 className="text-sm font-bold text-slate-900">{badge.name}</h3>
                      <span className="rounded-full bg-white/80 px-2 py-0.5 text-[10px] font-semibold text-slate-500 ring-1 ring-stone-200/80">
                        {badge.category}
                      </span>
                    </div>

                    <p className="mt-1.5 text-xs leading-relaxed text-slate-600">
                      {badge.description}
                    </p>
                  </div>

                  <div className="mt-4 flex items-center justify-between border-t border-stone-200/60 pt-3 text-[11px] font-semibold">
                    <span className="text-slate-500">
                      {badge.isEarned && badge.earnedAt
                        ? formatDateShort(badge.earnedAt)
                        : 'Kazanma bonusu:'}
                    </span>
                    <span className="text-indigo-700">
                      +{badge.xpBonus ?? 0} XP • +{badge.coinBonus ?? 0} Puan
                    </span>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </section>

      <section className="space-y-4">
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <h2 className="font-serif text-xl font-semibold text-slate-900">
              Maskot Gardırobu &amp; Ödül Vitrini
            </h2>
            <p className="mt-0.5 text-xs text-slate-500">
              Biriktirdiğin PedagoPuanlarla yeni maskot temaları, aksesuarlar ve profil çerçeveleri
              aç.
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-2">
            <span className="inline-flex items-center gap-1.5 rounded-full border border-amber-200 bg-amber-50 px-3 py-1.5 text-xs font-bold text-amber-800">
              <Coins className="h-3.5 w-3.5 text-amber-600" />
              Bakiye: {profile.coins} PedagoPuan
            </span>

            <div className="inline-flex rounded-xl border border-stone-200 bg-white p-1">
              {[
                { id: 'All', label: 'Tümü' },
                { id: 'MascotTheme', label: 'Tema' },
                { id: 'Accessory', label: 'Aksesuar' },
                { id: 'ProfileFrame', label: 'Çerçeve' },
              ].map((tab) => (
                <button
                  key={tab.id}
                  type="button"
                  onClick={() => setRewardFilter(tab.id)}
                  className={`rounded-lg px-2.5 py-1 text-xs font-semibold transition-colors ${
                    rewardFilter === tab.id
                      ? 'bg-slate-900 text-white'
                      : 'text-slate-600 hover:bg-stone-100'
                  }`}
                >
                  {tab.label}
                </button>
              ))}
            </div>
          </div>
        </div>

        {filteredRewards.length === 0 ? (
          <EmptyState
            icon={Sparkles}
            title="Bu kategoride ödül bulunmuyor"
            description="Diğer kategorileri seçerek mevcut ödül öğelerini inceleyebilirsin."
          />
        ) : (
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {filteredRewards.map((item) => {
              const catMeta = REWARD_CATEGORY_META[item.category] || {
                label: item.category,
                badgeClass: 'bg-slate-50 text-slate-700 border-slate-200',
              };
              const isBusy = actionLoading && activeActionId === item.rewardItemId;

              const previewTheme =
                item.category === 'MascotTheme'
                  ? item.previewKey
                  : profile.selectedMascotTheme || 'default';
              const previewAccessory =
                item.category === 'Accessory'
                  ? item.previewKey
                  : profile.equippedAccessoryKey || null;
              const previewFrame =
                item.category === 'ProfileFrame'
                  ? item.previewKey
                  : profile.equippedFrameKey || null;

              return (
                <div
                  key={item.rewardItemId}
                  className={`flex flex-col justify-between rounded-2xl border p-5 transition-all ${
                    item.isEquipped
                      ? 'border-indigo-400 bg-gradient-to-br from-indigo-50/70 via-white to-[#FDFCF9] ring-2 ring-indigo-100 shadow-xs'
                      : item.isUnlocked
                        ? 'border-emerald-200 bg-white shadow-2xs'
                        : 'border-stone-200/90 bg-white shadow-2xs'
                  }`}
                >
                  <div>
                    <div className="flex items-center justify-between gap-2">
                      <span
                        className={`rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${catMeta.badgeClass}`}
                      >
                        {catMeta.label}
                      </span>
                      {item.isEquipped ? (
                        <span className="inline-flex items-center gap-1 rounded-full bg-indigo-600 px-2.5 py-0.5 text-[11px] font-bold text-white">
                          <Check className="h-3 w-3" />
                          Kuşanıldı
                        </span>
                      ) : item.isUnlocked ? (
                        <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-[11px] font-semibold text-emerald-700">
                          Açık
                        </span>
                      ) : (
                        <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2.5 py-0.5 text-xs font-bold text-amber-800">
                          <Coins className="h-3.5 w-3.5 text-amber-600" />
                          {item.coinCost}
                        </span>
                      )}
                    </div>

                    <div className="mt-4 flex items-center justify-center rounded-2xl bg-[#FAF8F4] py-4 ring-1 ring-stone-200/70">
                      <PedagoMascot
                        size="md"
                        mood={item.isEquipped ? 'happy' : 'idle'}
                        theme={previewTheme}
                        accessoryKey={previewAccessory}
                        frameKey={previewFrame}
                        useEquipped={false}
                      />
                    </div>

                    <h3 className="mt-3.5 text-base font-bold text-slate-900">{item.name}</h3>
                    <p className="mt-1 text-xs leading-relaxed text-slate-600">
                      {item.description}
                    </p>
                  </div>

                  <div className="mt-4 border-t border-stone-200/70 pt-3.5">
                    {item.isEquipped ? (
                      <Button variant="secondary" disabled className="w-full">
                        <CheckCircle2 className="h-4 w-4 text-indigo-600" />
                        Maskotunda Aktif
                      </Button>
                    ) : item.isUnlocked ? (
                      <Button
                        onClick={() => handleEquipReward(item)}
                        loading={isBusy}
                        disabled={actionLoading && !isBusy}
                        className="w-full"
                      >
                        <Sparkles className="h-4 w-4" />
                        Kuşan
                      </Button>
                    ) : (
                      <Button
                        variant={item.canAfford ? 'primary' : 'secondary'}
                        onClick={() => handleUnlockReward(item)}
                        loading={isBusy}
                        disabled={!item.canAfford || (actionLoading && !isBusy)}
                        className="w-full"
                      >
                        {item.canAfford ? (
                          <>
                            <Coins className="h-4 w-4" />
                            {item.coinCost} PedagoPuan ile Aç
                          </>
                        ) : (
                          <>
                            <Lock className="h-4 w-4" />
                            {Math.max(0, (item.coinCost || 0) - (profile.coins || 0))} Puan Daha
                            Gerekli
                          </>
                        )}
                      </Button>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </section>

      <section className="rounded-3xl border border-stone-200/90 bg-white/95 p-6 shadow-xs">
        <div className="flex items-center justify-between gap-2">
          <div>
            <h2 className="font-serif text-lg font-semibold text-slate-900">
              Son XP &amp; PedagoPuan Hareketleri
            </h2>
            <p className="text-xs text-slate-500">
              Öğrenme etkinliklerinden ve öğretmen bonuslarından gelen son işlemlerin.
            </p>
          </div>
          <Button
            variant="ghost"
            onClick={() => dispatch(fetchMyGamificationProfile())}
            loading={profileLoading}
          >
            <RefreshCw className="h-4 w-4" />
            Yenile
          </Button>
        </div>

        <div className="mt-4">
          {transactions.length === 0 ? (
            <p className="rounded-2xl bg-stone-50 p-5 text-center text-xs text-slate-500">
              Henüz kayıtlı bir XP hareketin yok. Bir quiz çözerek veya Sokratik Asistan ile
              çalışarak ilk puanlarını kazanabilirsin.
            </p>
          ) : (
            <div className="divide-y divide-stone-100">
              {transactions.map((tx) => (
                <div
                  key={tx.id}
                  className="flex flex-wrap items-center justify-between gap-3 py-3 text-sm"
                >
                  <div className="min-w-0 flex-1">
                    <div className="flex flex-wrap items-center gap-2">
                      <span className="rounded-full bg-stone-100 px-2.5 py-0.5 text-[11px] font-semibold text-slate-700">
                        {TRANSACTION_SOURCE_LABELS[tx.sourceType] || tx.sourceType}
                      </span>
                      {tx.awardedByName && (
                        <span className="text-xs font-medium text-indigo-700">
                          Öğretmen: {tx.awardedByName}
                        </span>
                      )}
                    </div>
                    <p className="mt-1 text-sm font-medium text-slate-800">{tx.reason}</p>
                    <p className="mt-0.5 text-[11px] text-slate-400">
                      {formatDateTime(tx.createdAt)}
                    </p>
                  </div>

                  <div className="flex items-center gap-2 text-xs font-bold">
                    {tx.xpDelta !== 0 && (
                      <span
                        className={`rounded-full px-2.5 py-1 ${
                          tx.xpDelta > 0
                            ? 'bg-indigo-50 text-indigo-700'
                            : 'bg-rose-50 text-rose-700'
                        }`}
                      >
                        {tx.xpDelta > 0 ? `+${tx.xpDelta}` : tx.xpDelta} XP
                      </span>
                    )}
                    {tx.coinDelta !== 0 && (
                      <span
                        className={`rounded-full px-2.5 py-1 ${
                          tx.coinDelta > 0
                            ? 'bg-amber-50 text-amber-800'
                            : 'bg-stone-100 text-slate-600'
                        }`}
                      >
                        {tx.coinDelta > 0 ? `+${tx.coinDelta}` : tx.coinDelta} Puan
                      </span>
                    )}
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </section>

      <GamificationOnboardingModal
        manualOnly
        forceOpen={preferencesOpen}
        onClose={() => setPreferencesOpen(false)}
      />
    </div>
  );
}

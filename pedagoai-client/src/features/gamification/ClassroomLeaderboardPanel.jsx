import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  Activity,
  AlertCircle,
  ArrowRight,
  Award,
  Crown,
  Flame,
  Gift,
  Medal,
  RefreshCw,
  Swords,
  Trophy,
  Users,
  Zap,
} from 'lucide-react';
import {
  fetchClassroomDuelArena,
  fetchClassroomLeaderboard,
} from '../../store/gamificationSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import AwardBonusXpModal from './AwardBonusXpModal';
import { getLeagueMeta, LEAGUE_TIERS } from './gamificationMeta';

const formatLastActivity = (value) => {
  if (!value) return 'Etkinlik yok';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
  });
};

const RANK_BADGE_STYLES = {
  1: 'border-amber-300 bg-amber-50 text-amber-900',
  2: 'border-slate-300 bg-slate-100 text-slate-800',
  3: 'border-orange-200 bg-orange-50 text-orange-900',
};

export default function ClassroomLeaderboardPanel({
  classroomId,
  variant = 'teacher',
  isArchived = false,
}) {
  const dispatch = useDispatch();
  const {
    leaderboardsByClassroom,
    leaderboardLoading,
    leaderboardError,
    duelArenasByClassroom,
  } = useSelector((state) => state.gamification);

  const [bonusModalOpen, setBonusModalOpen] = useState(false);
  const [selectedStudentForBonus, setSelectedStudentForBonus] = useState(null);

  const leaderboard = leaderboardsByClassroom[classroomId] || null;
  const duelArena = duelArenasByClassroom[classroomId] || null;
  const isTeacher = variant === 'teacher';

  useEffect(() => {
    if (classroomId) {
      dispatch(fetchClassroomLeaderboard(classroomId));
      if (isTeacher) {
        dispatch(fetchClassroomDuelArena(classroomId));
      }
    }
  }, [dispatch, classroomId, isTeacher]);

  const openBonusModal = (entry = null) => {
    setSelectedStudentForBonus(entry);
    setBonusModalOpen(true);
  };

  if (leaderboardLoading && !leaderboard) {
    return (
      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <LoadingSpinner message="Sınıf katılım ve liderlik verileri yükleniyor..." />
      </div>
    );
  }

  if (leaderboardError && !leaderboard) {
    return (
      <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-5 sm:flex-row sm:items-center">
        <div className="flex items-start gap-3">
          <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
          <div>
            <h3 className="text-sm font-bold text-rose-900">Liderlik verileri yüklenemedi</h3>
            <p className="mt-0.5 text-xs text-rose-700">{leaderboardError}</p>
          </div>
        </div>
        <Button
          variant="secondary"
          onClick={() => dispatch(fetchClassroomLeaderboard(classroomId))}
        >
          <RefreshCw className="h-4 w-4" />
          Tekrar Dene
        </Button>
      </div>
    );
  }

  if (!leaderboard) {
    return null;
  }

  const entries = leaderboard.entries || [];
  const summary = leaderboard.engagementSummary || {};
  const topThree = entries.slice(0, 3);
  const totalStudents = summary.totalStudents || entries.length || 0;
  const activeRatio =
    totalStudents > 0
      ? Math.round(((summary.activeStudentsLast7Days || 0) / totalStudents) * 100)
      : 0;
  const leagueDistribution = summary.leagueDistribution || {};

  const totalCompletedDuels = duelArena
    ? (duelArena.completedDuels || []).length
    : Math.round(entries.reduce((sum, e) => sum + (e.duelWins || 0) + (e.duelLosses || 0), 0) / 2);

  const topDuelWinnerFromArena = (duelArena?.standings || []).find((s) => (s.wins || 0) > 0) || null;
  const topDuelWinnerFromEntries = [...entries]
    .filter((e) => (e.duelWins || 0) > 0)
    .sort((a, b) => (b.duelWins || 0) - (a.duelWins || 0))[0] || null;

  const topDuelWinnerName =
    topDuelWinnerFromArena?.studentName || topDuelWinnerFromEntries?.studentName || null;
  const topDuelWinnerCount =
    topDuelWinnerFromArena?.wins ?? topDuelWinnerFromEntries?.duelWins ?? 0;

  return (
    <section className="space-y-5 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-3 border-b border-slate-100 pb-4">
        <div>
          <span className="inline-flex items-center gap-1.5 text-[11px] font-semibold uppercase tracking-wider text-indigo-600">
            <Trophy className="h-3.5 w-3.5" />
            {isTeacher ? 'Akademik Katılım & Liderlik Özeti' : 'Sınıf Motivasyon Sıralaması'}
          </span>
          <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">
            {isTeacher ? 'Sınıf Öğrenme İvmesi ve Sıralaması' : 'Sınıf Liderlik Tablosu'}
          </h2>
          <p className="mt-0.5 text-xs text-slate-500">
            {isTeacher
              ? 'Öğrencilerin son 7 günlük aktifliği, lig dağılımı, bilgi düellosu etkinliği ve akademik katılım puanları.'
              : 'Düzenli quiz çözerek, Sokratik sorgulama yaparak ve bilgi düellolarını kazanarak tahta yüksel.'}
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <Button
            variant="ghost"
            onClick={() => {
              dispatch(fetchClassroomLeaderboard(classroomId));
              if (isTeacher) dispatch(fetchClassroomDuelArena(classroomId));
            }}
            loading={leaderboardLoading}
          >
            <RefreshCw className="h-4 w-4" />
            Yenile
          </Button>
          {isTeacher && !isArchived && entries.length > 0 && (
            <Button onClick={() => openBonusModal(null)}>
              <Gift className="h-4 w-4" />
              Bonus XP Gönder
            </Button>
          )}
          {!isTeacher && (
            <>
              <Link
                to={`/student/duels?classroomId=${classroomId}`}
                className="inline-flex items-center gap-1.5 rounded-lg border border-rose-200 bg-rose-50 px-3 py-2 text-xs font-semibold text-rose-700 transition-colors hover:bg-rose-100"
              >
                <Swords className="h-3.5 w-3.5" />
                Düello Arenası
              </Link>
              <Link
                to="/student/journey"
                className="inline-flex items-center gap-1.5 rounded-lg border border-indigo-200 bg-indigo-50 px-3 py-2 text-xs font-semibold text-indigo-700 transition-colors hover:bg-indigo-100"
              >
                Yolculuğumu Gör
                <ArrowRight className="h-3.5 w-3.5" />
              </Link>
            </>
          )}
        </div>
      </div>

      {isTeacher && (
        <div className="space-y-4">
          <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-5">
            <div className="rounded-xl border border-stone-200/90 bg-[#FAF8F4] p-4">
              <div className="flex items-center justify-between text-xs font-semibold text-slate-500">
                <span>Son 7 Gün Aktiflik</span>
                <Activity className="h-4 w-4 text-emerald-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {summary.activeStudentsLast7Days ?? 0}{' '}
                <span className="text-sm font-medium text-slate-500">/ {totalStudents}</span>
              </p>
              <p className="mt-1 text-[11px] text-slate-500">%{activeRatio} aktif katılım oranı</p>
            </div>

            <div className="rounded-xl border border-stone-200/90 bg-[#FAF8F4] p-4">
              <div className="flex items-center justify-between text-xs font-semibold text-slate-500">
                <span>Ortalama XP</span>
                <Zap className="h-4 w-4 text-indigo-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {Number(summary.averageXp ?? 0).toFixed(1)}
              </p>
              <p className="mt-1 text-[11px] text-slate-500">
                Ort. Seviye {Number(summary.averageLevel ?? 1).toFixed(1)} • Ort. Seri{' '}
                {Number(summary.averageStreak ?? 0).toFixed(1)} gün
              </p>
            </div>

            <div className="rounded-xl border border-stone-200/90 bg-[#FAF8F4] p-4">
              <div className="flex items-center justify-between text-xs font-semibold text-slate-500">
                <span>Kazanılan Rozet &amp; Görev</span>
                <Award className="h-4 w-4 text-violet-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {summary.totalBadgesEarned ?? 0}{' '}
                <span className="text-sm font-medium text-slate-500">rozet</span>
              </p>
              <p className="mt-1 text-[11px] text-slate-500">
                {summary.totalQuestsCompleted ?? 0} tamamlanan öğrenme görevi
              </p>
            </div>

            <div className="rounded-xl border border-stone-200/90 bg-[#FAF8F4] p-4">
              <div className="flex items-center justify-between text-xs font-semibold text-slate-500">
                <span>Verilen Öğretmen Bonusu</span>
                <Gift className="h-4 w-4 text-amber-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                +{summary.totalBonusXpAwarded ?? 0}{' '}
                <span className="text-sm font-medium text-slate-500">XP</span>
              </p>
              <p className="mt-1 text-[11px] text-slate-500">Sınıf içi akademik takdir toplamı</p>
            </div>

            <div className="rounded-xl border border-stone-200/90 bg-[#FAF8F4] p-4">
              <div className="flex items-center justify-between text-xs font-semibold text-slate-500">
                <span>Sınıf Bilgi Düelloları</span>
                <Swords className="h-4 w-4 text-rose-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {totalCompletedDuels}{' '}
                <span className="text-sm font-medium text-slate-500">düello</span>
              </p>
              <p className="mt-1 truncate text-[11px] text-slate-500">
                {topDuelWinnerName
                  ? `Lider: ${topDuelWinnerName} (${topDuelWinnerCount}G)`
                  : 'Henüz tamamlanan düello yok'}
              </p>
            </div>
          </div>

          <div className="rounded-xl border border-stone-200/80 bg-[#FDFCF9] p-4">
            <div className="flex flex-wrap items-center justify-between gap-2">
              <p className="text-xs font-bold uppercase tracking-wide text-slate-600">
                Sınıf Lig Dağılımı
              </p>
              <p className="text-[11px] text-slate-500">Toplam {totalStudents} öğrenci</p>
            </div>

            <div className="mt-3 grid grid-cols-2 gap-3 sm:grid-cols-4">
              {LEAGUE_TIERS.map((tier) => {
                const count =
                  leagueDistribution[tier.displayName] ?? leagueDistribution[tier.key] ?? 0;
                const pct = totalStudents > 0 ? Math.round((count / totalStudents) * 100) : 0;
                return (
                  <div
                    key={tier.key}
                    className="rounded-xl border border-stone-200/80 bg-white px-3 py-2.5"
                  >
                    <div className="flex items-center justify-between text-xs">
                      <span className="font-bold text-slate-800">{tier.displayName}</span>
                      <span className="font-semibold text-slate-600">{count}</span>
                    </div>
                    <div className="mt-2 h-1.5 w-full overflow-hidden rounded-full bg-stone-100">
                      <div
                        className={`h-full rounded-full ${tier.accentBg}`}
                        style={{ width: `${pct}%` }}
                      />
                    </div>
                    <p className="mt-1 text-[10px] text-slate-400">%{pct}</p>
                  </div>
                );
              })}
            </div>
          </div>
        </div>
      )}

      {entries.length === 0 ? (
        <EmptyState
          icon={Users}
          title="Sıralama için henüz öğrenci verisi yok"
          description="Sınıfa öğrenciler katılıp etkinlik tamamladıkça katılım ve liderlik tablosu otomatik oluşacaktır."
        />
      ) : (
        <div className="space-y-5">
          {topThree.length > 0 && (
            <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
              {topThree.map((entry) => {
                const league = getLeagueMeta(entry.league);
                const rankStyle =
                  RANK_BADGE_STYLES[entry.rank] || 'border-slate-200 bg-slate-50 text-slate-700';
                const isThroneHolder = !isTeacher && entry.rank === 1;

                return (
                  <div
                    key={entry.studentId}
                    className={`rounded-2xl border p-4 transition-colors ${
                      entry.isCurrentUser
                        ? 'border-indigo-300 bg-indigo-50/45 ring-1 ring-indigo-200'
                        : isThroneHolder
                          ? 'border-amber-300 bg-gradient-to-br from-amber-50/80 via-[#FDFCF9] to-white'
                          : 'border-stone-200 bg-[#FDFCF9]'
                    }`}
                  >
                    <div className="flex flex-wrap items-center justify-between gap-2">
                      <div className="flex items-center gap-1.5">
                        <span
                          className={`inline-flex items-center gap-1 rounded-full border px-2.5 py-0.5 text-xs font-bold ${rankStyle}`}
                        >
                          <Medal className="h-3.5 w-3.5" />
                          {entry.rank}. Sıra
                        </span>
                        {isThroneHolder && (
                          <span className="inline-flex items-center gap-1 rounded-full bg-amber-500 px-2 py-0.5 text-[10px] font-bold text-white shadow-2xs">
                            <Crown className="h-3 w-3" />
                            Taht Sahibi
                          </span>
                        )}
                      </div>
                      <span
                        className={`rounded-full border px-2 py-0.5 text-[11px] font-semibold ${league.badgeClass}`}
                      >
                        {entry.leagueDisplayName}
                      </span>
                    </div>

                    <p className="mt-3 truncate text-sm font-bold text-slate-900">
                      {entry.studentName}
                      {entry.isCurrentUser && (
                        <span className="ml-1.5 rounded-full bg-indigo-600 px-2 py-0.5 text-[10px] font-bold text-white">
                          Sen
                        </span>
                      )}
                    </p>
                    <p className="text-xs text-slate-500">
                      Seviye {entry.level} • {entry.title}
                    </p>

                    <div className="mt-3 flex items-center justify-between border-t border-stone-200/70 pt-2.5 text-xs font-semibold">
                      <span className="inline-flex items-center gap-1 text-indigo-700">
                        <Zap className="h-3.5 w-3.5" />
                        {entry.totalXp} XP
                      </span>
                      <span className="inline-flex items-center gap-1 text-amber-700">
                        <Flame className="h-3.5 w-3.5" />
                        {entry.currentStreak} gün
                      </span>
                      <span className="inline-flex items-center gap-1 text-rose-700">
                        <Swords className="h-3.5 w-3.5" />
                        {entry.duelWins ?? 0}G/{entry.duelLosses ?? 0}M
                      </span>
                    </div>
                  </div>
                );
              })}
            </div>
          )}

          <div className="overflow-x-auto">
            <table className="min-w-full divide-y divide-slate-200 text-left text-sm">
              <thead>
                <tr className="text-[11px] font-semibold uppercase tracking-wider text-slate-500">
                  <th className="pb-3 pr-3">Sıra</th>
                  <th className="pb-3 pr-4">Öğrenci</th>
                  <th className="pb-3 pr-4">Lig &amp; Seviye</th>
                  <th className="pb-3 pr-4 text-right">Toplam XP</th>
                  <th className="pb-3 pr-4 text-right">Seri</th>
                  <th className="pb-3 pr-4 text-right">Düello</th>
                  <th className="pb-3 pr-4 text-right">Rozet</th>
                  {isTeacher && <th className="pb-3 pr-4">Son Etkinlik</th>}
                  {isTeacher && !isArchived && <th className="pb-3 text-right">Takdir</th>}
                  {!isTeacher && !isArchived && <th className="pb-3 text-right">Düello</th>}
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100">
                {entries.map((entry) => {
                  const league = getLeagueMeta(entry.league);
                  const isThroneHolder = !isTeacher && entry.rank === 1;

                  return (
                    <tr
                      key={entry.studentId}
                      className={
                        entry.isCurrentUser
                          ? 'bg-indigo-50/50 font-medium'
                          : 'hover:bg-stone-50/70'
                      }
                    >
                      <td className="py-3 pr-3">
                        <span
                          className={`inline-flex h-7 w-7 items-center justify-center rounded-full border text-xs font-bold ${
                            RANK_BADGE_STYLES[entry.rank] ||
                            'border-slate-200 bg-white text-slate-600'
                          }`}
                        >
                          {entry.rank}
                        </span>
                      </td>
                      <td className="py-3 pr-4">
                        <div className="flex flex-wrap items-center gap-1.5">
                          <span className="font-semibold text-slate-900">{entry.studentName}</span>
                          {entry.isCurrentUser && (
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
                        <p className="text-[11px] text-slate-500">{entry.title}</p>
                      </td>
                      <td className="py-3 pr-4">
                        <div className="flex items-center gap-1.5">
                          <span
                            className={`rounded-full border px-2 py-0.5 text-[11px] font-semibold ${league.badgeClass}`}
                          >
                            {entry.leagueDisplayName}
                          </span>
                          <span className="text-xs font-semibold text-slate-600">
                            Sv. {entry.level}
                          </span>
                        </div>
                      </td>
                      <td className="py-3 pr-4 text-right font-bold text-indigo-700">
                        {entry.totalXp} XP
                      </td>
                      <td className="py-3 pr-4 text-right text-xs font-semibold text-amber-700">
                        {entry.currentStreak} gün
                      </td>
                      <td className="py-3 pr-4 text-right text-xs font-semibold text-slate-700">
                        {entry.duelWins ?? 0}G / {entry.duelLosses ?? 0}M
                      </td>
                      <td className="py-3 pr-4 text-right text-xs font-semibold text-slate-700">
                        {entry.badgeCount}
                      </td>
                      {isTeacher && (
                        <td className="py-3 pr-4 text-xs text-slate-500">
                          {formatLastActivity(entry.lastActivityDate)}
                        </td>
                      )}
                      {isTeacher && !isArchived && (
                        <td className="py-3 text-right">
                          <button
                            type="button"
                            onClick={() => openBonusModal(entry)}
                            className="inline-flex items-center gap-1.5 rounded-lg border border-indigo-200 bg-indigo-50 px-2.5 py-1.5 text-xs font-semibold text-indigo-700 transition-colors hover:bg-indigo-100"
                          >
                            <Gift className="h-3.5 w-3.5" />
                            Bonus XP
                          </button>
                        </td>
                      )}
                      {!isTeacher && !isArchived && (
                        <td className="py-3 text-right">
                          {entry.isCurrentUser ? (
                            <span className="text-xs text-slate-400">—</span>
                          ) : (
                            <Link
                              to={`/student/duels?classroomId=${classroomId}&opponentId=${entry.studentId}`}
                              className="inline-flex items-center gap-1.5 rounded-lg border border-rose-200 bg-rose-50 px-2.5 py-1.5 text-xs font-bold text-rose-700 transition-colors hover:bg-rose-600 hover:text-white"
                            >
                              <Swords className="h-3.5 w-3.5" />
                              Meydan Oku
                            </Link>
                          )}
                        </td>
                      )}
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {isTeacher && (
        <AwardBonusXpModal
          isOpen={bonusModalOpen}
          onClose={() => setBonusModalOpen(false)}
          classroomId={classroomId}
          students={entries}
          preselectedStudent={selectedStudentForBonus}
        />
      )}
    </section>
  );
}

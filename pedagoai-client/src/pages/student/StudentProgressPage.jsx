import { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  Award,
  BarChart3,
  BookOpen,
  CheckCircle2,
  ClipboardCheck,
  MessageSquareHeart,
  RefreshCw,
  TrendingUp,
} from 'lucide-react';
import { fetchMyProgress } from '../../store/analyticsSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ScoreTrendLineChart from '../../components/charts/ScoreTrendLineChart';
import BloomRadarChart from '../../components/charts/BloomRadarChart';
import { BLOOM_MAP } from '../../features/assessment/bloomMeta';

const formatDate = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
};

export default function StudentProgressPage() {
  const dispatch = useDispatch();
  const { myProgress: progress, progressLoading, error } = useSelector((state) => state.analytics);

  useEffect(() => {
    dispatch(fetchMyProgress());
  }, [dispatch]);

  if (progressLoading && !progress) {
    return <LoadingSpinner message="Kişisel gelişim verilerin yükleniyor..." />;
  }

  if (error) {
    return (
      <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-6 sm:flex-row sm:items-center">
        <div className="flex items-start gap-3">
          <AlertCircle className="mt-0.5 h-5 w-5 text-rose-600" />
          <div>
            <h2 className="text-base font-bold text-rose-900">Gelişim verilerin yüklenemedi</h2>
            <p className="mt-1 text-sm text-rose-700">{error}</p>
          </div>
        </div>
        <Button variant="secondary" onClick={() => dispatch(fetchMyProgress())}>
          <RefreshCw className="h-4 w-4" />
          Tekrar Dene
        </Button>
      </div>
    );
  }

  if (!progress) {
    return null;
  }

  const answeredBlooms = progress.bloomMastery.filter((b) => b.answeredCount > 0);
  const strongestBloom = [...answeredBlooms].sort(
    (a, b) => b.averageAccuracyPercentage - a.averageAccuracyPercentage
  )[0];
  const growthBloom = [...answeredBlooms].sort(
    (a, b) => a.averageAccuracyPercentage - b.averageAccuracyPercentage
  )[0];

  const trendData = progress.quizHistory.map((item) => ({
    quizTitle: item.quizTitle,
    dateLabel: formatDate(item.submittedAt),
    averagePercentage: item.percentage,
  }));

  return (
    <div className="space-y-6">
      <div className="rounded-2xl border border-emerald-100 bg-gradient-to-r from-emerald-600 to-teal-700 p-6 text-white shadow-sm">
        <span className="inline-flex items-center gap-1.5 rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
          <BarChart3 className="h-3.5 w-3.5" />
          Kişisel Gelişim Takibim
        </span>
        <h1 className="mt-2.5 text-2xl font-bold tracking-tight">Öğrenme İlerlemen</h1>
        <p className="mt-1 max-w-2xl text-sm text-emerald-50">
          Tamamladığın quizlerdeki başarı trendini, Bloom taksonomisine göre güçlü ve gelişime açık
          alanlarını buradan takip edebilirsin.
        </p>
      </div>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <span className="text-xs font-semibold uppercase text-slate-500">Ortalama Başarım</span>
            <Award className="h-5 w-5 text-indigo-600" />
          </div>
          <p className="mt-2 text-2xl font-bold text-slate-900">
            %{Number(progress.averageScorePercentage).toFixed(1)}
          </p>
          <p className="mt-1 text-xs text-slate-500">
            {progress.completedQuizzesCount} tamamlanan quiz
          </p>
        </div>

        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <span className="text-xs font-semibold uppercase text-slate-500">Quiz Tamamlama</span>
            <CheckCircle2 className="h-5 w-5 text-emerald-600" />
          </div>
          <p className="mt-2 text-2xl font-bold text-slate-900">
            {progress.completedQuizzesCount} / {progress.totalPublishedQuizzesCount}
          </p>
          <p className="mt-1 text-xs text-slate-500">{progress.enrolledClassroomsCount} aktif sınıf</p>
        </div>

        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <span className="text-xs font-semibold uppercase text-slate-500">Güçlü Bloom Alanı</span>
            <TrendingUp className="h-5 w-5 text-violet-600" />
          </div>
          <p className="mt-2 text-xl font-bold text-slate-900">
            {strongestBloom
              ? BLOOM_MAP[strongestBloom.bloomLevel]?.label || strongestBloom.bloomLevel
              : '—'}
          </p>
          <p className="mt-1 text-xs text-slate-500">
            {strongestBloom
              ? `%${Number(strongestBloom.averageAccuracyPercentage).toFixed(0)} doğruluk`
              : 'Quiz çözdükçe hesaplanır'}
          </p>
        </div>

        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <div className="flex items-center justify-between">
            <span className="text-xs font-semibold uppercase text-slate-500">Exit Ticket Güven</span>
            <MessageSquareHeart className="h-5 w-5 text-amber-600" />
          </div>
          <p className="mt-2 text-2xl font-bold text-slate-900">
            {progress.completedExitTicketsCount > 0
              ? `${Number(progress.averageExitTicketConfidence).toFixed(2)} / 5`
              : '—'}
          </p>
          <p className="mt-1 text-xs text-slate-500">
            {progress.completedExitTicketsCount} ders sonu yanıtı
          </p>
        </div>
      </div>

      {growthBloom && answeredBlooms.length > 1 && (
        <div className="rounded-2xl border border-indigo-100 bg-indigo-50/60 px-5 py-4 text-sm text-indigo-900">
          <span className="font-bold">Gelişime Açık Odak Alanı: </span>
          <strong>{BLOOM_MAP[growthBloom.bloomLevel]?.label || growthBloom.bloomLevel}</strong>{' '}
          düzeyindeki sorularda şu anki doğruluk oranın{' '}
          <strong>%{Number(growthBloom.averageAccuracyPercentage).toFixed(0)}</strong>. Bu düzeyde
          pratik yapmak genel başarını hızla yükseltecektir.
        </div>
      )}

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <ScoreTrendLineChart
          data={trendData}
          title="Quiz Başarı Grafiğim"
          subtitle="Çözdüğün quizlerdeki puan değişimin"
        />
        <BloomRadarChart
          data={progress.bloomMastery}
          title="Bloom Taksonomisi Profilim"
          subtitle="6 bilişsel düzeydeki kazanım dağılımın"
        />
      </div>

      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
            <ClipboardCheck className="h-5 w-5 text-indigo-600" />
            Son Quiz Sonuçlarım
          </h2>
          <div className="mt-4">
            {progress.quizHistory.length === 0 ? (
              <EmptyState
                icon={ClipboardCheck}
                title="Henüz çözdüğün bir quiz yok"
                description="Kayıtlı sınıflarındaki yayınlanmış quizleri çözdüğünde sonuçların burada görünecektir."
                action={
                  <Link to="/student/classrooms">
                    <Button>Sınıflarıma Git</Button>
                  </Link>
                }
              />
            ) : (
              <div className="space-y-3">
                {progress.quizHistory
                  .slice()
                  .reverse()
                  .map((item) => (
                    <Link
                      key={`${item.quizId}-${item.submittedAt}`}
                      to={`/student/quizzes/${item.quizId}`}
                      className="flex items-center justify-between rounded-xl border border-slate-200 p-3.5 transition-colors hover:border-indigo-300 hover:bg-indigo-50/30"
                    >
                      <div>
                        <p className="text-sm font-bold text-slate-900">{item.quizTitle}</p>
                        <p className="text-xs text-slate-500">
                          {item.classroomName} • {formatDate(item.submittedAt)}
                        </p>
                      </div>
                      <div className="text-right">
                        <span className="inline-flex rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-bold text-indigo-700">
                          %{Number(item.percentage).toFixed(1)}
                        </span>
                        <p className="mt-0.5 text-[11px] text-slate-500">
                          {item.score} / {item.maxScore} puan
                        </p>
                      </div>
                    </Link>
                  ))}
              </div>
            )}
          </div>
        </div>

        <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
            <BookOpen className="h-5 w-5 text-emerald-600" />
            Sınıf Bazlı Özetim
          </h2>
          <div className="mt-4">
            {progress.classroomBreakdown.length === 0 ? (
              <EmptyState
                icon={BookOpen}
                title="Henüz kayıtlı sınıfın yok"
                description="Katılım koduyla bir sınıfa katıldığında sınıf bazlı özetin burada görünecektir."
              />
            ) : (
              <div className="space-y-3">
                {progress.classroomBreakdown.map((cls) => (
                  <Link
                    key={cls.classroomId}
                    to={`/student/classrooms/${cls.classroomId}`}
                    className="flex items-center justify-between rounded-xl border border-slate-200 p-3.5 transition-colors hover:border-emerald-300 hover:bg-emerald-50/30"
                  >
                    <div>
                      <p className="text-sm font-bold text-slate-900">{cls.classroomName}</p>
                      <p className="text-xs text-slate-500">
                        {cls.subject} • {cls.completedQuizzesCount} quiz •{' '}
                        {cls.completedExitTicketsCount} Exit Ticket
                      </p>
                    </div>
                    <div className="text-right">
                      <p className="text-sm font-bold text-emerald-700">
                        {cls.completedQuizzesCount > 0
                          ? `%${Number(cls.averageScorePercentage).toFixed(1)}`
                          : '—'}
                      </p>
                      <p className="text-[11px] text-slate-500">
                        {cls.completedExitTicketsCount > 0
                          ? `Güven: ${Number(cls.averageExitTicketConfidence).toFixed(1)}/5`
                          : 'Exit Ticket yok'}
                      </p>
                    </div>
                  </Link>
                ))}
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

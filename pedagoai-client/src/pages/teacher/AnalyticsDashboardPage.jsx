import { useEffect } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowRight,
  BarChart3,
  RefreshCw,
  Users,
} from 'lucide-react';
import { fetchClassrooms } from '../../store/classroomSlice';
import {
  clearClassroomAnalytics,
  closeExitTicket,
  createExitTicket,
  fetchClassroomDashboard,
  fetchClassroomExitTickets,
  fetchClassroomRecommendations,
  generatePedagogicalRecommendations,
  publishExitTicket,
  updateRecommendationStatus,
} from '../../store/analyticsSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ScoreTrendLineChart from '../../components/charts/ScoreTrendLineChart';
import BloomRadarChart from '../../components/charts/BloomRadarChart';
import MisconceptionBarChart from '../../components/charts/MisconceptionBarChart';
import ExitTicketConfidenceChart from '../../components/charts/ExitTicketConfidenceChart';
import TeacherKpiCards from '../../features/analytics/TeacherKpiCards';
import ExitTicketManagerPanel from '../../features/analytics/ExitTicketManagerPanel';
import PedagogicalRecommendationsPanel from '../../features/analytics/PedagogicalRecommendationsPanel';

export default function AnalyticsDashboardPage() {
  const { classroomId } = useParams();
  const navigate = useNavigate();
  const dispatch = useDispatch();

  const { items: classrooms, listLoading: classroomsLoading } = useSelector(
    (state) => state.classrooms
  );
  const {
    dashboard,
    exitTickets,
    recommendations,
    dashboardLoading,
    exitTicketsLoading,
    recommendationsLoading,
    generatingRecommendation,
    savingTicket,
    error,
  } = useSelector((state) => state.analytics);

  useEffect(() => {
    dispatch(fetchClassrooms());
    return () => {
      dispatch(clearClassroomAnalytics());
    };
  }, [dispatch]);

  useEffect(() => {
    if (!classroomId && classrooms.length > 0) {
      const firstActive = classrooms.find((c) => !c.isArchived) || classrooms[0];
      navigate(`/teacher/analytics/${firstActive.id}`, { replace: true });
    }
  }, [classroomId, classrooms, navigate]);

  useEffect(() => {
    if (classroomId) {
      dispatch(fetchClassroomDashboard(classroomId));
      dispatch(fetchClassroomExitTickets(classroomId));
      dispatch(fetchClassroomRecommendations(classroomId));
    }
  }, [dispatch, classroomId]);

  const activeClassroom = classrooms.find((c) => c.id === classroomId) || dashboard;

  const handleRefresh = () => {
    if (!classroomId) return;
    dispatch(fetchClassroomDashboard(classroomId));
    dispatch(fetchClassroomExitTickets(classroomId));
    dispatch(fetchClassroomRecommendations(classroomId));
  };

  const handleCreateExitTicket = async (payload) => {
    const res = await dispatch(createExitTicket(payload));
    if (createExitTicket.fulfilled.match(res)) {
      dispatch(addToast({ type: 'success', message: 'Exit Ticket taslağı oluşturuldu.' }));
      dispatch(fetchClassroomDashboard(classroomId));
      return true;
    }
    dispatch(
      addToast({ type: 'error', message: res.payload?.message || 'Exit Ticket oluşturulamadı.' })
    );
    return false;
  };

  const handlePublishExitTicket = async (ticketId) => {
    const res = await dispatch(publishExitTicket(ticketId));
    if (publishExitTicket.fulfilled.match(res)) {
      dispatch(addToast({ type: 'success', message: 'Exit Ticket sınıfta yayınlandı.' }));
      dispatch(fetchClassroomDashboard(classroomId));
    } else {
      dispatch(
        addToast({ type: 'error', message: res.payload?.message || 'Exit Ticket yayınlanamadı.' })
      );
    }
  };

  const handleCloseExitTicket = async (ticketId) => {
    const res = await dispatch(closeExitTicket(ticketId));
    if (closeExitTicket.fulfilled.match(res)) {
      dispatch(addToast({ type: 'success', message: 'Exit Ticket kapatıldı.' }));
      dispatch(fetchClassroomDashboard(classroomId));
    } else {
      dispatch(
        addToast({ type: 'error', message: res.payload?.message || 'Exit Ticket kapatılamadı.' })
      );
    }
  };

  const handleGenerateRecommendation = async () => {
    const res = await dispatch(generatePedagogicalRecommendations(classroomId));
    if (generatePedagogicalRecommendations.fulfilled.match(res)) {
      dispatch(
        addToast({
          type: 'success',
          message: 'Gerçek sınıf metriklerine dayalı pedagojik öneriler üretildi.',
        })
      );
    } else {
      dispatch(
        addToast({
          type: 'error',
          message: res.payload?.message || 'Pedagojik öneri üretilemedi.',
        })
      );
    }
  };

  const handleUpdateRecommendationStatus = async (recommendationId, status) => {
    const res = await dispatch(updateRecommendationStatus({ recommendationId, status }));
    if (updateRecommendationStatus.fulfilled.match(res)) {
      dispatch(addToast({ type: 'success', message: 'Öneri durumu güncellendi.' }));
    } else {
      dispatch(
        addToast({ type: 'error', message: res.payload?.message || 'Durum güncellenemedi.' })
      );
    }
  };

  if (classroomsLoading && classrooms.length === 0) {
    return <LoadingSpinner message="Sınıflar yükleniyor..." />;
  }

  if (!classroomsLoading && classrooms.length === 0) {
    return (
      <EmptyState
        icon={BarChart3}
        title="Analitik için önce bir sınıf oluşturun"
        description="Öğrenme analitiği paneli, sınıflarınızdaki quiz, Bloom ve Exit Ticket verilerini gerçek zamanlı olarak görselleştirir."
        action={
          <Link to="/teacher/classrooms">
            <Button>Sınıflarıma Git</Button>
          </Link>
        }
      />
    );
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm lg:flex-row lg:items-center lg:justify-between">
        <div>
          <span className="inline-flex items-center gap-1.5 rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
            <BarChart3 className="h-3.5 w-3.5" />
            Öğrenme Analitiği
          </span>
          <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
            Sınıf Performansı ve Pedagojik İçgörüler
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            Quiz başarı trendlerini, Bloom taksonomisi dağılımını, kavram yanılgılarını ve Exit
            Ticket güven düzeylerini tek panelden izleyin.
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          <select
            value={classroomId || ''}
            onChange={(e) => navigate(`/teacher/analytics/${e.target.value}`)}
            className="rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm font-semibold text-slate-800 shadow-xs focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            aria-label="Sınıf seçin"
          >
            {classrooms.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name} ({c.subject})
              </option>
            ))}
          </select>

          <Button variant="secondary" onClick={handleRefresh} disabled={dashboardLoading}>
            <RefreshCw className={`h-4 w-4 ${dashboardLoading ? 'animate-spin' : ''}`} />
            Yenile
          </Button>
        </div>
      </div>

      {error && (
        <div className="flex flex-col items-start justify-between gap-3 rounded-2xl border border-rose-200 bg-rose-50 p-5 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h2 className="text-sm font-bold text-rose-900">Analitik verileri yüklenemedi</h2>
              <p className="mt-0.5 text-xs text-rose-700">{error}</p>
            </div>
          </div>
          <Button variant="secondary" onClick={handleRefresh}>
            Tekrar Dene
          </Button>
        </div>
      )}

      {dashboardLoading && !dashboard ? (
        <LoadingSpinner message="Sınıf analitik verileri hesaplanıyor..." />
      ) : (
        dashboard && (
          <>
            <TeacherKpiCards dashboard={dashboard} />

            <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
              <ScoreTrendLineChart data={dashboard.scoreTrend} />
              <BloomRadarChart data={dashboard.bloomPerformance} />
            </div>

            <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
              <MisconceptionBarChart data={dashboard.topMisconceptions} />
              <ExitTicketConfidenceChart summary={dashboard.exitTicketSummary} />
            </div>

            <PedagogicalRecommendationsPanel
              classroom={activeClassroom}
              recommendations={recommendations}
              loading={recommendationsLoading}
              generating={generatingRecommendation}
              onGenerate={handleGenerateRecommendation}
              onUpdateStatus={handleUpdateRecommendationStatus}
            />

            <ExitTicketManagerPanel
              classroomId={classroomId}
              exitTickets={exitTickets}
              loading={exitTicketsLoading}
              saving={savingTicket}
              onCreate={handleCreateExitTicket}
              onPublish={handlePublishExitTicket}
              onClose={handleCloseExitTicket}
            />

            <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
              <div className="flex items-center justify-between border-b border-slate-200 px-6 py-4">
                <div>
                  <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                    <Users className="h-5 w-5 text-indigo-600" />
                    Öğrenci Gelişim Takibi
                  </h2>
                  <p className="text-xs text-slate-500">
                    Bireysel quiz geçmişi ve Bloom kazanım profilini görmek için öğrenciye tıklayın.
                  </p>
                </div>
                <span className="rounded-full bg-slate-100 px-3 py-1 text-xs font-semibold text-slate-700">
                  {dashboard.studentSummaries.length} öğrenci
                </span>
              </div>

              <div className="p-6">
                {dashboard.studentSummaries.length === 0 ? (
                  <EmptyState
                    icon={Users}
                    title="Sınıfta henüz aktif öğrenci yok"
                    description="Öğrenciler katılım koduyla sınıfa katıldıkça bireysel gelişim metrikleri burada listelenecektir."
                  />
                ) : (
                  <div className="overflow-x-auto">
                    <table className="min-w-full divide-y divide-slate-200 text-left text-sm">
                      <thead>
                        <tr className="text-xs font-semibold uppercase tracking-wider text-slate-500">
                          <th className="pb-3 pr-4">Öğrenci</th>
                          <th className="pb-3 pr-4">Tamamlanan Quiz</th>
                          <th className="pb-3 pr-4">Ortalama Başarı</th>
                          <th className="pb-3 pr-4">Exit Ticket Güven</th>
                          <th className="pb-3 text-right">Detay</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-slate-100">
                        {dashboard.studentSummaries.map((student) => (
                          <tr key={student.studentId} className="hover:bg-slate-50/80">
                            <td className="py-3.5 pr-4">
                              <p className="font-semibold text-slate-900">
                                {student.studentDisplayName}
                              </p>
                              <p className="text-xs text-slate-500">{student.email}</p>
                            </td>
                            <td className="py-3.5 pr-4 text-slate-700">
                              {student.completedQuizzesCount} / {student.totalPublishedQuizzesCount}
                            </td>
                            <td className="py-3.5 pr-4">
                              <span
                                className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                                  student.completedQuizzesCount === 0
                                    ? 'bg-slate-100 text-slate-600'
                                    : student.averageScorePercentage >= 75
                                      ? 'bg-emerald-50 text-emerald-700'
                                      : student.averageScorePercentage >= 50
                                        ? 'bg-amber-50 text-amber-700'
                                        : 'bg-rose-50 text-rose-700'
                                }`}
                              >
                                {student.completedQuizzesCount > 0
                                  ? `%${Number(student.averageScorePercentage).toFixed(1)}`
                                  : 'Veri yok'}
                              </span>
                            </td>
                            <td className="py-3.5 pr-4 text-slate-700">
                              {student.completedExitTicketsCount > 0
                                ? `${Number(student.averageExitTicketConfidence).toFixed(2)} / 5 (${student.completedExitTicketsCount})`
                                : '—'}
                            </td>
                            <td className="py-3.5 text-right">
                              <Link
                                to={`/teacher/analytics/${classroomId}/students/${student.studentId}`}
                                className="inline-flex items-center gap-1 rounded-lg bg-indigo-50 px-3 py-1.5 text-xs font-semibold text-indigo-700 hover:bg-indigo-100"
                              >
                                Gelişimi Gör
                                <ArrowRight className="h-3.5 w-3.5" />
                              </Link>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </div>
            </div>
          </>
        )
      )}
    </div>
  );
}

import { useEffect } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  Award,
  CheckCircle2,
  ClipboardCheck,
  MessageSquareHeart,
  RefreshCw,
} from 'lucide-react';
import { fetchStudentProgressForTeacher } from '../../store/analyticsSlice';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ScoreTrendLineChart from '../../components/charts/ScoreTrendLineChart';
import BloomRadarChart from '../../components/charts/BloomRadarChart';

const formatDate = (value) => {
  if (!value) return '-';
  return new Date(value).toLocaleDateString('tr-TR', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
};

export default function StudentProgressDetailPage() {
  const { classroomId, studentId } = useParams();
  const dispatch = useDispatch();
  const { studentProgress: progress, progressLoading, error } = useSelector(
    (state) => state.analytics
  );

  useEffect(() => {
    if (classroomId && studentId) {
      dispatch(fetchStudentProgressForTeacher({ classroomId, studentId }));
    }
  }, [dispatch, classroomId, studentId]);

  if (progressLoading) {
    return <LoadingSpinner message="Öğrenci gelişim profili yükleniyor..." />;
  }

  if (error || !progress) {
    return (
      <div className="space-y-4">
        <Link
          to={`/teacher/analytics/${classroomId}`}
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıf Analitiğine Dön
        </Link>
        <div className="flex items-center justify-between rounded-2xl border border-rose-200 bg-rose-50 p-6">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 text-rose-600" />
            <div>
              <h2 className="text-sm font-bold text-rose-900">Gelişim verisi görüntülenemedi</h2>
              <p className="mt-1 text-xs text-rose-700">
                {error || 'Öğrenci gelişim kaydı bulunamadı.'}
              </p>
            </div>
          </div>
          <Button
            variant="secondary"
            onClick={() => dispatch(fetchStudentProgressForTeacher({ classroomId, studentId }))}
          >
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      </div>
    );
  }

  const trendData = progress.quizHistory.map((item) => ({
    quizTitle: item.quizTitle,
    dateLabel: formatDate(item.submittedAt),
    averagePercentage: item.percentage,
  }));

  return (
    <div className="space-y-6">
      <Link
        to={`/teacher/analytics/${classroomId}`}
        className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
      >
        <ArrowLeft className="h-4 w-4" />
        Sınıf Analitiğine Dön
      </Link>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <span className="inline-flex rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
          {progress.classroomName || 'Sınıf İçi Öğrenci Gelişimi'}
        </span>
        <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
          {progress.studentDisplayName}
        </h1>
        <p className="mt-1 text-sm text-slate-600">
          Öğrencinin tarih sırasına göre quiz performansı, Bloom kazanım profili ve Exit Ticket
          öz-değerlendirme geçmişi.
        </p>

        <div className="mt-5 grid grid-cols-1 gap-4 sm:grid-cols-3">
          <div className="rounded-xl bg-slate-50 p-4">
            <div className="flex items-center gap-2 text-xs font-semibold text-slate-500">
              <Award className="h-4 w-4 text-indigo-600" />
              Ortalama Başarı
            </div>
            <p className="mt-2 text-2xl font-bold text-slate-900">
              %{Number(progress.averageScorePercentage).toFixed(1)}
            </p>
          </div>
          <div className="rounded-xl bg-slate-50 p-4">
            <div className="flex items-center gap-2 text-xs font-semibold text-slate-500">
              <CheckCircle2 className="h-4 w-4 text-emerald-600" />
              Tamamlanan Quiz
            </div>
            <p className="mt-2 text-2xl font-bold text-slate-900">
              {progress.completedQuizzesCount} / {progress.totalPublishedQuizzesCount}
            </p>
          </div>
          <div className="rounded-xl bg-slate-50 p-4">
            <div className="flex items-center gap-2 text-xs font-semibold text-slate-500">
              <MessageSquareHeart className="h-4 w-4 text-amber-600" />
              Exit Ticket Güven Ort.
            </div>
            <p className="mt-2 text-2xl font-bold text-slate-900">
              {progress.completedExitTicketsCount > 0
                ? `${Number(progress.averageExitTicketConfidence).toFixed(2)} / 5`
                : '—'}
            </p>
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
        <ScoreTrendLineChart
          data={trendData}
          title="Öğrenci Quiz Puan Trendi"
          subtitle="Tamamlanan quizlerdeki başarı değişimi"
        />
        <BloomRadarChart
          data={progress.bloomMastery}
          title="Bloom Taksonomisi Kazanım Profili"
          subtitle="Öğrencinin 6 bilişsel düzeydeki doğruluk yüzdeleri"
        />
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
          <ClipboardCheck className="h-5 w-5 text-indigo-600" />
          Quiz Geçmişi
        </h2>
        <div className="mt-4">
          {progress.quizHistory.length === 0 ? (
            <EmptyState
              icon={ClipboardCheck}
              title="Henüz tamamlanmış quiz yok"
              description="Öğrenci bu sınıfta bir quiz tamamladığında sonuç geçmişi burada listelenecektir."
            />
          ) : (
            <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-slate-200 text-left text-sm">
                <thead>
                  <tr className="text-xs font-semibold uppercase tracking-wider text-slate-500">
                    <th className="pb-3 pr-4">Quiz</th>
                    <th className="pb-3 pr-4">Konu</th>
                    <th className="pb-3 pr-4">Tarih</th>
                    <th className="pb-3 pr-4">Puan</th>
                    <th className="pb-3 text-right">Başarı</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-100">
                  {progress.quizHistory.map((item) => (
                    <tr key={`${item.quizId}-${item.submittedAt}`}>
                      <td className="py-3 pr-4 font-semibold text-slate-900">{item.quizTitle}</td>
                      <td className="py-3 pr-4 text-slate-600">{item.topic}</td>
                      <td className="py-3 pr-4 text-slate-500">{formatDate(item.submittedAt)}</td>
                      <td className="py-3 pr-4 text-slate-700">
                        {item.score} / {item.maxScore}
                      </td>
                      <td className="py-3 text-right font-bold text-indigo-700">
                        %{Number(item.percentage).toFixed(1)}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}

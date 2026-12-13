import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  ArrowRight,
  BookOpen,
  CheckCircle2,
  ClipboardCheck,
  FileText,
  GraduationCap,
  MessageSquareHeart,
  Printer,
  Puzzle,
  RefreshCw,
  Sparkles,
  Users,
} from 'lucide-react';
import { clearSelectedClassroom, fetchClassroomDetail } from '../../store/classroomSlice';
import { studioService } from '../../services/studioService';
import { assessmentService } from '../../services/assessmentService';
import { analyticsService } from '../../services/analyticsService';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import ClassroomLeaderboardPanel from '../../features/gamification/ClassroomLeaderboardPanel';
import {
  MATERIAL_TYPE_LABELS,
  MODEL_LABELS,
  printLessonPlanDocument,
  printMaterialDocument,
} from '../../utils/printExport';

export default function StudentClassroomDetailPage() {
  const { classroomId } = useParams();
  const dispatch = useDispatch();
  const {
    selectedClassroom: classroom,
    detailLoading,
    detailError,
  } = useSelector((state) => state.classrooms);

  const [published, setPublished] = useState({ lessonPlans: [], activities: [], materials: [] });
  const [quizzes, setQuizzes] = useState([]);
  const [exitTickets, setExitTickets] = useState([]);
  const [contentLoading, setContentLoading] = useState(false);

  useEffect(() => {
    if (classroomId) {
      dispatch(fetchClassroomDetail(classroomId));
      setContentLoading(true);
      Promise.allSettled([
        studioService.getPublishedByClassroom(classroomId),
        assessmentService.getPublishedQuizzesByClassroom(classroomId),
        analyticsService.getClassroomExitTickets(classroomId),
      ])
        .then(([studioRes, quizRes, exitRes]) => {
          if (studioRes.status === 'fulfilled' && studioRes.value?.success && studioRes.value?.data) {
            setPublished(studioRes.value.data);
          }
          if (quizRes.status === 'fulfilled' && quizRes.value?.success && quizRes.value?.data) {
            setQuizzes(quizRes.value.data);
          }
          if (exitRes.status === 'fulfilled' && exitRes.value?.success && exitRes.value?.data) {
            setExitTickets(exitRes.value.data);
          }
        })
        .finally(() => setContentLoading(false));
    }
    return () => {
      dispatch(clearSelectedClassroom());
    };
  }, [dispatch, classroomId]);

  if (detailLoading) {
    return <LoadingSpinner message="Sınıf bilgileri yükleniyor..." />;
  }

  if (detailError || !classroom) {
    return (
      <div className="space-y-4">
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
        <div className="flex flex-col items-start justify-between gap-4 rounded-2xl border border-rose-200 bg-rose-50 p-6 sm:flex-row sm:items-center">
          <div className="flex items-start gap-3">
            <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-rose-600" />
            <div>
              <h2 className="text-base font-semibold text-rose-900">Sınıf görüntülenemedi</h2>
              <p className="mt-1 text-sm text-rose-700">
                {detailError || 'Bu sınıfa erişim yetkin bulunmuyor.'}
              </p>
            </div>
          </div>
          <Button variant="secondary" onClick={() => dispatch(fetchClassroomDetail(classroomId))}>
            <RefreshCw className="h-4 w-4" />
            Tekrar Dene
          </Button>
        </div>
      </div>
    );
  }

  const totalItems =
    quizzes.length +
    exitTickets.length +
    published.lessonPlans.length +
    published.activities.length +
    published.materials.length;

  return (
    <div className="space-y-6">
      <div>
        <Link
          to="/student/classrooms"
          className="inline-flex items-center gap-1.5 text-sm font-semibold text-indigo-600 hover:text-indigo-700"
        >
          <ArrowLeft className="h-4 w-4" />
          Sınıflarıma Dön
        </Link>
      </div>

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <div className="flex flex-wrap items-center gap-2">
          <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
            <BookOpen className="h-3 w-3" />
            {classroom.subject}
          </span>
          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
            {classroom.gradeLevel}
          </span>
          {classroom.isSocraticAssistantEnabled && (
            <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
              <Sparkles className="h-3 w-3" />
              Sokratik Asistan Destekli
            </span>
          )}
        </div>

        <h1 className="mt-3 text-2xl font-bold tracking-tight text-slate-900">{classroom.name}</h1>

        {classroom.description && (
          <p className="mt-2 max-w-3xl text-sm leading-relaxed text-slate-600">
            {classroom.description}
          </p>
        )}

        <div className="mt-4 flex flex-wrap items-center gap-5 text-xs font-medium text-slate-500">
          {classroom.teacherName && (
            <span className="inline-flex items-center gap-1.5">
              <GraduationCap className="h-4 w-4 text-slate-400" />
              Öğretmen: {classroom.teacherName}
            </span>
          )}
          <span className="inline-flex items-center gap-1.5">
            <Users className="h-4 w-4 text-slate-400" />
            {classroom.studentCount} öğrenci
          </span>
        </div>

        {classroom.isSocraticAssistantEnabled && (
          <div className="mt-4 border-t border-slate-100 pt-4">
            <Link
              to={`/student/classrooms/${classroomId}/socratic`}
              className="inline-flex items-center gap-2 rounded-xl bg-emerald-600 px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-emerald-700"
            >
              <Sparkles className="h-4 w-4" />
              Sokratik AI Öğrenme Asistanını Aç
              <ArrowRight className="h-4 w-4" />
            </Link>
          </div>
        )}
      </div>

      <ClassroomLeaderboardPanel
        classroomId={classroomId}
        variant="student"
        isArchived={classroom.isArchived}
      />

      {contentLoading ? (
        <LoadingSpinner message="Yayınlanan ders içerikleri ve quizler yükleniyor..." />
      ) : totalItems === 0 ? (
        <EmptyState
          icon={ClipboardCheck}
          title="Henüz yayınlanmış bir içerik yok"
          description="Öğretmenin ders materyali, etkinlik veya quiz yayınladığında bu sınıfta görünecektir."
        />
      ) : (
        <div className="space-y-6">
          {quizzes.length > 0 && (
            <section className="space-y-3">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <ClipboardCheck className="h-5 w-5 text-indigo-600" />
                Quizler ({quizzes.length})
              </h2>
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                {quizzes.map((quiz) => (
                  <div
                    key={quiz.id}
                    className="flex flex-col justify-between rounded-2xl border border-indigo-200 bg-white p-5 shadow-sm"
                  >
                    <div>
                      <div className="flex items-center justify-between gap-2">
                        <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
                          {quiz.questionCount} Soru &bull; {quiz.totalPoints} Puan
                        </span>
                        {quiz.hasCurrentStudentSubmitted && (
                          <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                            <CheckCircle2 className="h-3.5 w-3.5" />
                            Tamamlandı ({quiz.currentStudentScore}/{quiz.totalPoints})
                          </span>
                        )}
                      </div>
                      <h3 className="mt-2.5 text-base font-bold text-slate-900">{quiz.title}</h3>
                      <p className="mt-1 text-xs text-slate-500">{quiz.topic}</p>
                    </div>

                    <div className="mt-4 pt-3 border-t border-slate-100">
                      <Link
                        to={`/student/quizzes/${quiz.id}`}
                        className={`inline-flex items-center gap-1.5 rounded-lg px-4 py-2 text-sm font-semibold transition-colors ${
                          quiz.hasCurrentStudentSubmitted
                            ? 'bg-emerald-50 text-emerald-700 hover:bg-emerald-100'
                            : 'bg-indigo-600 text-white hover:bg-indigo-700'
                        }`}
                      >
                        {quiz.hasCurrentStudentSubmitted ? 'Sonucumu ve Geri Bildirimi Gör' : 'Quizi Çöz'}
                        <ArrowRight className="h-4 w-4" />
                      </Link>
                    </div>
                  </div>
                ))}
              </div>
            </section>
          )}

          {exitTickets.length > 0 && (
            <section className="space-y-3">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <MessageSquareHeart className="h-5 w-5 text-emerald-600" />
                Exit Ticket Yoklamaları ({exitTickets.length})
              </h2>
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                {exitTickets.map((ticket) => (
                  <div
                    key={ticket.id}
                    className="flex flex-col justify-between rounded-2xl border border-emerald-200 bg-white p-5 shadow-sm"
                  >
                    <div>
                      <div className="flex items-center justify-between gap-2">
                        <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                          {ticket.prompts?.length || 0} Kısa Soru
                        </span>
                        {ticket.hasCurrentStudentResponded ? (
                          <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                            <CheckCircle2 className="h-3.5 w-3.5" />
                            Yanıtlandı ({ticket.currentStudentResponse?.confidenceRating}/5)
                          </span>
                        ) : ticket.status === 'Closed' ? (
                          <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-semibold text-slate-500">
                            Kapatıldı
                          </span>
                        ) : null}
                      </div>
                      <h3 className="mt-2.5 text-base font-bold text-slate-900">{ticket.title}</h3>
                    </div>

                    <div className="mt-4 border-t border-slate-100 pt-3">
                      <Link
                        to={`/student/exit-tickets/${ticket.id}`}
                        className={`inline-flex items-center gap-1.5 rounded-lg px-4 py-2 text-sm font-semibold transition-colors ${
                          ticket.hasCurrentStudentResponded
                            ? 'bg-emerald-50 text-emerald-700 hover:bg-emerald-100'
                            : 'bg-emerald-600 text-white hover:bg-emerald-700'
                        }`}
                      >
                        {ticket.hasCurrentStudentResponded
                          ? 'Yanıtımı Gör'
                          : ticket.status === 'Closed'
                            ? 'Detayı Gör'
                            : 'Exit Ticket Yanıtla'}
                        <ArrowRight className="h-4 w-4" />
                      </Link>
                    </div>
                  </div>
                ))}
              </div>
            </section>
          )}

          {published.materials.length > 0 && (
            <section className="space-y-3">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <FileText className="h-5 w-5 text-indigo-600" />
                Öğrenme Materyalleri ({published.materials.length})
              </h2>
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                {published.materials.map((mat) => (
                  <div key={mat.id} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
                          {MATERIAL_TYPE_LABELS[mat.materialType] || mat.materialType}
                        </span>
                        <h3 className="mt-2 text-base font-bold text-slate-900">{mat.title}</h3>
                      </div>
                      <Button variant="secondary" onClick={() => printMaterialDocument(mat)}>
                        <Printer className="h-4 w-4" />
                        PDF
                      </Button>
                    </div>
                    {mat.content?.overview && (
                      <p className="mt-2 text-sm text-slate-600">{mat.content.overview}</p>
                    )}
                    {mat.content?.sections?.length > 0 && (
                      <div className="mt-4 space-y-2 border-t border-slate-100 pt-3">
                        {mat.content.sections.map((sec, idx) => (
                          <div key={idx} className="rounded-lg bg-slate-50 p-3">
                            <p className="text-xs font-bold text-slate-800">{sec.heading}</p>
                            <p className="mt-1 text-xs leading-relaxed text-slate-600">{sec.body}</p>
                          </div>
                        ))}
                      </div>
                    )}
                  </div>
                ))}
              </div>
            </section>
          )}

          {published.activities.length > 0 && (
            <section className="space-y-3">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <Puzzle className="h-5 w-5 text-emerald-600" />
                Etkinlikler ({published.activities.length})
              </h2>
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                {published.activities.map((act) => (
                  <div key={act.id} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
                    <span className="rounded-full bg-emerald-50 px-2.5 py-0.5 text-xs font-semibold text-emerald-700">
                      {act.activityType} &bull; {act.durationMinutes} dk
                    </span>
                    <h3 className="mt-2 text-base font-bold text-slate-900">{act.title}</h3>
                    {act.content?.objective && (
                      <p className="mt-2 text-sm text-slate-600">{act.content.objective}</p>
                    )}
                    {act.content?.instructions?.length > 0 && (
                      <ol className="mt-3 list-decimal space-y-1 pl-5 text-xs text-slate-600">
                        {act.content.instructions.map((step, idx) => (
                          <li key={idx}>{step}</li>
                        ))}
                      </ol>
                    )}
                  </div>
                ))}
              </div>
            </section>
          )}

          {published.lessonPlans.length > 0 && (
            <section className="space-y-3">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <BookOpen className="h-5 w-5 text-indigo-600" />
                Ders Planları ({published.lessonPlans.length})
              </h2>
              <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
                {published.lessonPlans.map((plan) => (
                  <div key={plan.id} className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
                    <div className="flex items-start justify-between gap-2">
                      <div>
                        <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-semibold text-slate-700">
                          {MODEL_LABELS[plan.instructionalModel] || plan.instructionalModel} &bull; {plan.durationMinutes} dk
                        </span>
                        <h3 className="mt-2 text-base font-bold text-slate-900">{plan.title}</h3>
                      </div>
                      <Button variant="secondary" onClick={() => printLessonPlanDocument(plan)}>
                        <Printer className="h-4 w-4" />
                        PDF
                      </Button>
                    </div>
                    {plan.content?.summary && (
                      <p className="mt-2 text-sm text-slate-600">{plan.content.summary}</p>
                    )}
                  </div>
                ))}
              </div>
            </section>
          )}
        </div>
      )}
    </div>
  );
}

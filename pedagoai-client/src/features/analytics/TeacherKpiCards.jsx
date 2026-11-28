import { Award, CheckCircle2, MessageSquareHeart, Users } from 'lucide-react';

export default function TeacherKpiCards({ dashboard }) {
  if (!dashboard) return null;

  const cards = [
    {
      label: 'Ortalama Quiz Başarısı',
      value: `%${Number(dashboard.averageQuizScorePercentage || 0).toFixed(1)}`,
      sub: `${dashboard.totalSubmissionsCount} öğrenci gönderimi`,
      icon: Award,
      accent: 'bg-indigo-50 text-indigo-600',
    },
    {
      label: 'Tamamlama Oranı',
      value: `%${Number(dashboard.assignmentCompletionRatePercentage || 0).toFixed(1)}`,
      sub: `${dashboard.publishedQuizCount} yayınlanmış quiz`,
      icon: CheckCircle2,
      accent: 'bg-emerald-50 text-emerald-600',
    },
    {
      label: 'Exit Ticket Güven Ort.',
      value:
        dashboard.exitTicketSummary?.responseCount > 0
          ? `${Number(dashboard.averageExitTicketConfidence || 0).toFixed(2)} / 5`
          : '—',
      sub: `${dashboard.exitTicketSummary?.responseCount || 0} ders sonu yanıtı`,
      icon: MessageSquareHeart,
      accent: 'bg-amber-50 text-amber-600',
    },
    {
      label: 'Aktif Öğrenci',
      value: String(dashboard.activeStudentCount ?? 0),
      sub: `${dashboard.subject} • ${dashboard.gradeLevel}`,
      icon: Users,
      accent: 'bg-sky-50 text-sky-600',
    },
  ];

  return (
    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
      {cards.map((card) => {
        const Icon = card.icon;
        return (
          <div
            key={card.label}
            className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm"
          >
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                  {card.label}
                </p>
                <p className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
                  {card.value}
                </p>
                <p className="mt-1 text-xs text-slate-500">{card.sub}</p>
              </div>
              <div
                className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-xl ${card.accent}`}
              >
                <Icon className="h-5 w-5" />
              </div>
            </div>
          </div>
        );
      })}
    </div>
  );
}

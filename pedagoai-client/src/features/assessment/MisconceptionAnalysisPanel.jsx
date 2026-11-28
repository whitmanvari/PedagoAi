import { AlertTriangle, CheckCircle2, Info, Lightbulb, Share2 } from 'lucide-react';
import Button from '../../components/common/Button';

const SEVERITY_STYLES = {
  High: { label: 'Yüksek Öncelik', classes: 'bg-rose-50 text-rose-700 ring-1 ring-rose-600/20' },
  Medium: { label: 'Orta Öncelik', classes: 'bg-amber-50 text-amber-800 ring-1 ring-amber-600/20' },
  Low: { label: 'Düşük Öncelik', classes: 'bg-sky-50 text-sky-700 ring-1 ring-sky-600/20' },
};

export default function MisconceptionAnalysisPanel({
  analysisRecord,
  isTeacher = false,
  onApproveForStudent = null,
  approving = false,
}) {
  if (!analysisRecord?.analysis) return null;

  const { analysis, isTeacherApproved, isFallback } = analysisRecord;

  return (
    <div className="space-y-4 rounded-2xl border border-indigo-200 bg-indigo-50/40 p-5">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <div className="flex flex-wrap items-center gap-2">
            <h3 className="text-base font-bold text-slate-900">
              AI Kavram Yanılgısı (Misconception) Analizi
            </h3>
            {isTeacher && (
              <span
                className={`rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                  isTeacherApproved
                    ? 'bg-emerald-50 text-emerald-700'
                    : 'bg-amber-50 text-amber-800'
                }`}
              >
                {isTeacherApproved ? 'Öğrenciyle Paylaşıldı' : 'Öğretmen Onayı Bekliyor'}
              </span>
            )}
          </div>
          <p className="mt-1 text-sm text-slate-600">{analysis.overallSummary}</p>
        </div>

        {isTeacher && !isTeacherApproved && onApproveForStudent && (
          <Button onClick={() => onApproveForStudent(analysisRecord.id)} loading={approving}>
            <Share2 className="h-4 w-4" />
            Geri Bildirimi Öğrenciye Paylaş
          </Button>
        )}
      </div>

      {isFallback && isTeacher && (
        <div className="flex items-start gap-2 rounded-xl border border-sky-200 bg-sky-50 px-3.5 py-2.5 text-xs text-sky-900">
          <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
          <span>API anahtarı tanımlı olmadığı için örnek analiz üretildi.</span>
        </div>
      )}

      {analysis.studentConstructiveFeedback && (
        <div className="rounded-xl border border-emerald-200 bg-emerald-50/70 p-4">
          <p className="flex items-center gap-1.5 text-xs font-bold uppercase tracking-wide text-emerald-800">
            <Lightbulb className="h-4 w-4" />
            Öğrenciye Yönelik Yapıcı Geri Bildirim
          </p>
          <p className="mt-1.5 text-sm leading-relaxed text-emerald-950">
            {analysis.studentConstructiveFeedback}
          </p>
        </div>
      )}

      {analysis.misconceptions?.length > 0 && (
        <div className="space-y-3">
          {analysis.misconceptions.map((item, idx) => {
            const sev = SEVERITY_STYLES[item.severity] || SEVERITY_STYLES.Medium;
            return (
              <div key={idx} className="rounded-xl border border-slate-200 bg-white p-4 shadow-xs">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex items-center gap-2">
                    <AlertTriangle className="h-4 w-4 text-amber-600" />
                    <span className="text-sm font-bold text-slate-900">{item.misconceptionTitle}</span>
                    {item.concept && (
                      <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs font-medium text-slate-600">
                        {item.concept}
                      </span>
                    )}
                  </div>
                  {isTeacher && (
                    <span className={`rounded-full px-2.5 py-0.5 text-xs font-semibold ${sev.classes}`}>
                      {sev.label}
                    </span>
                  )}
                </div>

                {item.likelyCause && (
                  <p className="mt-2 text-xs leading-relaxed text-slate-600">
                    <strong className="text-slate-800">Olası Neden:</strong> {item.likelyCause}
                  </p>
                )}

                {item.studentFeedback && (
                  <p className="mt-2 text-xs leading-relaxed text-emerald-800">
                    <strong>Gelişim Önerisi:</strong> {item.studentFeedback}
                  </p>
                )}

                {isTeacher && item.teacherRecommendation && (
                  <p className="mt-2 rounded-lg bg-indigo-50/70 px-3 py-2 text-xs leading-relaxed text-indigo-900">
                    <strong>Öğretmen İçin Düzeltici Öneri:</strong> {item.teacherRecommendation}
                  </p>
                )}
              </div>
            );
          })}
        </div>
      )}

      {isTeacher && analysis.teacherActionSteps?.length > 0 && (
        <div className="rounded-xl border border-slate-200 bg-white p-4">
          <p className="text-xs font-bold uppercase tracking-wide text-slate-500">
            Sonraki Ders İçin Önerilen Adımlar
          </p>
          <ul className="mt-2 space-y-1.5">
            {analysis.teacherActionSteps.map((step, idx) => (
              <li key={idx} className="flex items-start gap-2 text-xs text-slate-700">
                <CheckCircle2 className="mt-0.5 h-3.5 w-3.5 shrink-0 text-indigo-600" />
                <span>{step}</span>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}

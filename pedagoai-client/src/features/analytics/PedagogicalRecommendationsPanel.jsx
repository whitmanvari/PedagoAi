import { useNavigate } from 'react-router-dom';
import {
  ArrowRight,
  Check,
  CheckCheck,
  Lightbulb,
  Sparkles,
} from 'lucide-react';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';
import { MODEL_LABELS } from '../../utils/printExport';

const PRIORITY_STYLE = {
  High: { label: 'Yüksek Öncelik', cls: 'bg-rose-50 text-rose-700 border-rose-200' },
  Medium: { label: 'Orta Öncelik', cls: 'bg-amber-50 text-amber-700 border-amber-200' },
  Low: { label: 'Düşük Öncelik', cls: 'bg-sky-50 text-sky-700 border-sky-200' },
};

const STATUS_STYLE = {
  New: { label: 'Yeni', cls: 'bg-indigo-50 text-indigo-700' },
  Acknowledged: { label: 'İncelendi', cls: 'bg-amber-50 text-amber-700' },
  Applied: { label: 'Uygulandı', cls: 'bg-emerald-50 text-emerald-700' },
};

export default function PedagogicalRecommendationsPanel({
  classroom,
  recommendations = [],
  loading,
  generating,
  onGenerate,
  onUpdateStatus,
}) {
  const navigate = useNavigate();

  const handleTransferToLessonPlanner = (item) => {
    navigate('/teacher/studio/lesson-plans', {
      state: {
        prefill: {
          subject: classroom?.subject || '',
          gradeLevel: classroom?.gradeLevel || '',
          topic: item.targetArea || '',
          instructionalModel: item.recommendedInstructionalModel || 'FiveE',
          targetOutcomes: `${item.evidenceFromMetrics}\nÖnerilen Odak: ${item.suggestedAction}`,
        },
      },
    });
  };

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <div className="flex flex-col gap-3 border-b border-slate-100 pb-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
            <Sparkles className="h-5 w-5 text-indigo-600" />
            Gerçek Veriye Dayalı AI Pedagojik Öneriler
          </h2>
          <p className="text-xs text-slate-500">
            Quiz başarısı, Bloom dağılımı, kavram yanılgıları ve Exit Ticket verilerinin anonim
            özeti üzerinden sonraki ders için somut eylem planı üretilir.
          </p>
        </div>

        <Button onClick={onGenerate} loading={generating}>
          <Sparkles className="h-4 w-4" />
          {generating ? 'Analiz Ediliyor...' : 'Yeni Pedagojik Öneri Üret'}
        </Button>
      </div>

      <div className="mt-5 space-y-5">
        {generating && (
          <LoadingSpinner
            ai
            message="PedagoAI sınıfınızın gerçek metriklerinden pedagojik öneriler hazırlıyor..."
          />
        )}

        {loading ? (
          <LoadingSpinner message="Pedagojik öneriler yükleniyor..." />
        ) : recommendations.length === 0 ? (
          <EmptyState
            icon={Lightbulb}
            title="Henüz pedagojik öneri üretilmedi"
            description="Sınıfınızın mevcut quiz, Bloom ve Exit Ticket verilerinden gerçek kanıta dayalı öğretim iyileştirme önerileri üretmek için yukarıdaki butona tıklayın."
          />
        ) : (
          <div className="space-y-5">
            {recommendations.map((rec) => {
              const statusMeta = STATUS_STYLE[rec.status] || STATUS_STYLE.New;
              return (
                <div
                  key={rec.id}
                  className="rounded-2xl border border-indigo-100 bg-gradient-to-br from-white to-indigo-50/30 p-5"
                >
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <div className="flex flex-wrap items-center gap-2">
                      <span
                        className={`rounded-full px-2.5 py-0.5 text-xs font-semibold ${statusMeta.cls}`}
                      >
                        {statusMeta.label}
                      </span>
                      <span className="text-xs text-slate-500">
                        {new Date(rec.createdAt).toLocaleString('tr-TR', {
                          day: '2-digit',
                          month: 'short',
                          year: 'numeric',
                          hour: '2-digit',
                          minute: '2-digit',
                        })}
                      </span>
                      {rec.modelName && (
                        <span className="rounded-full bg-slate-100 px-2 py-0.5 text-[11px] font-medium text-slate-600">
                          {rec.isFallback ? 'Yerel Yedek Analiz' : rec.modelName}
                        </span>
                      )}
                    </div>

                    <div className="flex items-center gap-2">
                      {rec.status === 'New' && (
                        <button
                          type="button"
                          onClick={() => onUpdateStatus(rec.id, 'Acknowledged')}
                          className="inline-flex items-center gap-1 rounded-lg border border-slate-200 bg-white px-2.5 py-1 text-xs font-semibold text-slate-700 hover:bg-slate-50"
                        >
                          <Check className="h-3.5 w-3.5" />
                          İncelendi
                        </button>
                      )}
                      {rec.status !== 'Applied' && (
                        <button
                          type="button"
                          onClick={() => onUpdateStatus(rec.id, 'Applied')}
                          className="inline-flex items-center gap-1 rounded-lg border border-emerald-200 bg-emerald-50 px-2.5 py-1 text-xs font-semibold text-emerald-700 hover:bg-emerald-100"
                        >
                          <CheckCheck className="h-3.5 w-3.5" />
                          Uygulandı İşaretle
                        </button>
                      )}
                    </div>
                  </div>

                  {rec.overallAssessment && (
                    <p className="mt-3 text-sm leading-relaxed text-slate-700">
                      {rec.overallAssessment}
                    </p>
                  )}

                  <div className="mt-4 grid grid-cols-1 gap-3 lg:grid-cols-2">
                    {rec.recommendations.map((item, idx) => {
                      const prio = PRIORITY_STYLE[item.priority] || PRIORITY_STYLE.Medium;
                      const modelLabel =
                        MODEL_LABELS[item.recommendedInstructionalModel] ||
                        item.recommendedInstructionalModel;

                      return (
                        <div
                          key={idx}
                          className="flex flex-col justify-between rounded-xl border border-slate-200 bg-white p-4 shadow-xs"
                        >
                          <div>
                            <div className="flex flex-wrap items-center justify-between gap-2">
                              <span
                                className={`rounded-full border px-2 py-0.5 text-[11px] font-semibold ${prio.cls}`}
                              >
                                {prio.label}
                              </span>
                              <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-[11px] font-semibold text-indigo-700">
                                {modelLabel}
                              </span>
                            </div>

                            <h4 className="mt-2.5 text-sm font-bold text-slate-900">
                              {item.targetArea}
                            </h4>

                            <p className="mt-1.5 text-xs text-slate-500">
                              <span className="font-semibold text-slate-700">Veri Kanıtı: </span>
                              {item.evidenceFromMetrics}
                            </p>

                            <p className="mt-2 text-xs leading-relaxed text-slate-700">
                              <span className="font-semibold text-slate-900">Önerilen Eylem: </span>
                              {item.suggestedAction}
                            </p>
                          </div>

                          <div className="mt-3 border-t border-slate-100 pt-2.5">
                            <button
                              type="button"
                              onClick={() => handleTransferToLessonPlanner(item)}
                              className="inline-flex items-center gap-1.5 text-xs font-semibold text-indigo-600 hover:text-indigo-700"
                            >
                              Yeni Ders Planına Aktar
                              <ArrowRight className="h-3.5 w-3.5" />
                            </button>
                          </div>
                        </div>
                      );
                    })}
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>
    </div>
  );
}

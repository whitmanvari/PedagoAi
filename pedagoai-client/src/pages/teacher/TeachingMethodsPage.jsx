import { useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { AlertCircle, CheckCircle2, Compass, Info, Sparkles } from 'lucide-react';
import { recommendTeachingMethods } from '../../store/studioSlice';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import Input from '../../components/common/Input';
import EmptyState from '../../components/common/EmptyState';
import StudioNavigationTabs from '../../features/studio/StudioNavigationTabs';

export default function TeachingMethodsPage() {
  const dispatch = useDispatch();
  const { methodRecommendations, generating } = useSelector((state) => state.studio);

  const [form, setForm] = useState({
    subject: '',
    gradeLevel: '',
    topic: '',
    learningObjectives: '',
    classContext: '',
  });
  const [formError, setFormError] = useState(null);

  const handleSubmit = async (event) => {
    event.preventDefault();
    if (!form.subject.trim() || !form.gradeLevel.trim() || !form.topic.trim()) {
      setFormError('Ders, sınıf düzeyi ve konu alanları zorunludur.');
      return;
    }
    setFormError(null);

    const result = await dispatch(
      recommendTeachingMethods({
        ...form,
        learningObjectives: form.learningObjectives.trim() || null,
        classContext: form.classContext.trim() || null,
      })
    );

    if (recommendTeachingMethods.fulfilled.match(result)) {
      dispatch(addToast({ type: 'success', message: 'Öğretim yöntemi önerileri hazırlandı.' }));
    } else {
      setFormError(result.payload?.message || 'Öneriler alınamadı.');
    }
  };

  const methods = methodRecommendations?.recommendedMethods || [];

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold tracking-tight text-slate-900">AI Teaching Studio</h1>
        <p className="mt-1 text-sm text-slate-600">
          Konu, sınıf düzeyi ve öğrenme hedeflerinize en uygun pedagojik yöntem önerilerini alın.
        </p>
      </div>

      <StudioNavigationTabs />

      <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
        <h2 className="text-base font-bold text-slate-900">Öğretim Yöntemi Önerici</h2>
        <form onSubmit={handleSubmit} className="mt-4 space-y-4">
          {formError && (
            <div className="flex items-start gap-2 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{formError}</span>
            </div>
          )}

          <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
            <Input
              id="tm-subject"
              label="Ders"
              placeholder="Örn. Matematik"
              value={form.subject}
              onChange={(e) => setForm({ ...form, subject: e.target.value })}
            />
            <Input
              id="tm-grade"
              label="Sınıf Düzeyi"
              placeholder="Örn. 9. Sınıf"
              value={form.gradeLevel}
              onChange={(e) => setForm({ ...form, gradeLevel: e.target.value })}
            />
            <Input
              id="tm-topic"
              label="Konu"
              placeholder="Örn. Fonksiyon Kavramı"
              value={form.topic}
              onChange={(e) => setForm({ ...form, topic: e.target.value })}
            />
          </div>

          <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
            <Input
              id="tm-objectives"
              label="Öğrenme Kazanımları (Opsiyonel)"
              placeholder="Örn. Günlük yaşam ilişkilerini fonksiyon olarak modeller."
              value={form.learningObjectives}
              onChange={(e) => setForm({ ...form, learningObjectives: e.target.value })}
            />
            <Input
              id="tm-context"
              label="Sınıf Profili / Bağlam (Opsiyonel)"
              placeholder="Örn. 28 kişilik, görsel öğrenmeye yatkın sınıf"
              value={form.classContext}
              onChange={(e) => setForm({ ...form, classContext: e.target.value })}
            />
          </div>

          <div className="flex justify-end">
            <Button type="submit" loading={generating}>
              <Sparkles className="h-4 w-4" />
              Yöntem Önerisi Al
            </Button>
          </div>
        </form>
      </div>

      {methodRecommendations?.isFallback && (
        <div className="flex items-start gap-2.5 rounded-xl border border-sky-200 bg-sky-50 px-4 py-3 text-xs text-sky-900">
          <Info className="mt-0.5 h-4 w-4 shrink-0 text-sky-600" />
          <span>
            API anahtarı tanımlı olmadığı için örnek yöntem önerileri gösteriliyor.
          </span>
        </div>
      )}

      {methods.length === 0 ? (
        <EmptyState
          icon={Compass}
          title="Henüz yöntem önerisi alınmadı"
          description="Ders bilgilerinizi girerek konunuz için en uygun öğretim yaklaşımlarını gerekçeleriyle karşılaştırabilirsiniz."
        />
      ) : (
        <div className="grid grid-cols-1 gap-5 lg:grid-cols-3">
          {methods.map((method, idx) => (
            <div
              key={`${method.methodName}-${idx}`}
              className="flex flex-col justify-between rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
            >
              <div>
                <div className="flex items-start justify-between gap-3">
                  <h3 className="text-base font-bold text-slate-900">{method.methodName}</h3>
                  <span className="shrink-0 rounded-full bg-indigo-50 px-2.5 py-1 text-xs font-bold text-indigo-700">
                    %{method.suitabilityScore}
                  </span>
                </div>

                <div className="mt-3 h-2 w-full overflow-hidden rounded-full bg-slate-100">
                  <div
                    className="h-full rounded-full bg-indigo-600"
                    style={{ width: `${Math.min(100, Math.max(5, method.suitabilityScore))}%` }}
                  />
                </div>

                {method.bestForStage && (
                  <p className="mt-3 text-xs font-semibold text-emerald-700">
                    En Uygun Aşama: {method.bestForStage}
                  </p>
                )}

                <p className="mt-2.5 text-sm leading-relaxed text-slate-600">
                  {method.pedagogicalRationale}
                </p>

                {method.classroomApplicationTips?.length > 0 && (
                  <div className="mt-4 border-t border-slate-100 pt-4">
                    <p className="text-xs font-bold uppercase tracking-wide text-slate-500">
                      Sınıf İçi Uygulama İpuçları
                    </p>
                    <ul className="mt-2 space-y-1.5">
                      {method.classroomApplicationTips.map((tip, tipIdx) => (
                        <li key={tipIdx} className="flex items-start gap-2 text-xs text-slate-600">
                          <CheckCircle2 className="mt-0.5 h-3.5 w-3.5 shrink-0 text-emerald-600" />
                          <span>{tip}</span>
                        </li>
                      ))}
                    </ul>
                  </div>
                )}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

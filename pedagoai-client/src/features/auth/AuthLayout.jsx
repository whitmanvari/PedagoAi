import { CheckCircle2, GraduationCap, ShieldCheck, Sparkles } from 'lucide-react';
import PedagoMascot from '../../components/common/PedagoMascot';
import PedagoFooter from '../../components/layout/PedagoFooter';

const HIGHLIGHTS = [
  {
    icon: Sparkles,
    title: 'Yapay Zeka Destekli Öğretim Tasarımı',
    description:
      '5E, PBL, Inquiry ve daha fazlasıyla pedagojik modellere uygun ders planları ve materyaller.',
  },
  {
    icon: CheckCircle2,
    title: 'Öğretmen Onaylı Güvenli Döngü',
    description: 'Hiçbir AI çıktısı veya açık uçlu değerlendirme öğretmen onayı olmadan yayınlanmaz.',
  },
  {
    icon: ShieldCheck,
    title: 'KVKK Uyumlu Veri Gizliliği',
    description: 'Rol tabanlı yetkilendirme ve dış AI servislerine sıfır kişisel veri (PII) aktarımı.',
  },
];

export default function AuthLayout({ title, subtitle, children }) {
  return (
    <div className="flex min-h-screen flex-col">
      <div className="pedago-atmosphere grid flex-1 lg:grid-cols-12">
        <div className="relative hidden overflow-hidden bg-gradient-to-br from-[#141726] via-[#1E2238] to-[#11131C] p-12 text-white lg:col-span-5 lg:flex lg:flex-col lg:justify-between">
          <div
            aria-hidden="true"
            className="pointer-events-none absolute -right-24 -top-24 h-72 w-72 rounded-full bg-indigo-500/20 blur-3xl"
          />
          <div
            aria-hidden="true"
            className="pointer-events-none absolute -bottom-24 -left-16 h-64 w-64 rounded-full bg-amber-400/15 blur-3xl"
          />

          <div className="relative z-10">
            <div className="flex items-center gap-3">
              <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-white/10 ring-1 ring-white/15 backdrop-blur-sm">
                <GraduationCap className="h-6 w-6 text-amber-200" />
              </div>
              <div>
                <span className="font-serif text-2xl font-semibold tracking-tight">PedagoAI</span>
                <p className="text-xs text-indigo-200/75">AI Teaching &amp; Learning Analytics</p>
              </div>
            </div>

            <div className="mt-12 flex items-center gap-4 rounded-2xl border border-white/10 bg-white/5 p-4 backdrop-blur-sm">
              <PedagoMascot size="md" mood="happy" />
              <div>
                <span className="inline-flex items-center rounded-full bg-amber-400/15 px-2.5 py-0.5 text-[11px] font-semibold text-amber-200">
                  Pedagojik AI Rehberi
                </span>
                <p className="mt-1 text-xs leading-relaxed text-indigo-100/80">
                  Ders tasarımından Bloom analizine, Sokratik rehberlikten gerçek veriye dayalı
                  analitiğe kadar yanında.
                </p>
              </div>
            </div>

            <div className="mt-10">
              <h1 className="font-serif text-3xl font-semibold leading-tight tracking-tight text-white">
                Ders planlamadan öğrenme analitiğine tek akıllı platform.
              </h1>
              <p className="mt-3 text-xs leading-relaxed text-indigo-100/70">
                Instructional Design &rarr; AI Content Creation &rarr; Classroom Implementation
                &rarr; Assessment &rarr; Learning Analytics &rarr; Instructional Improvement
              </p>
            </div>

            <div className="mt-9 space-y-4">
              {HIGHLIGHTS.map((item) => {
                const Icon = item.icon;
                return (
                  <div key={item.title} className="flex items-start gap-3.5">
                    <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-white/10 text-amber-200">
                      <Icon className="h-4 w-4" />
                    </div>
                    <div>
                      <h3 className="text-sm font-semibold text-white">{item.title}</h3>
                      <p className="mt-0.5 text-xs leading-relaxed text-indigo-100/75">
                        {item.description}
                      </p>
                    </div>
                  </div>
                );
              })}
            </div>
          </div>

          <p className="relative z-10 text-xs text-indigo-200/55">
            &copy; {new Date().getFullYear()} PedagoAI &bull; Eğitimde Sorumlu ve Denetlenebilir
            Yapay Zekâ
          </p>
        </div>

        <div className="flex flex-col justify-center px-6 py-12 sm:px-12 lg:col-span-7">
          <div className="mx-auto w-full max-w-md">
            <div className="mb-8 flex items-center justify-between lg:hidden">
              <div className="flex items-center gap-2.5">
                <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-slate-900 text-amber-200">
                  <GraduationCap className="h-5 w-5" />
                </div>
                <span className="font-serif text-xl font-semibold text-slate-900">PedagoAI</span>
              </div>
              <PedagoMascot size="sm" mood="happy" />
            </div>

            <div className="rounded-3xl border border-stone-200/90 bg-white/95 p-8 shadow-sm backdrop-blur-sm">
              <div className="mb-6">
                <h2 className="font-serif text-2xl font-semibold tracking-tight text-slate-900">
                  {title}
                </h2>
                <p className="mt-1.5 text-sm text-slate-600">{subtitle}</p>
              </div>
              {children}
            </div>
          </div>
        </div>
      </div>

      <PedagoFooter />
    </div>
  );
}

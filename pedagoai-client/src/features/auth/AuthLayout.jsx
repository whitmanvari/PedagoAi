import { CheckCircle2, GraduationCap, ShieldCheck, Sparkles } from 'lucide-react';

const HIGHLIGHTS = [
  {
    icon: Sparkles,
    title: 'Yapay Zeka Destekli Öğretim Tasarımı',
    description: '5E, PBL, Inquiry ve daha fazlasıyla pedagojik modellere uygun ders planları ve materyaller.',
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
    <div className="grid min-h-screen bg-slate-50 lg:grid-cols-12">
      <div className="relative hidden overflow-hidden bg-gradient-to-br from-indigo-950 via-indigo-900 to-slate-900 p-12 text-white lg:col-span-5 lg:flex lg:flex-col lg:justify-between">
        <div>
          <div className="flex items-center gap-3">
            <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-white/15 backdrop-blur-sm">
              <GraduationCap className="h-6 w-6 text-indigo-200" />
            </div>
            <div>
              <span className="text-2xl font-bold tracking-tight">PedagoAI</span>
              <p className="text-xs text-indigo-200/80">AI Teaching & Learning Analytics</p>
            </div>
          </div>

          <div className="mt-14">
            <span className="inline-flex items-center rounded-full bg-indigo-500/20 px-3 py-1 text-xs font-semibold text-indigo-200 ring-1 ring-inset ring-indigo-400/30">
              Kapalı Pedagojik Öğretim Döngüsü
            </span>
            <h1 className="mt-4 text-3xl font-bold leading-tight tracking-tight">
              Ders planlamadan öğrenme analitiğine tek akıllı platform.
            </h1>
            <p className="mt-4 text-sm leading-relaxed text-indigo-100/80">
              Instructional Design &rarr; AI Content Creation &rarr; Classroom Implementation &rarr;
              Assessment &rarr; Learning Analytics &rarr; Instructional Improvement
            </p>
          </div>

          <div className="mt-10 space-y-5">
            {HIGHLIGHTS.map((item) => {
              const Icon = item.icon;
              return (
                <div key={item.title} className="flex items-start gap-3.5">
                  <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg bg-white/10 text-indigo-200">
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

        <p className="text-xs text-indigo-200/60">
          &copy; {new Date().getFullYear()} PedagoAI &bull; Eğitimde Sorumlu ve Denetlenebilir Yapay Zeka
        </p>
      </div>

      <div className="flex flex-col justify-center px-6 py-12 sm:px-12 lg:col-span-7">
        <div className="mx-auto w-full max-w-md">
          <div className="mb-8 flex items-center gap-2.5 lg:hidden">
            <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-indigo-600 text-white">
              <GraduationCap className="h-5 w-5" />
            </div>
            <span className="text-xl font-bold text-slate-900">PedagoAI</span>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-white p-8 shadow-sm">
            <div className="mb-6">
              <h2 className="text-2xl font-bold tracking-tight text-slate-900">{title}</h2>
              <p className="mt-1.5 text-sm text-slate-600">{subtitle}</p>
            </div>
            {children}
          </div>
        </div>
      </div>
    </div>
  );
}

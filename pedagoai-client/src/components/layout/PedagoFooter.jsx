import { Link } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { ArrowUpRight, GraduationCap, ShieldCheck } from 'lucide-react';

export default function PedagoFooter() {
  const { isAuthenticated, role } = useSelector((state) => state.auth);

  const quickLinks = !isAuthenticated
    ? [
        { label: 'Giriş Yap', to: '/login' },
        { label: 'Hesap Oluştur', to: '/register' },
      ]
    : role === 'Teacher'
      ? [
          { label: 'Öğretmen Paneli', to: '/teacher/dashboard' },
          { label: 'Sınıflarım', to: '/teacher/classrooms' },
          { label: 'Ders Planlayıcı', to: '/teacher/studio/lesson-plans' },
          { label: 'Ölçme & Değerlendirme', to: '/teacher/assessments' },
          { label: 'Öğrenme Analitiği', to: '/teacher/analytics' },
        ]
      : role === 'Admin'
        ? [
            { label: 'Yönetici Paneli', to: '/admin/dashboard' },
            { label: 'Kullanıcı Yönetimi', to: '/admin/users' },
            { label: 'AI Kullanım & Denetim', to: '/admin/ai-usage' },
          ]
        : [
            { label: 'Çalışma Alanım', to: '/student/workspace' },
            { label: 'Sınıflarım', to: '/student/classrooms' },
            { label: 'Sokratik Asistan', to: '/student/socratic' },
            { label: 'Gelişim Takibim', to: '/student/progress' },
          ];

  return (
    <footer className="relative overflow-hidden border-t border-white/10 bg-[#0E1015] text-slate-300">
      <div className="pointer-events-none absolute inset-x-0 top-0 h-px bg-gradient-to-r from-transparent via-indigo-400/40 to-transparent" />

      <div className="relative z-10 mx-auto max-w-7xl px-6 pb-8 pt-14 sm:px-8">
        <div className="grid grid-cols-1 gap-10 md:grid-cols-12">
          <div className="space-y-4 md:col-span-5">
            <div className="flex items-center gap-3">
              <div className="flex h-10 w-10 items-center justify-center rounded-xl bg-white/10 text-indigo-300 ring-1 ring-white/15">
                <GraduationCap className="h-5 w-5" />
              </div>
              <div>
                <span className="font-serif text-xl font-semibold tracking-tight text-white">
                  PedagoAI
                </span>
                <p className="text-[11px] uppercase tracking-widest text-slate-400">
                  Öğretim Tasarımı &amp; Analitik
                </p>
              </div>
            </div>
            <p className="max-w-sm text-sm leading-relaxed text-slate-400">
              Ders planlama, Bloom taksonomili ölçme-değerlendirme, Sokratik rehberlik ve gerçek
              veriye dayalı öğrenme analitiğini tek döngüde buluşturan eğitim platformu.
            </p>
            <div className="inline-flex items-center gap-2 rounded-full border border-emerald-500/20 bg-emerald-500/10 px-3 py-1 text-xs font-medium text-emerald-300">
              <ShieldCheck className="h-3.5 w-3.5" />
              KVKK Uyumlu • Öğretmen Onaylı AI Döngüsü
            </div>
          </div>

          <div className="md:col-span-3">
            <h3 className="text-xs font-semibold uppercase tracking-widest text-slate-500">
              Hızlı Erişim
            </h3>
            <ul className="mt-4 space-y-2.5 text-sm">
              {quickLinks.map((item) => (
                <li key={item.to}>
                  <Link
                    to={item.to}
                    className="group inline-flex items-center gap-1 text-slate-300 transition-colors hover:text-white"
                  >
                    {item.label}
                    <ArrowUpRight className="h-3.5 w-3.5 opacity-0 transition-all group-hover:translate-x-0.5 group-hover:-translate-y-0.5 group-hover:opacity-100" />
                  </Link>
                </li>
              ))}
            </ul>
          </div>

          <div className="md:col-span-2">
            <h3 className="text-xs font-semibold uppercase tracking-widest text-slate-500">
              Pedagojik Döngü
            </h3>
            <ul className="mt-4 space-y-2 text-sm text-slate-400">
              <li>5E &amp; PBL Ders Planı</li>
              <li>6 Seviyeli Bloom</li>
              <li>Kavram Yanılgısı Analizi</li>
              <li>Sokratik Rehberlik</li>
              <li>Exit Ticket &amp; Analitik</li>
            </ul>
          </div>

          <div className="md:col-span-2">
            <h3 className="text-xs font-semibold uppercase tracking-widest text-slate-500">
              Güvenlik İlkeleri
            </h3>
            <ul className="mt-4 space-y-2 text-sm text-slate-400">
              <li>Sıfır PII Aktarımı</li>
              <li>Rol Bazlı Erişim</li>
              <li>Taslak &rarr; Onay Kapısı</li>
              <li>Hız Sınırlama Koruması</li>
            </ul>
          </div>
        </div>

        <div className="mt-12 flex flex-col items-start justify-between gap-3 border-t border-white/10 pt-6 text-xs text-slate-500 sm:flex-row sm:items-center">
          <p>&copy; {new Date().getFullYear()} PedagoAI. Eğitimde sorumlu ve denetlenebilir yapay zekâ.</p>
          <p className="text-slate-500">Öğretmen Kontrolü • Şeffaf Analitik</p>
        </div>
      </div>

      <div
        aria-hidden="true"
        className="pointer-events-none select-none overflow-hidden px-2 pb-1 text-center"
      >
        <p className="font-serif text-[16vw] font-bold leading-[0.82] tracking-[-0.04em] text-white/[0.045] sm:text-[13vw] lg:text-[148px]">
          PEDAGOAI
        </p>
      </div>
    </footer>
  );
}

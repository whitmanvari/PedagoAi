import { useSelector } from 'react-redux';
import { BarChart3, ClipboardCheck, Sparkles, Users } from 'lucide-react';
import ModuleCard from '../../components/common/ModuleCard';
import PedagoMascot from '../../components/common/PedagoMascot';
import NotebookNotesCarousel from '../../components/common/NotebookNotesCarousel';

const TEACHER_NOTES = [
  {
    tag: 'Ders Tasarımı',
    title: '5E ile Keşif Odaklı Ders Akışı',
    body: 'Yeni bir konuya başlarken Engage adımında öğrencilerin ön bilgilerini yoklayan kısa bir soru eklemek derse katılımı belirgin biçimde artırır.',
    to: '/teacher/studio/lesson-plans',
    actionLabel: 'Plan Oluştur',
  },
  {
    tag: 'Bloom Dengesi',
    title: 'Üst Düzey Bilişsel Sorular Ekleyin',
    body: 'Quizlerde Hatırlama ve Anlama sorularının yanına Analiz, Değerlendirme veya Yaratma düzeyinde en az 1-2 soru yerleştirmek kavramsal derinliği ölçer.',
    to: '/teacher/assessments',
    actionLabel: 'Quiz Hazırla',
  },
  {
    tag: 'Öğrenci Sesleri',
    title: 'Ders Sonunu Exit Ticket ile Kapatın',
    body: '1-5 güven ölçeğiyle alınan hızlı geri bildirimler, bir sonraki derste hangi kavramın tekrar edilmesi gerektiğini dakikalar içinde gösterir.',
    to: '/teacher/analytics',
    actionLabel: 'Analitiğe Git',
  },
  {
    tag: 'Sokratik Rehberlik',
    title: 'Sınıf Bazlı Asistan İznini Yönetin',
    body: 'Sokratik AI asistanı yalnızca izin verdiğiniz sınıflarda açılır ve öğrencilere doğrudan cevap yerine yönlendirici ipuçları sunar.',
    to: '/teacher/classrooms',
    actionLabel: 'Sınıfları Yönet',
  },
];

export default function TeacherDashboardPage() {
  const { user } = useSelector((state) => state.auth);

  return (
    <div className="space-y-8">
      <div className="relative overflow-hidden rounded-3xl border border-stone-200/80 bg-gradient-to-br from-[#191D2E] via-[#262B47] to-[#1D2438] p-7 text-white shadow-sm">
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -right-12 -top-12 h-56 w-56 rounded-full bg-amber-300/15 blur-3xl"
        />
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -bottom-16 left-1/3 h-48 w-48 rounded-full bg-emerald-400/15 blur-3xl"
        />

        <div className="relative z-10 flex flex-col items-start justify-between gap-6 sm:flex-row sm:items-center">
          <div>
            <span className="inline-flex rounded-full bg-white/12 px-3 py-1 text-xs font-semibold text-amber-200 ring-1 ring-white/15">
              Öğretmen Çalışma Alanı
            </span>
            <h1 className="mt-3 font-serif text-3xl font-semibold tracking-tight text-white">
              Merhaba, {user?.firstName} {user?.lastName}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-relaxed text-indigo-100/85">
              Ders planlama, sınıf yönetimi, Bloom taksonomili ölçme-değerlendirme ve gerçek veriye
              dayalı öğrenme analitiği araçlarına tek yerden ulaşabilirsiniz.
            </p>
          </div>

          <div className="flex items-center gap-3 rounded-2xl border border-white/10 bg-white/8 px-4 py-3 backdrop-blur-sm">
            <PedagoMascot size="md" mood="happy" />
            <div className="text-xs">
              <p className="font-semibold text-white">PedagoAI Yardımcın Hazır</p>
              <p className="mt-0.5 text-indigo-200/80">Tüm çıktılar öğretmen onaylıdır.</p>
            </div>
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-2">
        <ModuleCard
          icon={Users}
          badge="Aktif"
          tone="mint"
          previewTags={['Katılım Kodu', 'Sokratik Ayar']}
          title="Classroom Hub"
          description="Sınıf oluşturma, katılım kodu yönetimi, öğrenci listeleri ve sınıf düzenleme."
          to="/teacher/classrooms"
          actionLabel="Sınıflarıma Git"
        />
        <ModuleCard
          icon={Sparkles}
          badge="Aktif"
          tone="butter"
          previewTags={['5E & PBL', 'PDF Çıktı']}
          title="AI Teaching Studio"
          description="5E, Direct, Inquiry, PBL ve Cooperative ders planlayıcı, öğretim yöntemi önerici, etkinlik ve materyal üretici."
          to="/teacher/studio/lesson-plans"
          actionLabel="Stüdyoyu Aç"
        />
        <ModuleCard
          icon={ClipboardCheck}
          badge="Aktif"
          tone="lavender"
          previewTags={['6 Seviye Bloom', 'Kavram Yanılgısı']}
          title="AI Learning & Assessment"
          description="Bloom taksonomili quiz üretici, deterministik ve öğretmen onaylı puanlama ile AI kavram yanılgısı analizi."
          to="/teacher/assessments"
          actionLabel="Ölçme Paneline Git"
        />
        <ModuleCard
          icon={BarChart3}
          badge="Aktif"
          tone="peach"
          previewTags={['Recharts', 'Exit Ticket']}
          title="Learning Analytics"
          description="Sınıf performans grafikleri, Exit Ticket analizleri, veriye dayalı AI pedagojik öneriler ve öğrenci gelişim takibi."
          to="/teacher/analytics"
          actionLabel="Analitik Paneline Git"
        />
      </div>

      <NotebookNotesCarousel
        title="Pedagojik Hatırlatmalar ve Hızlı Başlangıç"
        subtitle="Öğretim döngüsünü verimli yönetmek için not kartlarını sağa-sola kaydırın."
        notes={TEACHER_NOTES}
      />
    </div>
  );
}

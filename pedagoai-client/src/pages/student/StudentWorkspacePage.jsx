import { useSelector } from 'react-redux';
import { BarChart3, BookOpen, MessageSquare, Trophy, Users } from 'lucide-react';
import ModuleCard from '../../components/common/ModuleCard';
import PedagoMascot from '../../components/common/PedagoMascot';
import NotebookNotesCarousel from '../../components/common/NotebookNotesCarousel';
import MiniGameInviteBanner from '../../features/game/MiniGameInviteBanner';

const STUDENT_NOTES = [
  {
    tag: 'Aktif Öğrenme',
    title: 'Takıldığında İpucu İsteyerek İlerle',
    body: 'Sokratik AI asistan doğrudan cevabı söylemek yerine seni doğru adıma götüren sorular sorar; bu yöntem öğrendiklerini kalıcı hâle getirir.',
    to: '/student/socratic',
    actionLabel: 'Asistanı Aç',
  },
  {
    tag: 'Öz Değerlendirme',
    title: 'Exit Ticket Güven Puanını Samimi İşaretle',
    body: 'Ders sonunda 1-5 arası güven puanını ve anlamadığın noktayı yazman, öğretmeninin sonraki derste tam ihtiyacına göre örnek hazırlamasını sağlar.',
    to: '/student/classrooms',
    actionLabel: 'Sınıflarıma Git',
  },
  {
    tag: 'Bloom Profilim',
    title: 'Güçlü ve Gelişime Açık Alanlarını Keşfet',
    body: 'Gelişim Takibim sayfasında hangi Bloom basamaklarında yüksek doğruluk yakaladığını ve nerede pratik yapabileceğini grafiklerle görebilirsin.',
    to: '/student/progress',
    actionLabel: 'Gelişimimi Gör',
  },
  {
    tag: 'Geri Bildirim',
    title: 'Quiz Sonrası Öğretmen Notlarını İncele',
    body: 'Tamamladığın quizlerin altında doğru-yanlış kırılımını ve öğretmeninin onayladığı yapıcı kavram yanılgısı açıklamalarını tekrar edebilirsin.',
    to: '/student/classrooms',
    actionLabel: 'Quizlere Bak',
  },
];

export default function StudentWorkspacePage() {
  const { user } = useSelector((state) => state.auth);
  const { profile } = useSelector((state) => state.gamification);

  const claimableQuests = (profile?.activeQuests || []).filter(
    (q) => q.isCompleted && !q.isClaimed
  ).length;

  return (
    <div className="space-y-8">
      <div className="relative overflow-hidden rounded-3xl border border-emerald-200/70 bg-gradient-to-br from-[#0F4C45] via-[#12665B] to-[#0D5C63] p-7 text-white shadow-sm">
        <div
          aria-hidden="true"
          className="pointer-events-none absolute -right-12 -top-12 h-56 w-56 rounded-full bg-amber-300/20 blur-3xl"
        />

        <div className="relative z-10 flex flex-col items-start justify-between gap-6 sm:flex-row sm:items-center">
          <div>
            <span className="inline-flex rounded-full bg-white/15 px-3 py-1 text-xs font-semibold text-emerald-100 ring-1 ring-white/20">
              Öğrenci Çalışma Alanı
            </span>
            <h1 className="mt-3 font-serif text-3xl font-semibold tracking-tight text-white">
              Hoş Geldin, {user?.firstName} {user?.lastName}
            </h1>
            <p className="mt-2 max-w-2xl text-sm leading-relaxed text-emerald-50/90">
              Kayıtlı sınıflarına, ders materyallerine, quizlere, Sokratik rehbere ve kişisel
              gelişim grafiklerine buradan ulaşabilirsin.
            </p>
          </div>

          <div className="flex items-center gap-3 rounded-2xl border border-white/15 bg-white/10 px-4 py-3 backdrop-blur-sm">
            <PedagoMascot size="md" mood="happy" />
            <div className="text-xs">
              <p className="font-semibold text-white">Öğrenme Rehberin Yanında</p>
              <p className="mt-0.5 text-emerald-100/85">Adım adım keşfederek öğren.</p>
            </div>
          </div>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-2">
        <ModuleCard
          icon={Users}
          badge="Aktif"
          tone="mint"
          previewTags={['Katılım Kodu', 'Aktif Dersler']}
          title="Sınıflarım ve Katılım Kodu"
          description="Öğretmeninin paylaştığı katılım koduyla sınıflara katılabilir ve aktif derslerini görebilirsin."
          to="/student/classrooms"
          actionLabel="Sınıflarıma Git"
        />
        <ModuleCard
          icon={BookOpen}
          badge="Aktif"
          tone="sky"
          previewTags={['PDF Materyal', 'Quiz & Exit Ticket']}
          title="Ders Materyalleri ve Quizler"
          description="Öğretmeninin yayınladığı çalışma materyallerine, PDF dokümanlara ve quizlere sınıfların üzerinden erişebilirsin."
          to="/student/classrooms"
          actionLabel="İçerikleri Gör"
        />
        <ModuleCard
          icon={MessageSquare}
          badge="Aktif"
          tone="lavender"
          previewTags={['İpucu Odaklı', 'Öğretmen Kontrollü']}
          title="Sokratik AI Öğrenme Asistanı"
          description="Öğretmeninin izin verdiği sınıflarda doğrudan cevap yerine seni düşünmeye yönlendiren ipuçları alabilirsin."
          to="/student/socratic"
          actionLabel="Asistanı Aç"
        />
        <ModuleCard
          icon={BarChart3}
          badge="Aktif"
          tone="butter"
          previewTags={['Bloom Grafiği', 'Puan Trendi']}
          title="Gelişim Takibim"
          description="Onaylanmış quiz sonuçlarını, Exit Ticket yanıtlarını ve Bloom kazanım ilerlemeni takip edebilirsin."
          to="/student/progress"
          actionLabel="Gelişimimi Gör"
        />
        <ModuleCard
          icon={Trophy}
          badge={
            claimableQuests > 0
              ? `${claimableQuests} Ödül Hazır`
              : profile
                ? `${profile.leagueDisplayName} Ligi • Sv. ${profile.level}`
                : 'Yeni'
          }
          tone="peach"
          previewTags={[
            profile ? `${profile.totalXp} XP` : 'Seviye Yolu',
            profile ? `${profile.coins} PedagoPuan` : 'Rozet & Gardırop',
          ]}
          title="Yolculuk & Başarılar"
          description="Günlük ve haftalık görevlerini tamamla, rozetlerini aç ve kazandığın PedagoPuanlarla maskotunu özelleştir."
          to="/student/journey"
          actionLabel="Yolculuğumu Aç"
        />
      </div>

      <MiniGameInviteBanner />

      <NotebookNotesCarousel
        title="Öğrenme Notları ve Çalışma İpuçları"
        subtitle="Kendini geliştirirken işine yarayacak kısa hatırlatma kartları."
        notes={STUDENT_NOTES}
      />
    </div>
  );
}

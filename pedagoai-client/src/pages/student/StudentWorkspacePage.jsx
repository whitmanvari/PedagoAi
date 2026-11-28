import { useSelector } from 'react-redux';
import { BarChart3, BookOpen, MessageSquare, Users } from 'lucide-react';
import ModuleCard from '../../components/common/ModuleCard';

export default function StudentWorkspacePage() {
  const { user } = useSelector((state) => state.auth);

  return (
    <div className="space-y-6">
      <div className="rounded-2xl border border-emerald-100 bg-gradient-to-r from-emerald-600 to-teal-700 p-6 text-white shadow-sm">
        <span className="inline-flex rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
          Öğrenci Çalışma Alanı
        </span>
        <h1 className="mt-3 text-2xl font-bold tracking-tight">
          Hoş Geldin, {user?.firstName} {user?.lastName}
        </h1>
        <p className="mt-1.5 max-w-2xl text-sm text-emerald-50">
          Kayıtlı sınıflarına, ders materyallerine, quizlere ve kişisel gelişim takibine buradan
          ulaşabilirsin.
        </p>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-2">
        <ModuleCard
          icon={Users}
          badge="Aktif"
          title="Sınıflarım ve Katılım Kodu"
          description="Öğretmeninin paylaştığı katılım koduyla sınıflara katılabilir ve aktif derslerini görebilirsin."
          to="/student/classrooms"
          actionLabel="Sınıflarıma Git"
        />
        <ModuleCard
          icon={BookOpen}
          badge="Aktif"
          title="Ders Materyalleri ve Quizler"
          description="Öğretmeninin yayınladığı çalışma materyallerine, PDF dokümanlara ve quizlere sınıfların üzerinden erişebilirsin."
          to="/student/classrooms"
          actionLabel="İçerikleri Gör"
        />
        <ModuleCard
          icon={MessageSquare}
          badge="Aktif"
          title="Sokratik AI Öğrenme Asistanı"
          description="Öğretmeninin izin verdiği sınıflarda doğrudan cevap yerine seni düşünmeye yönlendiren ipuçları alabilirsin."
          to="/student/socratic"
          actionLabel="Asistanı Aç"
        />
        <ModuleCard
          icon={BarChart3}
          badge="Aktif"
          title="Gelişim Takibim"
          description="Onaylanmış quiz sonuçlarını, Exit Ticket yanıtlarını ve Bloom kazanım ilerlemeni takip edebilirsin."
          to="/student/progress"
          actionLabel="Gelişimimi Gör"
        />
      </div>
    </div>
  );
}

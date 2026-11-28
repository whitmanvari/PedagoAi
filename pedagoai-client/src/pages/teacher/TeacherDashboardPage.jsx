import { useSelector } from 'react-redux';
import { BarChart3, ClipboardCheck, Sparkles, Users } from 'lucide-react';
import ModuleCard from '../../components/common/ModuleCard';

export default function TeacherDashboardPage() {
  const { user } = useSelector((state) => state.auth);

  return (
    <div className="space-y-6">
      <div className="rounded-2xl border border-indigo-100 bg-gradient-to-r from-indigo-600 to-indigo-700 p-6 text-white shadow-sm">
        <span className="inline-flex rounded-full bg-white/15 px-3 py-1 text-xs font-semibold">
          Öğretmen Çalışma Alanı
        </span>
        <h1 className="mt-3 text-2xl font-bold tracking-tight">
          Merhaba, {user?.firstName} {user?.lastName}
        </h1>
        <p className="mt-1.5 max-w-2xl text-sm text-indigo-100">
          Ders planlama, sınıf yönetimi, ölçme-değerlendirme ve öğrenme analitiği araçlarına bu
          panelden ulaşabilirsiniz.
        </p>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-2">
        <ModuleCard
          icon={Users}
          badge="Aktif"
          title="Classroom Hub"
          description="Sınıf oluşturma, katılım kodu yönetimi, öğrenci listeleri ve sınıf düzenleme."
          to="/teacher/classrooms"
          actionLabel="Sınıflarıma Git"
        />
        <ModuleCard
          icon={Sparkles}
          badge="Aktif"
          title="AI Teaching Studio"
          description="5E, Direct, Inquiry, PBL ve Cooperative ders planlayıcı, öğretim yöntemi önerici, etkinlik ve materyal üretici + PDF."
          to="/teacher/studio/lesson-plans"
          actionLabel="Stüdyoyu Aç"
        />
        <ModuleCard
          icon={ClipboardCheck}
          badge="Aktif"
          title="AI Learning & Assessment"
          description="Bloom taksonomili quiz üretici, deterministik ve öğretmen onaylı puanlama ile AI kavram yanılgısı analizi."
          to="/teacher/assessments"
          actionLabel="Ölçme Paneline Git"
        />
        <ModuleCard
          icon={BarChart3}
          badge="Aktif"
          title="Learning Analytics"
          description="Sınıf performans grafikleri, Exit Ticket analizleri, veriye dayalı AI pedagojik öneriler ve öğrenci gelişim takibi."
          to="/teacher/analytics"
          actionLabel="Analitik Paneline Git"
        />
      </div>
    </div>
  );
}

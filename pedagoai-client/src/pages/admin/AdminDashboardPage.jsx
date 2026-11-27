import { useSelector } from 'react-redux';
import { Activity, ShieldCheck, Users } from 'lucide-react';
import ModuleCard from '../../components/common/ModuleCard';

export default function AdminDashboardPage() {
  const { user } = useSelector((state) => state.auth);

  return (
    <div className="space-y-6">
      <div className="rounded-2xl border border-amber-100 bg-gradient-to-r from-slate-800 to-slate-900 p-6 text-white shadow-sm">
        <span className="inline-flex rounded-full bg-amber-400/20 px-3 py-1 text-xs font-semibold text-amber-200">
          Yönetim Merkezi
        </span>
        <h1 className="mt-3 text-2xl font-bold tracking-tight">
          Yönetici Paneli — {user?.firstName} {user?.lastName}
        </h1>
        <p className="mt-1.5 max-w-2xl text-sm text-slate-300">
          Kullanıcı yönetimi, yapay zeka kullanım metrikleri ve veri gizliliği denetim araçlarını
          buradan takip edebilirsiniz.
        </p>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-3">
        <ModuleCard
          icon={Users}
          badge="Yakında"
          title="Kullanıcı & Rol Yönetimi"
          description="Kayıtlı kullanıcıların listelenmesi ve hesap aktif/pasif durum yönetimi."
        />
        <ModuleCard
          icon={Activity}
          badge="Yakında"
          title="AI Kullanım Metrikleri"
          description="Kişisel veri içermeyen çağrı, token ve gecikme istatistiklerinin izlenmesi."
        />
        <ModuleCard
          icon={ShieldCheck}
          badge="Yakında"
          title="Güvenlik & KVKK Denetimi"
          description="Hız sınırlama politikaları ve veri gizliliği kontrollerinin takibi."
        />
      </div>
    </div>
  );
}

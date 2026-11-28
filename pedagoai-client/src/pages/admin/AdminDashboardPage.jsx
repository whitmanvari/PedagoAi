import { useEffect, useState } from 'react';
import { useSelector } from 'react-redux';
import {
  Activity,
  AlertCircle,
  CheckCircle2,
  Lock,
  RefreshCw,
  ShieldCheck,
  Sparkles,
  Users,
} from 'lucide-react';
import { adminService } from '../../services/adminService';
import ModuleCard from '../../components/common/ModuleCard';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';

export default function AdminDashboardPage() {
  const { user } = useSelector((state) => state.auth);
  const [summary, setSummary] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const loadSummary = async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await adminService.getSecuritySummary();
      setSummary(res.data);
    } catch (err) {
      setError(err?.response?.data?.message || 'Sistem özeti yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadSummary();
  }, []);

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-2xl border border-amber-100 bg-gradient-to-r from-slate-800 to-slate-900 p-6 text-white shadow-sm sm:flex-row sm:items-center sm:justify-between">
        <div>
          <span className="inline-flex rounded-full bg-amber-400/20 px-3 py-1 text-xs font-semibold text-amber-200">
            Yönetim & KVKK Denetim Merkezi
          </span>
          <h1 className="mt-3 text-2xl font-bold tracking-tight">
            Yönetici Paneli — {user?.firstName} {user?.lastName}
          </h1>
          <p className="mt-1.5 max-w-2xl text-sm text-slate-300">
            Kullanıcı hesapları, PII içermeyen AI kullanım metrikleri, hız sınırlama politikaları ve
            veri gizliliği denetimlerini buradan yönetebilirsiniz.
          </p>
        </div>
        <Button variant="secondary" onClick={loadSummary} disabled={loading}>
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Yenile
        </Button>
      </div>

      <div className="grid grid-cols-1 gap-5 md:grid-cols-3">
        <ModuleCard
          icon={Users}
          badge="Aktif"
          tone="lavender"
          previewTags={['Rol Filtresi', 'Hesap Durumu']}
          title="Kullanıcı & Rol Yönetimi"
          description="Kayıtlı öğretmen, öğrenci ve yöneticileri filtreleyin; hesapları güvenle aktif veya pasif duruma alın."
          to="/admin/users"
          actionLabel="Kullanıcıları Yönet"
        />
        <ModuleCard
          icon={Activity}
          badge="Aktif"
          tone="mint"
          previewTags={['Token & Gecikme', 'PII-Free']}
          title="AI Kullanım & Denetim"
          description="PII içermeyen AI çağrı sayısı, başarı oranı, token tüketimi ve ortalama gecikme grafiklerini izleyin."
          to="/admin/ai-usage"
          actionLabel="Metrikleri İncele"
        />
        <ModuleCard
          icon={ShieldCheck}
          badge="Aktif"
          tone="butter"
          previewTags={['Rate Limit', 'KVKK']}
          title="KVKK & Güvenlik Durumu"
          description="PII maskeleme katmanı, hesap kilitleme ve kullanıcı/IP bazlı rate limiting politikalarını doğrulayın."
          to="/admin/ai-usage"
          actionLabel="Denetim Kayıtları"
        />
      </div>

      {loading && <LoadingSpinner message="Sistem ve güvenlik özeti yükleniyor..." />}

      {!loading && error && (
        <div className="flex items-center justify-between rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          <div className="flex items-center gap-2.5">
            <AlertCircle className="h-5 w-5 text-rose-600" />
            <span>{error}</span>
          </div>
          <Button variant="secondary" onClick={loadSummary}>
            Tekrar Dene
          </Button>
        </div>
      )}

      {!loading && summary && (
        <>
          <div className="grid grid-cols-2 gap-4 lg:grid-cols-4">
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase text-slate-500">Toplam Kullanıcı</p>
              <p className="mt-2 text-2xl font-bold text-slate-900">{summary.totalUsers}</p>
              <p className="mt-1 text-xs text-slate-500">
                {summary.teachersCount} öğretmen • {summary.studentsCount} öğrenci •{' '}
                {summary.adminsCount} yönetici
              </p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase text-slate-500">Aktif Sınıflar</p>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {summary.activeClassrooms} / {summary.totalClassrooms}
              </p>
              <p className="mt-1 text-xs text-slate-500">
                {summary.totalLessonPlans} ders planı • {summary.totalQuizzes} quiz
              </p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase text-slate-500">Ölçme & Sokratik</p>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {summary.totalQuizSubmissions} teslim
              </p>
              <p className="mt-1 text-xs text-slate-500">
                {summary.totalExitTickets} Exit Ticket • {summary.totalSocraticSessions} Sokratik
                oturum
              </p>
            </div>
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <p className="text-xs font-semibold uppercase text-slate-500">Toplam AI Çağrısı</p>
              <p className="mt-2 text-2xl font-bold text-indigo-700">{summary.totalAiRequests}</p>
              <p className="mt-1 text-xs text-slate-500">PII içermeyen denetim günlüğü</p>
            </div>
          </div>

          <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
            <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <ShieldCheck className="h-5 w-5 text-emerald-600" />
                KVKK ve Uygulama Güvenliği Kontrolleri
              </h2>
              <ul className="mt-4 space-y-2.5 text-sm">
                {[
                  {
                    label: 'Dış LLM Çağrılarında Otomatik PII Maskeleme (E-posta, Telefon, T.C., GUID)',
                    active: summary.piiSanitizerActive,
                  },
                  {
                    label: 'HTTP Güvenlik Başlıkları (nosniff, DENY, Referrer & Permissions Policy)',
                    active: summary.securityHeadersActive,
                  },
                  {
                    label: 'Identity Hesap Kilitleme Koruması (5 hatalı deneme -> 15 dk kilit)',
                    active: summary.lockoutEnabled,
                  },
                  {
                    label: `Güçlü Parola Politikası (En az ${summary.passwordMinLength} karakter, karmaşıklık zorunlu)`,
                    active: summary.passwordMinLength >= 8,
                  },
                ].map((item) => (
                  <li
                    key={item.label}
                    className="flex items-center justify-between gap-3 rounded-xl bg-slate-50 px-4 py-3"
                  >
                    <span className="text-xs font-medium text-slate-700">{item.label}</span>
                    <span
                      className={`inline-flex shrink-0 items-center gap-1 rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${
                        item.active
                          ? 'bg-emerald-50 text-emerald-700'
                          : 'bg-rose-50 text-rose-700'
                      }`}
                    >
                      <CheckCircle2 className="h-3.5 w-3.5" />
                      {item.active ? 'Aktif' : 'Kapalı'}
                    </span>
                  </li>
                ))}
              </ul>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
              <h2 className="flex items-center gap-2 text-base font-bold text-slate-900">
                <Lock className="h-5 w-5 text-indigo-600" />
                Aktif Hız Sınırlama (Rate Limiting) Politikaları
              </h2>
              <div className="mt-4 space-y-2.5">
                {summary.rateLimitPolicies.map((policy) => (
                  <div
                    key={policy.policyName}
                    className="flex items-center justify-between gap-3 rounded-xl border border-slate-100 bg-slate-50 px-4 py-3"
                  >
                    <div>
                      <p className="text-xs font-bold text-slate-900">{policy.policyName}</p>
                      <p className="text-[11px] text-slate-500">{policy.scope}</p>
                    </div>
                    <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
                      <Sparkles className="h-3 w-3" />
                      {policy.limitDescription}
                    </span>
                  </div>
                ))}
              </div>
            </div>
          </div>
        </>
      )}
    </div>
  );
}

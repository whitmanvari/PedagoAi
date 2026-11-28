import { useEffect, useState } from 'react';
import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import {
  Activity,
  AlertCircle,
  CheckCircle2,
  Clock,
  Cpu,
  RefreshCw,
  ShieldCheck,
  XCircle,
} from 'lucide-react';
import { adminService } from '../../services/adminService';
import Button from '../../components/common/Button';
import LoadingSpinner from '../../components/common/LoadingSpinner';
import EmptyState from '../../components/common/EmptyState';

export default function AdminAiUsagePage() {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const loadStats = async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await adminService.getAiUsage();
      setStats(res.data);
    } catch (err) {
      setError(err?.response?.data?.message || 'AI kullanım metrikleri yüklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadStats();
  }, []);

  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:flex-row sm:items-center sm:justify-between">
        <div>
          <span className="inline-flex items-center gap-1.5 rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
            <Activity className="h-3.5 w-3.5" />
            AI Kullanım & Denetim Günlüğü
          </span>
          <h1 className="mt-2 text-2xl font-bold tracking-tight text-slate-900">
            Yapay Zeka Çağrı ve Performans Metrikleri
          </h1>
          <p className="mt-1 text-sm text-slate-600">
            Tüm kayıtlar yalnızca operasyonel metrikleri içerir; öğrenci yanıtı veya kişisel veri
            (PII) loglanmaz.
          </p>
        </div>

        <Button variant="secondary" onClick={loadStats} disabled={loading}>
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          Yenile
        </Button>
      </div>

      {loading && <LoadingSpinner message="AI kullanım istatistikleri yükleniyor..." />}

      {!loading && error && (
        <div className="flex items-center justify-between rounded-2xl border border-rose-200 bg-rose-50 p-5 text-sm text-rose-800">
          <div className="flex items-center gap-2.5">
            <AlertCircle className="h-5 w-5 text-rose-600" />
            <span>{error}</span>
          </div>
          <Button variant="secondary" onClick={loadStats}>
            Tekrar Dene
          </Button>
        </div>
      )}

      {!loading && !error && stats && (
        <>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold uppercase text-slate-500">Toplam Çağrı</span>
                <Cpu className="h-5 w-5 text-indigo-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">{stats.totalCalls}</p>
              <p className="mt-1 text-xs text-slate-500">
                {stats.successCount} başarılı • {stats.failureCount} hatalı
              </p>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold uppercase text-slate-500">Başarı Oranı</span>
                <ShieldCheck className="h-5 w-5 text-emerald-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                %{Number(stats.successRatePercentage).toFixed(1)}
              </p>
              <p className="mt-1 text-xs text-slate-500">{stats.fallbackCount} yerel yedek yanıt</p>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold uppercase text-slate-500">Ortalama Gecikme</span>
                <Clock className="h-5 w-5 text-amber-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">{stats.averageLatencyMs} ms</p>
              <p className="mt-1 text-xs text-slate-500">Sağlayıcı yanıt süresi ortalaması</p>
            </div>

            <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
              <div className="flex items-center justify-between">
                <span className="text-xs font-semibold uppercase text-slate-500">Toplam Token</span>
                <Activity className="h-5 w-5 text-violet-600" />
              </div>
              <p className="mt-2 text-2xl font-bold text-slate-900">
                {(stats.totalInputTokens + stats.totalOutputTokens).toLocaleString('tr-TR')}
              </p>
              <p className="mt-1 text-xs text-slate-500">
                Girdi: {stats.totalInputTokens.toLocaleString('tr-TR')} • Çıktı:{' '}
                {stats.totalOutputTokens.toLocaleString('tr-TR')}
              </p>
            </div>
          </div>

          {stats.breakdownByFeature.length === 0 ? (
            <EmptyState
              icon={Activity}
              title="Henüz AI çağrı kaydı bulunmuyor"
              description="Öğretmen veya öğrenciler AI destekli özellikleri kullandıkça PII içermeyen istatistikler burada görünecektir."
            />
          ) : (
            <>
              <div className="grid grid-cols-1 gap-6 xl:grid-cols-2">
                <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
                  <h2 className="text-base font-bold text-slate-900">Özellik Bazlı Çağrı Dağılımı</h2>
                  <p className="text-xs text-slate-500">Her AI modülünün toplam çağrı sayısı</p>
                  <div className="mt-4 h-64 w-full">
                    <ResponsiveContainer width="100%" height="100%">
                      <BarChart
                        data={stats.breakdownByFeature}
                        margin={{ top: 8, right: 16, left: -12, bottom: 20 }}
                      >
                        <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
                        <XAxis
                          dataKey="featureType"
                          tick={{ fontSize: 11, fill: '#475569' }}
                          angle={-18}
                          textAnchor="end"
                          height={50}
                        />
                        <YAxis allowDecimals={false} tick={{ fontSize: 11, fill: '#64748b' }} />
                        <Tooltip
                          contentStyle={{
                            borderRadius: '12px',
                            border: '1px solid #e2e8f0',
                            fontSize: '12px',
                          }}
                        />
                        <Bar dataKey="totalCalls" name="Toplam Çağrı" fill="#4f46e5" radius={[6, 6, 0, 0]} />
                      </BarChart>
                    </ResponsiveContainer>
                  </div>
                </div>

                <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
                  <h2 className="text-base font-bold text-slate-900">Özellik Bazlı Ortalama Gecikme (ms)</h2>
                  <p className="text-xs text-slate-500">Modüllere göre ortalama yanıt süresi</p>
                  <div className="mt-4 h-64 w-full">
                    <ResponsiveContainer width="100%" height="100%">
                      <BarChart
                        data={stats.breakdownByFeature}
                        margin={{ top: 8, right: 16, left: -8, bottom: 20 }}
                      >
                        <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
                        <XAxis
                          dataKey="featureType"
                          tick={{ fontSize: 11, fill: '#475569' }}
                          angle={-18}
                          textAnchor="end"
                          height={50}
                        />
                        <YAxis tick={{ fontSize: 11, fill: '#64748b' }} />
                        <Tooltip
                          contentStyle={{
                            borderRadius: '12px',
                            border: '1px solid #e2e8f0',
                            fontSize: '12px',
                          }}
                          formatter={(val) => [`${val} ms`, 'Ort. Gecikme']}
                        />
                        <Bar dataKey="averageLatencyMs" name="Ort. Gecikme" fill="#10b981" radius={[6, 6, 0, 0]} />
                      </BarChart>
                    </ResponsiveContainer>
                  </div>
                </div>
              </div>

              <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
                <div className="border-b border-slate-200 px-6 py-4">
                  <h2 className="text-base font-bold text-slate-900">Son AI Çağrı Kayıtları (PII-Free)</h2>
                  <p className="text-xs text-slate-500">En güncel 30 denetim kaydı</p>
                </div>
                <div className="overflow-x-auto p-6">
                  <table className="min-w-full divide-y divide-slate-200 text-left text-xs">
                    <thead>
                      <tr className="font-semibold uppercase tracking-wider text-slate-500">
                        <th className="pb-3 pr-3">Özellik</th>
                        <th className="pb-3 pr-3">Model</th>
                        <th className="pb-3 pr-3">Durum</th>
                        <th className="pb-3 pr-3">Token (In/Out)</th>
                        <th className="pb-3 pr-3">Süre</th>
                        <th className="pb-3 text-right">Tarih</th>
                      </tr>
                    </thead>
                    <tbody className="divide-y divide-slate-100">
                      {stats.recentLogs.map((log) => (
                        <tr key={log.id} className="hover:bg-slate-50/70">
                          <td className="py-3 pr-3 font-semibold text-slate-900">
                            {log.featureType}
                            <span className="ml-1.5 text-[10px] font-normal text-slate-400">
                              {log.promptTemplateVersion}
                            </span>
                          </td>
                          <td className="py-3 pr-3 text-slate-600">{log.modelName}</td>
                          <td className="py-3 pr-3">
                            {log.isSuccess ? (
                              <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2 py-0.5 font-semibold text-emerald-700">
                                <CheckCircle2 className="h-3 w-3" />
                                {log.isFallback ? 'Yedek' : 'Başarılı'}
                              </span>
                            ) : (
                              <span className="inline-flex items-center gap-1 rounded-full bg-rose-50 px-2 py-0.5 font-semibold text-rose-700">
                                <XCircle className="h-3 w-3" />
                                {log.errorCode || 'Hata'}
                              </span>
                            )}
                          </td>
                          <td className="py-3 pr-3 text-slate-600">
                            {log.inputTokens} / {log.outputTokens}
                          </td>
                          <td className="py-3 pr-3 text-slate-600">{log.latencyMs} ms</td>
                          <td className="py-3 text-right text-slate-500">
                            {new Date(log.createdAt).toLocaleString('tr-TR', {
                              day: '2-digit',
                              month: 'short',
                              hour: '2-digit',
                              minute: '2-digit',
                            })}
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </div>
            </>
          )}
        </>
      )}
    </div>
  );
}

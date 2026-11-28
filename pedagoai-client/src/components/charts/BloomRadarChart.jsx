import {
  PolarAngleAxis,
  PolarGrid,
  PolarRadiusAxis,
  Radar,
  RadarChart,
  ResponsiveContainer,
  Tooltip,
} from 'recharts';
import { Brain } from 'lucide-react';
import { BLOOM_MAP } from '../../features/assessment/bloomMeta';

export default function BloomRadarChart({
  data = [],
  title = 'Bloom Taksonomisi Başarı Dağılımı',
  subtitle = '6 bilişsel düzeyde ortalama doğruluk yüzdesi',
}) {
  const hasAnswers = data.some((item) => item.answeredCount > 0);

  const chartData = data.map((item) => ({
    ...item,
    label: BLOOM_MAP[item.bloomLevel]?.label || item.bloomLevel,
    accuracy: Number(item.averageAccuracyPercentage || 0),
  }));

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-4 flex items-start justify-between gap-2">
        <div>
          <h3 className="text-base font-bold text-slate-900">{title}</h3>
          <p className="text-xs text-slate-500">{subtitle}</p>
        </div>
        <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-violet-50 text-violet-600">
          <Brain className="h-4 w-4" />
        </div>
      </div>

      {!hasAnswers ? (
        <div className="flex h-56 flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-slate-50/70 px-4 text-center">
          <p className="text-sm font-semibold text-slate-700">Henüz Bloom yanıt verisi yok</p>
          <p className="mt-1 text-xs text-slate-500">
            Öğrenciler quizleri tamamladıkça 6 Bloom düzeyindeki doğruluk oranları burada görünecektir.
          </p>
        </div>
      ) : (
        <>
          <div className="h-60 w-full">
            <ResponsiveContainer width="100%" height="100%">
              <RadarChart cx="50%" cy="50%" outerRadius="72%" data={chartData}>
                <PolarGrid stroke="#e2e8f0" />
                <PolarAngleAxis dataKey="label" tick={{ fontSize: 11, fill: '#475569' }} />
                <PolarRadiusAxis
                  angle={30}
                  domain={[0, 100]}
                  tick={{ fontSize: 10, fill: '#94a3b8' }}
                />
                <Tooltip
                  contentStyle={{
                    borderRadius: '12px',
                    border: '1px solid #e2e8f0',
                    fontSize: '12px',
                  }}
                  formatter={(value, _, props) => [
                    `%${Number(value).toFixed(1)} (${props?.payload?.answeredCount || 0} yanıt)`,
                    'Doğruluk',
                  ]}
                />
                <Radar
                  name="Doğruluk"
                  dataKey="accuracy"
                  stroke="#7c3aed"
                  fill="#8b5cf6"
                  fillOpacity={0.32}
                  strokeWidth={2}
                />
              </RadarChart>
            </ResponsiveContainer>
          </div>

          <div className="mt-3 grid grid-cols-2 gap-2 sm:grid-cols-3">
            {chartData.map((row) => (
              <div
                key={row.bloomLevel}
                className="flex items-center justify-between rounded-lg bg-slate-50 px-2.5 py-1.5 text-xs"
              >
                <span className="font-medium text-slate-700">{row.label}</span>
                <span className="font-bold text-slate-900">
                  {row.answeredCount > 0 ? `%${row.accuracy.toFixed(0)}` : '—'}
                </span>
              </div>
            ))}
          </div>
        </>
      )}
    </div>
  );
}

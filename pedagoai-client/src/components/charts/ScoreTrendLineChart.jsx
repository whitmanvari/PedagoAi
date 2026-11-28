import {
  Area,
  AreaChart,
  CartesianGrid,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import { TrendingUp } from 'lucide-react';

export default function ScoreTrendLineChart({
  data = [],
  title = 'Quiz Başarı Trendi',
  subtitle = 'Zaman içinde ortalama quiz başarı yüzdesi',
  valueKey = 'averagePercentage',
  labelKey = 'dateLabel',
}) {
  const chartData = data.map((item, idx) => ({
    ...item,
    shortLabel:
      item[labelKey] ||
      (item.quizTitle?.length > 14 ? `${item.quizTitle.slice(0, 14)}…` : item.quizTitle) ||
      `Quiz ${idx + 1}`,
  }));

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-4 flex items-start justify-between gap-2">
        <div>
          <h3 className="text-base font-bold text-slate-900">{title}</h3>
          <p className="text-xs text-slate-500">{subtitle}</p>
        </div>
        <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-indigo-50 text-indigo-600">
          <TrendingUp className="h-4 w-4" />
        </div>
      </div>

      {chartData.length === 0 ? (
        <div className="flex h-56 flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-slate-50/70 px-4 text-center">
          <p className="text-sm font-semibold text-slate-700">Henüz quiz verisi oluşmadı</p>
          <p className="mt-1 text-xs text-slate-500">
            Sınıfta quiz yayınlanıp öğrenci gönderimleri geldikçe başarı trendi burada görünecektir.
          </p>
        </div>
      ) : (
        <div className="h-64 w-full">
          <ResponsiveContainer width="100%" height="100%">
            <AreaChart data={chartData} margin={{ top: 10, right: 16, left: -12, bottom: 0 }}>
              <defs>
                <linearGradient id="scoreTrendFill" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#4f46e5" stopOpacity={0.28} />
                  <stop offset="95%" stopColor="#4f46e5" stopOpacity={0.02} />
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" />
              <XAxis dataKey="shortLabel" tick={{ fontSize: 12, fill: '#64748b' }} />
              <YAxis domain={[0, 100]} tick={{ fontSize: 12, fill: '#64748b' }} unit="%" />
              <Tooltip
                contentStyle={{
                  borderRadius: '12px',
                  border: '1px solid #e2e8f0',
                  fontSize: '12px',
                }}
                formatter={(value) => [`%${Number(value).toFixed(1)}`, 'Başarı']}
                labelFormatter={(_, payload) => {
                  const row = payload?.[0]?.payload;
                  if (!row) return '';
                  return row.quizTitle
                    ? `${row.quizTitle}${row.submissionCount != null ? ` (${row.submissionCount} teslim)` : ''}`
                    : row.shortLabel;
                }}
              />
              <Area
                type="monotone"
                dataKey={valueKey}
                stroke="#4f46e5"
                strokeWidth={2.5}
                fill="url(#scoreTrendFill)"
                dot={{ r: 4, fill: '#4f46e5', strokeWidth: 2, stroke: '#ffffff' }}
                activeDot={{ r: 6 }}
              />
            </AreaChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
}

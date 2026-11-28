import {
  Bar,
  BarChart,
  CartesianGrid,
  Cell,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts';
import { AlertTriangle } from 'lucide-react';

const SEVERITY_COLORS = {
  High: '#e11d48',
  Medium: '#f59e0b',
  Low: '#3b82f6',
};

const SEVERITY_LABELS = {
  High: 'Yüksek',
  Medium: 'Orta',
  Low: 'Düşük',
};

export default function MisconceptionBarChart({ data = [] }) {
  const chartData = data.map((item) => ({
    ...item,
    shortTitle:
      item.misconceptionTitle.length > 26
        ? `${item.misconceptionTitle.slice(0, 26)}…`
        : item.misconceptionTitle,
  }));

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-4 flex items-start justify-between gap-2">
        <div>
          <h3 className="text-base font-bold text-slate-900">Kavram Yanılgısı Dağılımı</h3>
          <p className="text-xs text-slate-500">
            Sınıfta en sık tespit edilen kavram yanılgıları ve önem düzeyleri
          </p>
        </div>
        <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-amber-50 text-amber-600">
          <AlertTriangle className="h-4 w-4" />
        </div>
      </div>

      {chartData.length === 0 ? (
        <div className="flex h-56 flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-slate-50/70 px-4 text-center">
          <p className="text-sm font-semibold text-slate-700">
            Henüz kavram yanılgısı kaydı bulunmuyor
          </p>
          <p className="mt-1 text-xs text-slate-500">
            Öğrenci teslimleri üzerinde AI kavram yanılgısı analizi çalıştırdığınızda dağılım burada
            özetlenecektir.
          </p>
        </div>
      ) : (
        <div className="h-64 w-full">
          <ResponsiveContainer width="100%" height="100%">
            <BarChart
              data={chartData}
              layout="vertical"
              margin={{ top: 5, right: 20, left: 10, bottom: 5 }}
            >
              <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" horizontal={false} />
              <XAxis type="number" allowDecimals={false} tick={{ fontSize: 12, fill: '#64748b' }} />
              <YAxis
                type="category"
                dataKey="shortTitle"
                width={150}
                tick={{ fontSize: 11, fill: '#334155' }}
              />
              <Tooltip
                contentStyle={{
                  borderRadius: '12px',
                  border: '1px solid #e2e8f0',
                  fontSize: '12px',
                }}
                formatter={(value, _, props) => [
                  `${value} tespit (${SEVERITY_LABELS[props?.payload?.severity] || props?.payload?.severity})`,
                  props?.payload?.concept || 'Kavram',
                ]}
                labelFormatter={(_, payload) => payload?.[0]?.payload?.misconceptionTitle || ''}
              />
              <Bar dataKey="affectedCount" radius={[0, 8, 8, 0]} barSize={20}>
                {chartData.map((entry, idx) => (
                  <Cell
                    key={`${entry.misconceptionTitle}-${idx}`}
                    fill={SEVERITY_COLORS[entry.severity] || '#f59e0b'}
                  />
                ))}
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </div>
      )}
    </div>
  );
}

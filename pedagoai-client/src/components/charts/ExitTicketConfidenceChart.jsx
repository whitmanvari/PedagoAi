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
import { MessageSquareHeart } from 'lucide-react';

const CONFIDENCE_COLORS = ['#ef4444', '#f97316', '#eab308', '#22c55e', '#10b981'];
const CONFIDENCE_LABELS = {
  1: '1 - Çok Düşük',
  2: '2 - Düşük',
  3: '3 - Orta',
  4: '4 - İyi',
  5: '5 - Çok Yüksek',
};

export default function ExitTicketConfidenceChart({ summary }) {
  const distribution = summary?.confidenceDistribution || [];
  const totalResponses = summary?.responseCount || 0;

  const chartData = distribution.map((bucket) => ({
    ...bucket,
    label: `${bucket.rating}/5`,
    fullLabel: CONFIDENCE_LABELS[bucket.rating] || `${bucket.rating}/5`,
  }));

  return (
    <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
      <div className="mb-4 flex items-start justify-between gap-2">
        <div>
          <h3 className="text-base font-bold text-slate-900">Exit Ticket Güven Dağılımı</h3>
          <p className="text-xs text-slate-500">
            Öğrencilerin ders sonu 1-5 arası anlama ve güven düzeyi değerlendirmeleri
          </p>
        </div>
        <div className="flex h-9 w-9 items-center justify-center rounded-xl bg-emerald-50 text-emerald-600">
          <MessageSquareHeart className="h-4 w-4" />
        </div>
      </div>

      {totalResponses === 0 ? (
        <div className="flex h-56 flex-col items-center justify-center rounded-xl border border-dashed border-slate-200 bg-slate-50/70 px-4 text-center">
          <p className="text-sm font-semibold text-slate-700">Henüz Exit Ticket yanıtı yok</p>
          <p className="mt-1 text-xs text-slate-500">
            Sınıfta bir Exit Ticket yayınladığınızda öğrenci güven puanları burada görünecektir.
          </p>
        </div>
      ) : (
        <>
          <div className="h-52 w-full">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={chartData} margin={{ top: 8, right: 12, left: -16, bottom: 0 }}>
                <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" vertical={false} />
                <XAxis dataKey="label" tick={{ fontSize: 12, fill: '#64748b' }} />
                <YAxis allowDecimals={false} tick={{ fontSize: 12, fill: '#64748b' }} />
                <Tooltip
                  contentStyle={{
                    borderRadius: '12px',
                    border: '1px solid #e2e8f0',
                    fontSize: '12px',
                  }}
                  formatter={(value) => [`${value} öğrenci`, 'Yanıt']}
                  labelFormatter={(_, payload) => payload?.[0]?.payload?.fullLabel || ''}
                />
                <Bar dataKey="count" radius={[8, 8, 0, 0]} barSize={34}>
                  {chartData.map((entry) => (
                    <Cell
                      key={entry.rating}
                      fill={CONFIDENCE_COLORS[(entry.rating - 1) % CONFIDENCE_COLORS.length]}
                    />
                  ))}
                </Bar>
              </BarChart>
            </ResponsiveContainer>
          </div>

          {summary?.recentHighlights?.length > 0 && (
            <div className="mt-4 border-t border-slate-100 pt-3">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                Anonimleştirilmiş Son Öne Çıkanlar
              </p>
              <ul className="mt-2 space-y-1.5">
                {summary.recentHighlights.slice(0, 3).map((text, idx) => (
                  <li
                    key={idx}
                    className="rounded-lg bg-slate-50 px-3 py-2 text-xs leading-relaxed text-slate-700"
                  >
                    &ldquo;{text}&rdquo;
                  </li>
                ))}
              </ul>
            </div>
          )}
        </>
      )}
    </div>
  );
}

import { BLOOM_LEVELS } from './bloomMeta';

export default function BloomDistributionBar({ bloomSummary }) {
  if (!bloomSummary || !bloomSummary.distribution?.length) {
    return null;
  }

  const statByLevel = Object.fromEntries(
    bloomSummary.distribution.map((item) => [item.bloomLevel, item])
  );

  return (
    <div className="rounded-xl border border-slate-200 bg-slate-50/70 p-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <p className="text-xs font-bold uppercase tracking-wider text-slate-600">
          6 Seviyeli Bloom Taksonomisi Dağılımı
        </p>
        <span className="rounded-full bg-indigo-50 px-2.5 py-0.5 text-xs font-semibold text-indigo-700">
          Üst Düzey Bilişsel Oran: %{bloomSummary.higherOrderPercentage ?? 0}
        </span>
      </div>

      <div className="mt-3 grid grid-cols-2 gap-2.5 sm:grid-cols-3 lg:grid-cols-6">
        {BLOOM_LEVELS.map((level) => {
          const stat = statByLevel[level.value] || { count: 0, percentage: 0 };
          return (
            <div key={level.value} className="rounded-lg border border-slate-200 bg-white p-2.5">
              <div className="flex items-center justify-between text-xs">
                <span className="font-semibold text-slate-700">{level.label}</span>
                <span className="font-bold text-slate-900">{stat.count}</span>
              </div>
              <div className="mt-1.5 h-1.5 w-full overflow-hidden rounded-full bg-slate-100">
                <div
                  className={`h-full rounded-full ${level.color}`}
                  style={{ width: `${Math.min(100, stat.percentage)}%` }}
                />
              </div>
              <p className="mt-1 text-[11px] text-slate-500">%{stat.percentage}</p>
            </div>
          );
        })}
      </div>
    </div>
  );
}

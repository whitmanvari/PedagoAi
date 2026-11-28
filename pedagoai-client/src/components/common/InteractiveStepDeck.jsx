import { useRef, useState } from 'react';
import { ChevronLeft, ChevronRight } from 'lucide-react';

const STEP_ACCENTS = [
  {
    tabActive: 'border-indigo-500 bg-indigo-600 text-white shadow-sm',
    cardBg: 'border-indigo-200/80 bg-[#F4F3FF]',
    badge: 'bg-indigo-600 text-white',
    pill: 'bg-white/90 text-indigo-700',
  },
  {
    tabActive: 'border-emerald-500 bg-emerald-600 text-white shadow-sm',
    cardBg: 'border-emerald-200/80 bg-[#ECFDF5]',
    badge: 'bg-emerald-600 text-white',
    pill: 'bg-white/90 text-emerald-700',
  },
  {
    tabActive: 'border-amber-500 bg-amber-500 text-white shadow-sm',
    cardBg: 'border-amber-200/80 bg-[#FFFBEB]',
    badge: 'bg-amber-500 text-white',
    pill: 'bg-white/90 text-amber-800',
  },
  {
    tabActive: 'border-rose-500 bg-rose-500 text-white shadow-sm',
    cardBg: 'border-rose-200/80 bg-[#FFF1F2]',
    badge: 'bg-rose-500 text-white',
    pill: 'bg-white/90 text-rose-700',
  },
  {
    tabActive: 'border-sky-500 bg-sky-600 text-white shadow-sm',
    cardBg: 'border-sky-200/80 bg-[#F0F9FF]',
    badge: 'bg-sky-600 text-white',
    pill: 'bg-white/90 text-sky-700',
  },
];

const formatStepNumber = (idx) => String(idx + 1).padStart(2, '0');

export default function InteractiveStepDeck({
  title = 'Etkileşimli Akış Kartları',
  subtitle = 'Adım numaralarına tıklayarak veya yatay kaydırarak tüm akışı hızla inceleyin.',
  steps = [],
}) {
  const [activeIndex, setActiveIndex] = useState(0);
  const railRef = useRef(null);
  const cardRefs = useRef([]);

  if (!steps.length) return null;

  const safeIndex = Math.min(activeIndex, steps.length - 1);

  const selectStep = (idx) => {
    setActiveIndex(idx);
    const cardEl = cardRefs.current[idx];
    if (cardEl && railRef.current) {
      cardEl.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'center' });
    }
  };

  const scrollRail = (direction) => {
    const nextIdx = Math.max(0, Math.min(steps.length - 1, safeIndex + direction));
    selectStep(nextIdx);
  };

  return (
    <div className="brisk-grid rounded-2xl border border-slate-200/90 bg-[#FCFBFA] p-5">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h3 className="font-serif text-base font-semibold text-slate-900">{title}</h3>
          <p className="text-xs text-slate-500">{subtitle}</p>
        </div>

        <div className="flex items-center gap-1.5">
          <button
            type="button"
            onClick={() => scrollRail(-1)}
            disabled={safeIndex === 0}
            className="flex h-8 w-8 items-center justify-center rounded-xl border border-slate-200 bg-white text-slate-600 transition-colors hover:bg-slate-50 disabled:opacity-40"
            aria-label="Önceki adım"
          >
            <ChevronLeft className="h-4 w-4" />
          </button>
          <button
            type="button"
            onClick={() => scrollRail(1)}
            disabled={safeIndex === steps.length - 1}
            className="flex h-8 w-8 items-center justify-center rounded-xl border border-slate-200 bg-white text-slate-600 transition-colors hover:bg-slate-50 disabled:opacity-40"
            aria-label="Sonraki adım"
          >
            <ChevronRight className="h-4 w-4" />
          </button>
        </div>
      </div>

      <div className="no-scrollbar mt-4 flex items-center gap-2 overflow-x-auto pb-1">
        {steps.map((step, idx) => {
          const accent = STEP_ACCENTS[idx % STEP_ACCENTS.length];
          const isActive = idx === safeIndex;
          return (
            <button
              key={`${step.title}-${idx}`}
              type="button"
              onClick={() => selectStep(idx)}
              className={`inline-flex shrink-0 items-center gap-2 rounded-xl border px-3 py-2 text-xs font-semibold transition-all ${
                isActive
                  ? accent.tabActive
                  : 'border-slate-200 bg-white text-slate-700 hover:border-slate-300 hover:bg-slate-50'
              }`}
            >
              <span
                className={`font-mono text-[11px] font-bold ${
                  isActive ? 'text-white/90' : 'text-slate-400'
                }`}
              >
                {formatStepNumber(idx)}
              </span>
              <span className="max-w-[160px] truncate">{step.title}</span>
            </button>
          );
        })}
      </div>

      <div
        ref={railRef}
        className="no-scrollbar mt-4 flex snap-x snap-mandatory gap-4 overflow-x-auto pb-2"
      >
        {steps.map((step, idx) => {
          const accent = STEP_ACCENTS[idx % STEP_ACCENTS.length];
          const isActive = idx === safeIndex;

          return (
            <article
              key={`${step.title}-card-${idx}`}
              ref={(el) => {
                cardRefs.current[idx] = el;
              }}
              onClick={() => setActiveIndex(idx)}
              className={`w-[300px] shrink-0 cursor-pointer snap-center rounded-2xl border p-4 transition-all sm:w-[340px] ${
                accent.cardBg
              } ${isActive ? 'ring-2 ring-slate-900/15 shadow-md' : 'opacity-85 hover:opacity-100'}`}
            >
              <div className="flex items-start justify-between gap-2">
                <span
                  className={`inline-flex h-8 w-8 items-center justify-center rounded-xl font-mono text-xs font-bold ${accent.badge}`}
                >
                  {formatStepNumber(idx)}
                </span>
                {step.meta && (
                  <span className={`rounded-full px-2.5 py-1 text-[11px] font-semibold ${accent.pill}`}>
                    {step.meta}
                  </span>
                )}
              </div>

              <h4 className="mt-3 font-serif text-base font-semibold text-slate-900">
                {step.title}
              </h4>

              {step.description && (
                <p className="mt-1.5 text-xs leading-relaxed text-slate-700">{step.description}</p>
              )}

              {step.blocks?.length > 0 && (
                <div className="mt-3 space-y-2.5">
                  {step.blocks.map((block, bIdx) => (
                    <div
                      key={bIdx}
                      className="rounded-xl border border-white/80 bg-white/85 p-3 shadow-2xs"
                    >
                      <p className="text-[11px] font-bold uppercase tracking-wide text-slate-500">
                        {block.label}
                      </p>
                      {Array.isArray(block.items) ? (
                        <ul className="mt-1.5 space-y-1 text-xs text-slate-700">
                          {block.items.map((line, lIdx) => (
                            <li key={lIdx} className="flex items-start gap-1.5">
                              <span className="mt-1.5 h-1.5 w-1.5 shrink-0 rounded-full bg-slate-400" />
                              <span>{line}</span>
                            </li>
                          ))}
                        </ul>
                      ) : (
                        <p className="mt-1 text-xs leading-relaxed text-slate-700">{block.text}</p>
                      )}
                    </div>
                  ))}
                </div>
              )}
            </article>
          );
        })}
      </div>
    </div>
  );
}

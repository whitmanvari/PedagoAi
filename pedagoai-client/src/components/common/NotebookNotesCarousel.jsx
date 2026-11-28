import { useRef } from 'react';
import { Link } from 'react-router-dom';
import { ArrowUpRight, ChevronLeft, ChevronRight, StickyNote } from 'lucide-react';

const NOTE_PALETTES = [
  {
    bg: 'bg-[#FEF7D6]',
    border: 'border-amber-200/80',
    tape: 'bg-amber-300/70',
    tag: 'bg-white/80 text-amber-800',
    tilt: '-rotate-1',
  },
  {
    bg: 'bg-[#DEF7EC]',
    border: 'border-emerald-200/80',
    tape: 'bg-emerald-300/65',
    tag: 'bg-white/80 text-emerald-800',
    tilt: 'rotate-1',
  },
  {
    bg: 'bg-[#EDE9FE]',
    border: 'border-violet-200/80',
    tape: 'bg-violet-300/65',
    tag: 'bg-white/80 text-violet-800',
    tilt: '-rotate-1',
  },
  {
    bg: 'bg-[#FFE8DC]',
    border: 'border-orange-200/80',
    tape: 'bg-orange-300/65',
    tag: 'bg-white/80 text-orange-800',
    tilt: 'rotate-1',
  },
  {
    bg: 'bg-[#E0F2FE]',
    border: 'border-sky-200/80',
    tape: 'bg-sky-300/65',
    tag: 'bg-white/80 text-sky-800',
    tilt: '-rotate-1',
  },
];

export default function NotebookNotesCarousel({
  title = 'Çalışma Notları & İpuçları',
  subtitle = 'Sağa-sola kaydırarak pedagojik hatırlatmalara ve hızlı eylemlere göz atın.',
  notes = [],
}) {
  const scrollerRef = useRef(null);

  if (!notes.length) return null;

  const scrollByAmount = (delta) => {
    if (!scrollerRef.current) return;
    scrollerRef.current.scrollBy({ left: delta, behavior: 'smooth' });
  };

  return (
    <section className="space-y-4">
      <div className="flex flex-col gap-2 sm:flex-row sm:items-end sm:justify-between">
        <div>
          <span className="inline-flex items-center gap-1.5 text-xs font-semibold uppercase tracking-wider text-slate-500">
            <StickyNote className="h-3.5 w-3.5 text-amber-600" />
            Not Defteri
          </span>
          <h2 className="mt-1 font-serif text-xl font-semibold text-slate-900">{title}</h2>
          {subtitle && <p className="text-xs text-slate-500">{subtitle}</p>}
        </div>

        <div className="flex items-center gap-2">
          <button
            type="button"
            onClick={() => scrollByAmount(-320)}
            className="flex h-9 w-9 items-center justify-center rounded-full border border-slate-200 bg-white text-slate-600 shadow-2xs transition-colors hover:bg-slate-50 hover:text-slate-900"
            aria-label="Sola kaydır"
          >
            <ChevronLeft className="h-4 w-4" />
          </button>
          <button
            type="button"
            onClick={() => scrollByAmount(320)}
            className="flex h-9 w-9 items-center justify-center rounded-full border border-slate-200 bg-white text-slate-600 shadow-2xs transition-colors hover:bg-slate-50 hover:text-slate-900"
            aria-label="Sağa kaydır"
          >
            <ChevronRight className="h-4 w-4" />
          </button>
        </div>
      </div>

      <div
        ref={scrollerRef}
        className="no-scrollbar flex snap-x snap-mandatory gap-5 overflow-x-auto px-1 pb-4 pt-4"
      >
        {notes.map((note, idx) => {
          const palette = NOTE_PALETTES[idx % NOTE_PALETTES.length];
          return (
            <div
              key={`${note.title}-${idx}`}
              className={`group relative flex w-[275px] shrink-0 snap-start flex-col justify-between rounded-2xl border p-5 pt-6 shadow-sm transition-all duration-200 hover:rotate-0 hover:-translate-y-1 hover:shadow-md sm:w-[300px] notebook-paper ${palette.bg} ${palette.border} ${palette.tilt}`}
            >
              <div
                aria-hidden="true"
                className={`absolute -top-2.5 left-1/2 h-5 w-16 -translate-x-1/2 -rotate-2 rounded-xs backdrop-blur-xs ${palette.tape}`}
              />

              <div>
                <div className="flex items-center justify-between gap-2">
                  <span
                    className={`inline-flex rounded-full px-2.5 py-0.5 text-[11px] font-semibold ${palette.tag}`}
                  >
                    {note.tag}
                  </span>
                  <span className="font-mono text-[11px] font-semibold text-slate-500/80">
                    #{String(idx + 1).padStart(2, '0')}
                  </span>
                </div>

                <h3 className="mt-3 font-serif text-base font-semibold leading-snug text-slate-900">
                  {note.title}
                </h3>
                <p className="mt-2 text-xs leading-[1.75] text-slate-700">{note.body}</p>
              </div>

              {note.to && (
                <div className="mt-4 flex justify-end pt-2">
                  <Link
                    to={note.to}
                    className="inline-flex items-center gap-1 rounded-full bg-white/85 px-3 py-1.5 text-xs font-semibold text-slate-800 shadow-2xs transition-colors hover:bg-white"
                  >
                    {note.actionLabel || 'İncele'}
                    <ArrowUpRight className="h-3.5 w-3.5 transition-transform group-hover:translate-x-0.5 group-hover:-translate-y-0.5" />
                  </Link>
                </div>
              )}
            </div>
          );
        })}
      </div>
    </section>
  );
}

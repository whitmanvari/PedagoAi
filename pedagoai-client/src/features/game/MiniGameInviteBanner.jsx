import { Link } from 'react-router-dom';
import { ArrowRight, Gamepad2, Sparkles } from 'lucide-react';
import GameCharacterSprite from './GameCharacterSprite';

export default function MiniGameInviteBanner({ compact = false }) {
  return (
    <div className="relative overflow-hidden rounded-3xl border border-indigo-200/80 bg-gradient-to-r from-[#EEF2FF] via-[#FDFCF9] to-[#ECFDF5] p-5 shadow-xs sm:p-6">
      <div
        aria-hidden="true"
        className="brisk-grid pointer-events-none absolute inset-0 opacity-40"
      />

      <div className="relative z-10 flex flex-col items-start justify-between gap-5 md:flex-row md:items-center">
        <div className="flex items-center gap-4">
          <div className="hidden items-end -space-x-3 sm:flex">
            <GameCharacterSprite character="kahraman" state="idle" size={compact ? 'xs' : 'sm'} />
            <GameCharacterSprite character="rehber" state="idle" size="xs" />
          </div>

          <div>
            <span className="inline-flex items-center gap-1.5 rounded-full border border-indigo-200 bg-white/90 px-3 py-0.5 text-[11px] font-bold text-indigo-700">
              <Gamepad2 className="h-3.5 w-3.5" />
              Oyun Alanı
            </span>
            <h2 className="mt-2 font-serif text-xl font-semibold text-slate-900">
              Kavram Muhafızı: Bulmaca Macerası
            </h2>
            <p className="mt-1 max-w-xl text-xs leading-relaxed text-slate-600 sm:text-sm">
              Sınıf quizlerinden veya hazır eğitim destelerinden kavramları eşleştir, enerji
              ışınlarıyla Muhafızın kalkanını aş ve kombo serisi yakala!
            </p>
          </div>
        </div>

        <Link
          to="/student/game"
          className="inline-flex w-full shrink-0 items-center justify-center gap-2 rounded-2xl bg-indigo-600 px-5 py-3 text-sm font-semibold text-white shadow-sm transition-all hover:-translate-y-0.5 hover:bg-indigo-700 md:w-auto"
        >
          <Sparkles className="h-4 w-4 text-amber-200" />
          Hemen Oyna
          <ArrowRight className="h-4 w-4" />
        </Link>
      </div>
    </div>
  );
}

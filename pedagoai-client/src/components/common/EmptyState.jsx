import PedagoMascot from './PedagoMascot';

export default function EmptyState({ icon: Icon, title, description, action, showMascot = true }) {
  return (
    <div className="flex flex-col items-center justify-center rounded-3xl border border-dashed border-stone-300 bg-[#FDFCF9] px-6 py-12 text-center">
      <div className="relative flex items-center justify-center">
        {showMascot ? (
          <>
            <PedagoMascot size="md" mood="idle" />
            {Icon && (
              <div className="absolute -bottom-1 -right-2 flex h-7 w-7 items-center justify-center rounded-xl border border-white bg-amber-100 text-amber-800 shadow-xs">
                <Icon className="h-3.5 w-3.5" />
              </div>
            )}
          </>
        ) : (
          Icon && (
            <div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-indigo-50 text-indigo-600">
              <Icon className="h-6 w-6" />
            </div>
          )
        )}
      </div>

      <h3 className="mt-4 font-serif text-lg font-semibold text-slate-900">{title}</h3>
      {description && (
        <p className="mt-1.5 max-w-md text-sm leading-relaxed text-slate-500">{description}</p>
      )}
      {action && <div className="mt-5">{action}</div>}
    </div>
  );
}

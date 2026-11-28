import { Loader2 } from 'lucide-react';
import PedagoMascot from './PedagoMascot';

export default function LoadingSpinner({
  fullScreen = false,
  ai = false,
  message = 'Yükleniyor...',
}) {
  if (fullScreen) {
    return (
      <div className="pedago-atmosphere flex min-h-screen flex-col items-center justify-center gap-4 px-4">
        <PedagoMascot size="lg" mood="thinking" />
        <div className="flex items-center gap-2 rounded-full border border-stone-200 bg-white/90 px-4 py-2 shadow-xs">
          <Loader2 className="h-4 w-4 animate-spin text-indigo-600" />
          <p className="text-sm font-medium text-slate-700">{message}</p>
        </div>
      </div>
    );
  }

  if (ai) {
    return (
      <div className="flex flex-col items-center justify-center gap-3 rounded-2xl border border-indigo-200/80 bg-gradient-to-br from-indigo-50/70 via-white to-amber-50/50 px-6 py-8 text-center">
        <PedagoMascot size="md" mood="thinking" />
        <div className="flex items-center gap-2 text-indigo-800">
          <Loader2 className="h-4 w-4 animate-spin" />
          <span className="text-sm font-semibold">{message}</span>
        </div>
        <p className="max-w-sm text-xs text-slate-500">
          Yapılandırılmış pedagojik içerik hazırlanıyor ve şema doğrulamasından geçiriliyor.
        </p>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center justify-center gap-2.5 py-8 text-slate-600">
      <PedagoMascot size="sm" mood="thinking" />
      <div className="flex items-center gap-2">
        <Loader2 className="h-4 w-4 animate-spin text-indigo-600" />
        <span className="text-sm font-medium">{message}</span>
      </div>
    </div>
  );
}

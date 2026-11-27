import { useState } from 'react';
import { Check, Copy, KeyRound, RefreshCw } from 'lucide-react';
import { useDispatch } from 'react-redux';
import { addToast } from '../../store/uiSlice';
import Button from '../../components/common/Button';
import ConfirmDialog from '../../components/common/ConfirmDialog';

export default function JoinCodeBanner({ joinCode, isArchived, onRegenerate, loading }) {
  const dispatch = useDispatch();
  const [copied, setCopied] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);

  const handleCopy = async () => {
    if (!joinCode) return;
    try {
      await navigator.clipboard.writeText(joinCode);
      setCopied(true);
      dispatch(addToast({ type: 'success', message: `Katılım kodu kopyalandı: ${joinCode}` }));
      setTimeout(() => setCopied(false), 2000);
    } catch {
      dispatch(addToast({ type: 'error', message: 'Katılım kodu kopyalanamadı.' }));
    }
  };

  const handleConfirmRegenerate = async () => {
    await onRegenerate();
    setConfirmOpen(false);
  };

  return (
    <>
      <div className="flex flex-col gap-4 rounded-2xl border border-indigo-200 bg-indigo-50/70 p-5 sm:flex-row sm:items-center sm:justify-between">
        <div className="flex items-center gap-3.5">
          <div className="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl bg-indigo-600 text-white shadow-sm">
            <KeyRound className="h-5 w-5" />
          </div>
          <div>
            <p className="text-xs font-semibold uppercase tracking-wider text-indigo-700">
              Sınıf Katılım Kodu
            </p>
            <p className="mt-0.5 font-mono text-2xl font-bold tracking-widest text-slate-900">
              {joinCode}
            </p>
            <p className="text-xs text-slate-600">
              Öğrencileriniz bu kodu girerek sınıfa doğrudan katılabilir.
            </p>
          </div>
        </div>

        <div className="flex flex-wrap items-center gap-2.5">
          <Button variant="primary" onClick={handleCopy}>
            {copied ? <Check className="h-4 w-4" /> : <Copy className="h-4 w-4" />}
            {copied ? 'Kopyalandı' : 'Kodu Kopyala'}
          </Button>
          {!isArchived && (
            <Button
              variant="secondary"
              onClick={() => setConfirmOpen(true)}
              disabled={loading}
            >
              <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
              Kodu Yenile
            </Button>
          )}
        </div>
      </div>

      <ConfirmDialog
        isOpen={confirmOpen}
        onClose={() => setConfirmOpen(false)}
        onConfirm={handleConfirmRegenerate}
        title="Katılım Kodunu Yenile"
        message="Yeni bir katılım kodu üretildiğinde mevcut kod geçersiz olur. Halihazırda kayıtlı öğrenciler etkilenmez."
        confirmLabel="Kodu Yenile"
        variant="primary"
        loading={loading}
      />
    </>
  );
}

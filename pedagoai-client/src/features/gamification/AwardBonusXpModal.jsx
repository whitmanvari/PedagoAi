import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { AlertCircle, Award, Coins, Send, Zap } from 'lucide-react';
import { awardClassroomBonusXp } from '../../store/gamificationSlice';
import { addToast } from '../../store/uiSlice';
import Modal from '../../components/common/Modal';
import Button from '../../components/common/Button';
import { TEACHER_BONUS_PRESETS, TEACHER_BONUS_REASONS } from './gamificationMeta';

export default function AwardBonusXpModal({
  isOpen,
  onClose,
  classroomId,
  students = [],
  preselectedStudent = null,
}) {
  const dispatch = useDispatch();
  const { bonusSubmitting } = useSelector((state) => state.gamification);

  const [studentId, setStudentId] = useState('');
  const [xpAmount, setXpAmount] = useState(25);
  const [coinAmount, setCoinAmount] = useState('');
  const [reason, setReason] = useState('');
  const [formError, setFormError] = useState(null);

  useEffect(() => {
    if (!isOpen) return;
    if (preselectedStudent?.studentId) {
      setStudentId(preselectedStudent.studentId);
    } else if (students.length > 0) {
      setStudentId(students[0].studentId);
    } else {
      setStudentId('');
    }
    setXpAmount(25);
    setCoinAmount('');
    setReason('');
    setFormError(null);
  }, [isOpen, preselectedStudent, students]);

  const parsedXp = Number(xpAmount);
  const autoCoinPreview =
    coinAmount === '' && Number.isFinite(parsedXp) && parsedXp >= 5
      ? Math.max(0, Math.floor(parsedXp / 2))
      : Number(coinAmount || 0);

  const handleSubmit = async (event) => {
    event.preventDefault();
    setFormError(null);

    if (!studentId) {
      setFormError('Lütfen bonus XP göndermek istediğiniz öğrenciyi seçin.');
      return;
    }

    if (!Number.isFinite(parsedXp) || parsedXp < 5 || parsedXp > 250) {
      setFormError('Bonus XP miktarı 5 ile 250 arasında olmalıdır.');
      return;
    }

    let parsedCoin;
    if (coinAmount !== '') {
      parsedCoin = Number(coinAmount);
      if (!Number.isFinite(parsedCoin) || parsedCoin < 0 || parsedCoin > 100) {
        setFormError('Bonus PedagoPuan miktarı 0 ile 100 arasında olmalıdır.');
        return;
      }
    }

    const trimmedReason = reason.trim();
    if (trimmedReason.length < 3) {
      setFormError('Akademik gerekçe en az 3 karakter olmalıdır.');
      return;
    }

    const payload = {
      studentId,
      xpAmount: Math.round(parsedXp),
      reason: trimmedReason,
    };
    if (parsedCoin !== undefined) {
      payload.coinAmount = Math.round(parsedCoin);
    }

    const result = await dispatch(awardClassroomBonusXp({ classroomId, payload }));

    if (awardClassroomBonusXp.fulfilled.match(result)) {
      const data = result.payload?.data;
      dispatch(
        addToast({
          type: 'success',
          message:
            result.payload?.message ||
            `${data?.studentName || 'Öğrenci'} için +${data?.xpAwarded || payload.xpAmount} XP bonus gönderildi.`,
        })
      );
      onClose?.();
    } else {
      const firstFieldError = result.payload?.errors
        ? Object.values(result.payload.errors).flat()[0]
        : null;
      setFormError(firstFieldError || result.payload?.message || 'Bonus XP gönderilemedi.');
    }
  };

  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      title="Akademik Bonus XP Gönder"
      subtitle="Nitelikli katılım, kavramsal gelişim veya iş birliği için öğrenciye gerekçeli XP takdiri ekleyin."
      maxWidth="max-w-lg"
    >
      <form onSubmit={handleSubmit} className="space-y-5">
        {formError && (
          <div className="flex items-start gap-2.5 rounded-xl border border-rose-200 bg-rose-50 px-3.5 py-2.5 text-xs font-medium text-rose-800">
            <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
            <span>{formError}</span>
          </div>
        )}

        <div>
          <label className="mb-1.5 block text-xs font-semibold uppercase tracking-wide text-slate-600">
            Öğrenci
          </label>
          <select
            value={studentId}
            onChange={(e) => setStudentId(e.target.value)}
            disabled={bonusSubmitting || students.length === 0}
            className="w-full rounded-xl border border-slate-300 bg-white px-3.5 py-2.5 text-sm font-medium text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100 disabled:bg-slate-50"
            required
          >
            {students.length === 0 && <option value="">Kayıtlı öğrenci bulunamadı</option>}
            {students.map((student) => (
              <option key={student.studentId} value={student.studentId}>
                {student.studentName || `${student.firstName || ''} ${student.lastName || ''}`.trim()}
              </option>
            ))}
          </select>
        </div>

        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
          <div>
            <label className="mb-1.5 block text-xs font-semibold uppercase tracking-wide text-slate-600">
              Bonus XP (5–250)
            </label>
            <input
              type="number"
              min={5}
              max={250}
              step={5}
              value={xpAmount}
              onChange={(e) => setXpAmount(e.target.value)}
              disabled={bonusSubmitting}
              className="w-full rounded-xl border border-slate-300 px-3.5 py-2 text-sm font-semibold text-slate-900 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
              required
            />
            <div className="mt-2 flex flex-wrap gap-1.5">
              {TEACHER_BONUS_PRESETS.map((preset) => (
                <button
                  key={preset}
                  type="button"
                  onClick={() => setXpAmount(preset)}
                  className={`rounded-lg border px-2 py-1 text-xs font-semibold transition-colors ${
                    Number(xpAmount) === preset
                      ? 'border-indigo-600 bg-indigo-600 text-white'
                      : 'border-slate-200 bg-slate-50 text-slate-700 hover:bg-slate-100'
                  }`}
                >
                  +{preset} XP
                </button>
              ))}
            </div>
          </div>

          <div>
            <label className="mb-1.5 block text-xs font-semibold uppercase tracking-wide text-slate-600">
              PedagoPuan (Opsiyonel, 0–100)
            </label>
            <input
              type="number"
              min={0}
              max={100}
              value={coinAmount}
              onChange={(e) => setCoinAmount(e.target.value)}
              placeholder={`Otomatik: ${autoCoinPreview}`}
              disabled={bonusSubmitting}
              className="w-full rounded-xl border border-slate-300 px-3.5 py-2 text-sm text-slate-900 placeholder:text-slate-400 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            />
            <p className="mt-1.5 text-[11px] text-slate-500">
              Boş bırakılırsa XP miktarının yarısı ({autoCoinPreview} Puan) otomatik tanımlanır.
            </p>
          </div>
        </div>

        <div>
          <label className="mb-1.5 block text-xs font-semibold uppercase tracking-wide text-slate-600">
            Akademik Gerekçe
          </label>
          <textarea
            rows={3}
            maxLength={300}
            value={reason}
            onChange={(e) => setReason(e.target.value)}
            disabled={bonusSubmitting}
            placeholder="Örn: Fotosentez deneyinde değişkenleri net biçimde açıklayarak sınıfa katkı sağladı."
            className="w-full rounded-xl border border-slate-300 px-3.5 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
            required
          />
          <div className="mt-2 flex flex-wrap gap-1.5">
            {TEACHER_BONUS_REASONS.map((chip) => (
              <button
                key={chip}
                type="button"
                onClick={() => setReason(chip)}
                className="rounded-full border border-stone-200 bg-[#FAF8F4] px-2.5 py-1 text-[11px] font-medium text-slate-700 transition-colors hover:border-indigo-300 hover:bg-indigo-50 hover:text-indigo-800"
              >
                {chip}
              </button>
            ))}
          </div>
        </div>

        <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-stone-200 bg-[#FAF8F4] px-4 py-3 text-xs">
          <span className="inline-flex items-center gap-1.5 font-semibold text-slate-700">
            <Award className="h-4 w-4 text-indigo-600" />
            Gönderilecek Ödül Özeti
          </span>
          <div className="flex items-center gap-2 font-bold">
            <span className="inline-flex items-center gap-1 rounded-full bg-indigo-50 px-2.5 py-0.5 text-indigo-700">
              <Zap className="h-3 w-3" />+{Number.isFinite(parsedXp) ? Math.max(0, parsedXp) : 0} XP
            </span>
            <span className="inline-flex items-center gap-1 rounded-full bg-amber-50 px-2.5 py-0.5 text-amber-800">
              <Coins className="h-3 w-3" />+{Math.max(0, autoCoinPreview)} Puan
            </span>
          </div>
        </div>

        <div className="flex justify-end gap-2.5 border-t border-slate-100 pt-4">
          <Button variant="secondary" onClick={onClose} disabled={bonusSubmitting}>
            Vazgeç
          </Button>
          <Button type="submit" loading={bonusSubmitting} disabled={students.length === 0}>
            <Send className="h-4 w-4" />
            Bonus XP Gönder
          </Button>
        </div>
      </form>
    </Modal>
  );
}

import { useEffect, useState } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import {
  AlertCircle,
  ArrowLeft,
  ArrowRight,
  Check,
  Coins,
  Sparkles,
  X,
  Zap,
} from 'lucide-react';
import {
  completeGamificationOnboarding,
  dismissOnboardingForSession,
} from '../../store/gamificationSlice';
import { addToast } from '../../store/uiSlice';
import PedagoMascot from '../../components/common/PedagoMascot';
import Button from '../../components/common/Button';
import {
  ONBOARDING_GOALS,
  ONBOARDING_STUDY_STYLES,
  STARTER_MASCOT_THEMES,
} from './gamificationMeta';

const STEPS = [
  {
    id: 1,
    tag: 'Adım 1 / 3',
    title: 'Bu dönemdeki ana öğrenme hedefin nedir?',
    subtitle: 'Seçimin, görevlerin ve PedagoAI yolculuğunun odak noktasını kişiselleştirir.',
  },
  {
    id: 2,
    tag: 'Adım 2 / 3',
    title: 'En verimli nasıl öğrenirsin?',
    subtitle: 'Sana en uygun çalışma stilini seç; her gün düzenli küçük adımlarla ilerle.',
  },
  {
    id: 3,
    tag: 'Adım 3 / 3',
    title: 'Öğrenme arkadaşını seç',
    subtitle: 'Başlangıç maskot temanı belirle. Kazandığın PedagoPuanlarla yeni temalar açabilirsin.',
  },
];

export default function GamificationOnboardingModal({
  forceOpen = false,
  manualOnly = false,
  onClose,
}) {
  const dispatch = useDispatch();
  const { user, role } = useSelector((state) => state.auth);
  const { profile, profileLoaded, actionLoading, onboardingDismissed } = useSelector(
    (state) => state.gamification
  );

  const autoOpen =
    !manualOnly &&
    profileLoaded &&
    Boolean(profile) &&
    profile.hasCompletedOnboarding === false &&
    !onboardingDismissed;

  const isVisible = role === 'Student' && (forceOpen || autoOpen);

  const [step, setStep] = useState(1);
  const [learningGoal, setLearningGoal] = useState('deep_understanding');
  const [studyStyle, setStudyStyle] = useState('socratic');
  const [selectedMascotTheme, setSelectedMascotTheme] = useState('default');
  const [submitError, setSubmitError] = useState(null);

  const ownedRewardThemes = (profile?.rewards || [])
    .filter((r) => r.category === 'MascotTheme' && r.isUnlocked)
    .map((r) => ({
      key: r.previewKey,
      name: r.name,
      description: r.description,
    }));

  const availableMascotThemes = [
    ...STARTER_MASCOT_THEMES,
    ...ownedRewardThemes.filter(
      (owned) => !STARTER_MASCOT_THEMES.some((starter) => starter.key === owned.key)
    ),
  ];

  useEffect(() => {
    if (isVisible && profile) {
      setStep(1);
      setLearningGoal(profile.learningGoal || 'deep_understanding');
      setStudyStyle(profile.studyStyle || 'socratic');
      setSelectedMascotTheme(profile.selectedMascotTheme || 'default');
      setSubmitError(null);
    }
  }, [isVisible, profile]);

  if (!isVisible) {
    return null;
  }

  const currentStep = STEPS[step - 1];
  const progressPercent = Math.round((step / STEPS.length) * 100);
  const isFirstTime = !profile?.hasCompletedOnboarding;

  const handleClose = () => {
    if (onClose) {
      onClose();
    } else {
      dispatch(dismissOnboardingForSession());
    }
  };

  const handleComplete = async () => {
    if (!learningGoal) {
      setSubmitError('Lütfen bir öğrenme hedefi seç.');
      return;
    }

    setSubmitError(null);
    const result = await dispatch(
      completeGamificationOnboarding({
        learningGoal,
        studyStyle,
        selectedMascotTheme,
      })
    );

    if (completeGamificationOnboarding.fulfilled.match(result)) {
      dispatch(
        addToast({
          type: 'success',
          message: result.payload?.message || 'Öğrenme tercihlerin kaydedildi!',
        })
      );
      if (onClose) onClose();
    } else {
      setSubmitError(result.payload?.message || 'Tercihler kaydedilirken bir hata oluştu.');
    }
  };

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4">
      <div
        className="fixed inset-0 bg-slate-900/50 backdrop-blur-xs"
        onClick={handleClose}
        aria-hidden="true"
      />

      <div
        role="dialog"
        aria-modal="true"
        className="animate-modal-pop relative z-10 flex max-h-[90vh] w-full max-w-2xl flex-col overflow-hidden rounded-3xl border border-stone-200 bg-[#FDFCF9] shadow-2xl"
      >
        <div className="border-b border-stone-200/80 bg-white/80 px-6 py-4">
          <div className="flex items-center justify-between gap-4">
            <div className="flex items-center gap-2.5">
              <span className="inline-flex items-center gap-1.5 rounded-full bg-indigo-50 px-3 py-1 text-xs font-semibold text-indigo-700">
                <Sparkles className="h-3.5 w-3.5" />
                {currentStep.tag}
              </span>
              {user?.firstName && (
                <span className="hidden text-xs font-medium text-slate-500 sm:inline">
                  Hoş geldin, {user.firstName}
                </span>
              )}
            </div>

            <button
              type="button"
              onClick={handleClose}
              className="rounded-xl p-1.5 text-slate-400 transition-colors hover:bg-stone-100 hover:text-slate-700"
              aria-label="Şimdilik kapat"
            >
              <X className="h-5 w-5" />
            </button>
          </div>

          <div className="mt-3.5 h-2 w-full overflow-hidden rounded-full bg-stone-200/80">
            <div
              className="h-full rounded-full bg-gradient-to-r from-indigo-500 via-violet-500 to-emerald-500 transition-all duration-300"
              style={{ width: `${progressPercent}%` }}
            />
          </div>
        </div>

        <div className="flex-1 overflow-y-auto px-6 py-6">
          <div className="text-center">
            <h2 className="font-serif text-2xl font-semibold tracking-tight text-slate-900">
              {currentStep.title}
            </h2>
            <p className="mx-auto mt-1.5 max-w-lg text-sm leading-relaxed text-slate-600">
              {currentStep.subtitle}
            </p>
          </div>

          {submitError && (
            <div className="mt-4 flex items-start gap-2.5 rounded-2xl border border-rose-200 bg-rose-50 px-4 py-3 text-sm text-rose-800">
              <AlertCircle className="mt-0.5 h-4 w-4 shrink-0 text-rose-600" />
              <span>{submitError}</span>
            </div>
          )}

          {step === 1 && (
            <div className="mt-6 grid grid-cols-1 gap-3 sm:grid-cols-2">
              {ONBOARDING_GOALS.map((goal) => {
                const Icon = goal.icon;
                const selected = learningGoal === goal.value;
                return (
                  <button
                    key={goal.value}
                    type="button"
                    onClick={() => setLearningGoal(goal.value)}
                    className={`group relative flex flex-col items-start rounded-2xl border p-4 text-left transition-all duration-150 ${
                      selected
                        ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-200 shadow-xs'
                        : 'border-stone-200 bg-white hover:border-stone-300 hover:bg-stone-50/70'
                    }`}
                  >
                    <div className="flex w-full items-center justify-between">
                      <span
                        className={`flex h-10 w-10 items-center justify-center rounded-xl ${goal.accent}`}
                      >
                        <Icon className="h-5 w-5" />
                      </span>
                      <span
                        className={`flex h-6 w-6 items-center justify-center rounded-full border transition-colors ${
                          selected
                            ? 'border-indigo-600 bg-indigo-600 text-white'
                            : 'border-stone-300 bg-white text-transparent'
                        }`}
                      >
                        <Check className="h-3.5 w-3.5" />
                      </span>
                    </div>
                    <p className="mt-3 text-sm font-bold text-slate-900">{goal.title}</p>
                    <p className="mt-1 text-xs leading-relaxed text-slate-600">{goal.description}</p>
                  </button>
                );
              })}
            </div>
          )}

          {step === 2 && (
            <div className="mt-6 grid grid-cols-1 gap-3 sm:grid-cols-2">
              {ONBOARDING_STUDY_STYLES.map((styleItem) => {
                const Icon = styleItem.icon;
                const selected = studyStyle === styleItem.value;
                return (
                  <button
                    key={styleItem.value}
                    type="button"
                    onClick={() => setStudyStyle(styleItem.value)}
                    className={`group relative flex flex-col items-start rounded-2xl border p-4 text-left transition-all duration-150 ${
                      selected
                        ? 'border-emerald-500 bg-emerald-50/60 ring-2 ring-emerald-200 shadow-xs'
                        : 'border-stone-200 bg-white hover:border-stone-300 hover:bg-stone-50/70'
                    }`}
                  >
                    <div className="flex w-full items-center justify-between">
                      <span
                        className={`flex h-10 w-10 items-center justify-center rounded-xl ${styleItem.accent}`}
                      >
                        <Icon className="h-5 w-5" />
                      </span>
                      <span
                        className={`flex h-6 w-6 items-center justify-center rounded-full border transition-colors ${
                          selected
                            ? 'border-emerald-600 bg-emerald-600 text-white'
                            : 'border-stone-300 bg-white text-transparent'
                        }`}
                      >
                        <Check className="h-3.5 w-3.5" />
                      </span>
                    </div>
                    <p className="mt-3 text-sm font-bold text-slate-900">{styleItem.title}</p>
                    <p className="mt-1 text-xs leading-relaxed text-slate-600">
                      {styleItem.description}
                    </p>
                  </button>
                );
              })}
            </div>
          )}

          {step === 3 && (
            <div className="mt-6 space-y-5">
              <div className="grid grid-cols-2 gap-3 sm:grid-cols-4">
                {availableMascotThemes.map((item) => {
                  const selected = selectedMascotTheme === item.key;
                  return (
                    <button
                      key={item.key}
                      type="button"
                      onClick={() => setSelectedMascotTheme(item.key)}
                      className={`flex flex-col items-center rounded-2xl border p-4 text-center transition-all duration-150 ${
                        selected
                          ? 'border-indigo-500 bg-indigo-50/60 ring-2 ring-indigo-200 shadow-xs'
                          : 'border-stone-200 bg-white hover:border-stone-300 hover:bg-stone-50/70'
                      }`}
                    >
                      <PedagoMascot
                        size="md"
                        mood={selected ? 'happy' : 'idle'}
                        theme={item.key}
                        accessoryKey={null}
                        frameKey={null}
                        useEquipped={false}
                      />
                      <p className="mt-2.5 text-xs font-bold text-slate-900">{item.name}</p>
                      <p className="mt-0.5 text-[11px] leading-snug text-slate-500">
                        {item.description}
                      </p>
                    </button>
                  );
                })}
              </div>

              {isFirstTime && (
                <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-amber-200 bg-gradient-to-r from-amber-50 via-[#FDFCF9] to-emerald-50 px-4 py-3.5">
                  <div>
                    <p className="text-xs font-bold text-slate-900">Hoş Geldin Başlangıç Ödülün Hazır</p>
                    <p className="mt-0.5 text-xs text-slate-600">
                      Seçimini tamamladığında ilk XP ve PedagoPuanların anında hesabına eklenecek.
                    </p>
                  </div>
                  <div className="flex items-center gap-2">
                    <span className="inline-flex items-center gap-1 rounded-full bg-indigo-100 px-2.5 py-1 text-xs font-bold text-indigo-700">
                      <Zap className="h-3.5 w-3.5" />
                      +25 XP
                    </span>
                    <span className="inline-flex items-center gap-1 rounded-full bg-amber-100 px-2.5 py-1 text-xs font-bold text-amber-800">
                      <Coins className="h-3.5 w-3.5" />
                      +15 Puan
                    </span>
                  </div>
                </div>
              )}
            </div>
          )}
        </div>

        <div className="flex items-center justify-between border-t border-stone-200/80 bg-white/90 px-6 py-4">
          {step > 1 ? (
            <Button variant="secondary" onClick={() => setStep((s) => s - 1)} disabled={actionLoading}>
              <ArrowLeft className="h-4 w-4" />
              Geri
            </Button>
          ) : (
            <button
              type="button"
              onClick={handleClose}
              className="text-xs font-semibold text-slate-500 hover:text-slate-700"
            >
              Daha sonra ayarla
            </button>
          )}

          {step < STEPS.length ? (
            <Button onClick={() => setStep((s) => s + 1)}>
              Devam Et
              <ArrowRight className="h-4 w-4" />
            </Button>
          ) : (
            <Button onClick={handleComplete} loading={actionLoading}>
              <Sparkles className="h-4 w-4" />
              {isFirstTime ? 'Yolculuğu Başlat' : 'Tercihleri Kaydet'}
            </Button>
          )}
        </div>
      </div>
    </div>
  );
}

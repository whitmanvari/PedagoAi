export const BLOOM_LEVELS = [
  { value: 'Remember', label: 'Hatırlama', short: 'Remember', color: 'bg-sky-500', pill: 'bg-sky-50 text-sky-700' },
  { value: 'Understand', label: 'Anlama', short: 'Understand', color: 'bg-indigo-500', pill: 'bg-indigo-50 text-indigo-700' },
  { value: 'Apply', label: 'Uygulama', short: 'Apply', color: 'bg-emerald-500', pill: 'bg-emerald-50 text-emerald-700' },
  { value: 'Analyze', label: 'Analiz', short: 'Analyze', color: 'bg-amber-500', pill: 'bg-amber-50 text-amber-800' },
  { value: 'Evaluate', label: 'Değerlendirme', short: 'Evaluate', color: 'bg-orange-500', pill: 'bg-orange-50 text-orange-800' },
  { value: 'Create', label: 'Yaratma', short: 'Create', color: 'bg-purple-500', pill: 'bg-purple-50 text-purple-700' },
];

export const BLOOM_MAP = Object.fromEntries(BLOOM_LEVELS.map((b) => [b.value, b]));

export const DIFFICULTY_OPTIONS = [
  { value: 'Easy', label: 'Kolay', pill: 'bg-emerald-50 text-emerald-700' },
  { value: 'Medium', label: 'Orta', pill: 'bg-amber-50 text-amber-800' },
  { value: 'Hard', label: 'Zor', pill: 'bg-rose-50 text-rose-700' },
];

export const DIFFICULTY_MAP = Object.fromEntries(DIFFICULTY_OPTIONS.map((d) => [d.value, d]));

export const QUESTION_TYPE_OPTIONS = [
  { value: 'MultipleChoice', label: 'Çoktan Seçmeli' },
  { value: 'TrueFalse', label: 'Doğru / Yanlış' },
  { value: 'ShortAnswer', label: 'Açık Uçlu (Kısa Cevap)' },
];

export const QUESTION_TYPE_MAP = Object.fromEntries(QUESTION_TYPE_OPTIONS.map((t) => [t.value, t.label]));

export const SUBMISSION_STATUS_MAP = {
  AutoGraded: { label: 'Otomatik Puanlandı', pill: 'bg-sky-50 text-sky-700' },
  PendingTeacherReview: { label: 'Öğretmen İncelemesinde', pill: 'bg-amber-50 text-amber-800' },
  GradedApproved: { label: 'Onaylandı', pill: 'bg-emerald-50 text-emerald-700' },
};

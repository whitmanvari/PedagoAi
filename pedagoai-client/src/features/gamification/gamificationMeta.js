import {
  Award,
  BookOpen,
  Brain,
  Compass,
  Crown,
  Flame,
  Footprints,
  Lightbulb,
  MessageCircle,
  Rocket,
  Search,
  Sparkles,
  Swords,
  Target,
  Trees,
  Trophy,
  Zap,
} from 'lucide-react';

export const LEAGUE_TIERS = [
  {
    key: 'Kasif',
    displayName: 'Kaşif',
    minXp: 0,
    nextXp: 250,
    tagline: 'Temel kavramları keşfetme ve ilk adımları atma aşaması',
    badgeClass: 'border-emerald-200 bg-emerald-50 text-emerald-800',
    accentBg: 'bg-emerald-500',
    softBg: 'bg-emerald-50/70',
    ringClass: 'ring-emerald-200',
    icon: Compass,
  },
  {
    key: 'Bilgin',
    displayName: 'Bilgin',
    minXp: 250,
    nextXp: 750,
    tagline: 'Düzenli pratik ve Sokratik sorgulama ile derinleşme aşaması',
    badgeClass: 'border-sky-200 bg-sky-50 text-sky-800',
    accentBg: 'bg-sky-500',
    softBg: 'bg-sky-50/70',
    ringClass: 'ring-sky-200',
    icon: BookOpen,
  },
  {
    key: 'Usta',
    displayName: 'Usta',
    minXp: 750,
    nextXp: 1500,
    tagline: 'Üst düzey Bloom sorularında yüksek analitik ustalık aşaması',
    badgeClass: 'border-violet-200 bg-violet-50 text-violet-800',
    accentBg: 'bg-violet-500',
    softBg: 'bg-violet-50/70',
    ringClass: 'ring-violet-200',
    icon: Award,
  },
  {
    key: 'Efsane',
    displayName: 'Efsane',
    minXp: 1500,
    nextXp: null,
    tagline: 'İstikrarlı öğrenme ve liderlik seviyesinde zirve aşaması',
    badgeClass: 'border-amber-200 bg-amber-50 text-amber-800',
    accentBg: 'bg-amber-500',
    softBg: 'bg-amber-50/70',
    ringClass: 'ring-amber-200',
    icon: Crown,
  },
];

export const LEAGUE_BY_KEY = LEAGUE_TIERS.reduce((acc, item) => {
  acc[item.key] = item;
  acc[item.displayName] = item;
  return acc;
}, {});

export const getLeagueMeta = (leagueKeyOrName) =>
  LEAGUE_BY_KEY[leagueKeyOrName] || LEAGUE_TIERS[0];

export const BADGE_ICON_MAP = {
  footprints: {
    icon: Footprints,
    tone: 'bg-emerald-100 text-emerald-700',
    cardClass: 'border-emerald-200/80 bg-gradient-to-br from-emerald-50/90 via-white to-[#FDFCF9]',
  },
  zap: {
    icon: Zap,
    tone: 'bg-amber-100 text-amber-700',
    cardClass: 'border-amber-200/80 bg-gradient-to-br from-amber-50/90 via-white to-[#FDFCF9]',
  },
  crown: {
    icon: Crown,
    tone: 'bg-violet-100 text-violet-700',
    cardClass: 'border-violet-200/80 bg-gradient-to-br from-violet-50/90 via-white to-[#FDFCF9]',
  },
  search: {
    icon: Search,
    tone: 'bg-sky-100 text-sky-700',
    cardClass: 'border-sky-200/80 bg-gradient-to-br from-sky-50/90 via-white to-[#FDFCF9]',
  },
  'message-circle': {
    icon: MessageCircle,
    tone: 'bg-teal-100 text-teal-700',
    cardClass: 'border-teal-200/80 bg-gradient-to-br from-teal-50/90 via-white to-[#FDFCF9]',
  },
  flame: {
    icon: Flame,
    tone: 'bg-orange-100 text-orange-700',
    cardClass: 'border-orange-200/80 bg-gradient-to-br from-orange-50/90 via-white to-[#FDFCF9]',
  },
  swords: {
    icon: Swords,
    tone: 'bg-rose-100 text-rose-700',
    cardClass: 'border-rose-200/80 bg-gradient-to-br from-rose-50/90 via-white to-[#FDFCF9]',
  },
};

export const getBadgeVisual = (iconKey) =>
  BADGE_ICON_MAP[iconKey] || {
    icon: Trophy,
    tone: 'bg-indigo-100 text-indigo-700',
    cardClass: 'border-indigo-200/80 bg-gradient-to-br from-indigo-50/90 via-white to-[#FDFCF9]',
  };

export const REWARD_CATEGORY_META = {
  MascotTheme: {
    label: 'Maskot Teması',
    badgeClass: 'bg-indigo-50 text-indigo-700 border-indigo-200',
  },
  Accessory: {
    label: 'Aksesuar',
    badgeClass: 'bg-amber-50 text-amber-800 border-amber-200',
  },
  ProfileFrame: {
    label: 'Profil Çerçevesi',
    badgeClass: 'bg-emerald-50 text-emerald-700 border-emerald-200',
  },
};

export const TRANSACTION_SOURCE_LABELS = {
  Onboarding: 'Başlangıç Hedefi',
  QuizSubmission: 'Quiz Tamamlama',
  SocraticInteraction: 'Sokratik Sorgulama',
  MisconceptionReview: 'Geri Bildirim İnceleme',
  QuestClaim: 'Görev Ödülü',
  BadgeBonus: 'Rozet Bonusu',
  TeacherBonus: 'Öğretmen Bonusu',
  RewardPurchase: 'Ödül Vitrini',
  DuelVictory: 'Düello Galibiyeti',
};

export const ONBOARDING_GOALS = [
  {
    value: 'deep_understanding',
    title: 'Kavramları Derinlemesine Anla',
    description: 'Ezberlemek yerine neden-sonuç ilişkilerini kurarak kalıcı öğrenme hedefliyorum.',
    icon: Brain,
    accent: 'bg-indigo-100 text-indigo-700',
  },
  {
    value: 'exam_prep',
    title: 'Sınav ve Quizlerde Zirveye Çık',
    description: 'Analiz ve değerlendirme düzeyindeki sorularda yüksek doğruluk yakalamak istiyorum.',
    icon: Target,
    accent: 'bg-emerald-100 text-emerald-700',
  },
  {
    value: 'daily_practice',
    title: 'Günlük Çalışma Serisi Kur',
    description: 'Her gün kısa ama düzenli adımlarla öğrenme alışkanlığımı güçlendirmek istiyorum.',
    icon: Flame,
    accent: 'bg-amber-100 text-amber-700',
  },
  {
    value: 'curiosity_explore',
    title: 'Merakla Sorarak Keşfet',
    description: 'Sokratik ipuçlarıyla kendi çözüm yollarımı bulmak ve yeni sorular üretmek istiyorum.',
    icon: Lightbulb,
    accent: 'bg-violet-100 text-violet-700',
  },
];

export const ONBOARDING_STUDY_STYLES = [
  {
    value: 'socratic',
    title: 'Sokratik Rehberlik',
    description: 'Doğrudan yanıt yerine düşündürücü sorularla ilerlemeyi seviyorum.',
    icon: Sparkles,
    accent: 'bg-teal-100 text-teal-700',
  },
  {
    value: 'step_by_step',
    title: 'Adım Adım Yapılandırılmış',
    description: 'Konuları küçük hedeflere ve günlük görevlere bölerek çalışmak bana iyi geliyor.',
    icon: Compass,
    accent: 'bg-sky-100 text-sky-700',
  },
  {
    value: 'visual',
    title: 'Görsel & Örnek Odaklı',
    description: 'Şemalar, kavramsal bağlantılar ve geri bildirim özetleriyle daha hızlı kavrıyorum.',
    icon: Trees,
    accent: 'bg-emerald-100 text-emerald-700',
  },
  {
    value: 'challenge',
    title: 'Meydan Okuma & Quiz',
    description: 'Kendimi quizlerle sınayıp geri bildirimlerden öğrenmek beni motive ediyor.',
    icon: Rocket,
    accent: 'bg-rose-100 text-rose-700',
  },
];

export const STARTER_MASCOT_THEMES = [
  {
    key: 'default',
    name: 'Klasik Pedago',
    description: 'Sıcak indigo tonlarında dengeli öğrenme arkadaşı',
  },
  {
    key: 'explorer',
    name: 'Altın Kaşif',
    description: 'Enerjik kehribar tonlarıyla yeni konuların peşinde',
  },
  {
    key: 'owl',
    name: 'Bilge Baykuş',
    description: 'Mor akademi vurgusuyla derin düşünen rehber',
  },
  {
    key: 'classic',
    name: 'Sade Akademi',
    description: 'Odaklanmayı destekleyen sakin gece mavisi görünüm',
  },
];

export const TEACHER_BONUS_PRESETS = [10, 25, 50, 100];

export const TEACHER_BONUS_REASONS = [
  'Derste nitelikli ve yapıcı katılım',
  'Üst düzey analitik çözüm yaklaşımı',
  'Akran iş birliği ve paylaşım desteği',
  'Kavram yanılgısını fark edip düzeltme çabası',
];

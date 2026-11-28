import {
  Atom,
  BookOpen,
  Calculator,
  Code2,
  FlaskConical,
  Globe2,
  Languages,
  Landmark,
  Palette,
} from 'lucide-react';

export const PASTEL_THEMES = [
  {
    name: 'butter',
    card: 'bg-[#FEF7D6] border-amber-200/80 hover:border-amber-300',
    preview: 'from-amber-200/70 via-yellow-100/80 to-white/60',
    iconBg: 'bg-amber-500 text-white',
    pill: 'bg-white/85 text-amber-900',
    arrow: 'bg-amber-900/10 text-amber-950 group-hover:bg-amber-900 group-hover:text-white',
    patternDot: 'rgba(217, 119, 6, 0.22)',
  },
  {
    name: 'mint',
    card: 'bg-[#DEF7EC] border-emerald-200/80 hover:border-emerald-300',
    preview: 'from-emerald-200/70 via-teal-100/75 to-white/60',
    iconBg: 'bg-emerald-600 text-white',
    pill: 'bg-white/85 text-emerald-900',
    arrow: 'bg-emerald-900/10 text-emerald-950 group-hover:bg-emerald-700 group-hover:text-white',
    patternDot: 'rgba(5, 150, 105, 0.22)',
  },
  {
    name: 'lavender',
    card: 'bg-[#EDE9FE] border-violet-200/80 hover:border-violet-300',
    preview: 'from-violet-200/75 via-indigo-100/75 to-white/60',
    iconBg: 'bg-indigo-600 text-white',
    pill: 'bg-white/85 text-indigo-900',
    arrow: 'bg-indigo-900/10 text-indigo-950 group-hover:bg-indigo-700 group-hover:text-white',
    patternDot: 'rgba(99, 102, 241, 0.22)',
  },
  {
    name: 'peach',
    card: 'bg-[#FFE8DC] border-orange-200/80 hover:border-orange-300',
    preview: 'from-orange-200/75 via-rose-100/70 to-white/60',
    iconBg: 'bg-orange-500 text-white',
    pill: 'bg-white/85 text-orange-900',
    arrow: 'bg-orange-900/10 text-orange-950 group-hover:bg-orange-600 group-hover:text-white',
    patternDot: 'rgba(234, 88, 12, 0.22)',
  },
  {
    name: 'sky',
    card: 'bg-[#E0F2FE] border-sky-200/80 hover:border-sky-300',
    preview: 'from-sky-200/75 via-cyan-100/70 to-white/60',
    iconBg: 'bg-sky-600 text-white',
    pill: 'bg-white/85 text-sky-900',
    arrow: 'bg-sky-900/10 text-sky-950 group-hover:bg-sky-700 group-hover:text-white',
    patternDot: 'rgba(2, 132, 199, 0.22)',
  },
  {
    name: 'rose',
    card: 'bg-[#FCE7F3] border-pink-200/80 hover:border-pink-300',
    preview: 'from-pink-200/70 via-rose-100/70 to-white/60',
    iconBg: 'bg-pink-600 text-white',
    pill: 'bg-white/85 text-pink-900',
    arrow: 'bg-pink-900/10 text-pink-950 group-hover:bg-pink-700 group-hover:text-white',
    patternDot: 'rgba(219, 39, 119, 0.2)',
  },
];

const hashText = (value = '') => {
  let hash = 0;
  for (let i = 0; i < value.length; i += 1) {
    hash = (hash * 31 + value.charCodeAt(i)) % 997;
  }
  return Math.abs(hash);
};

export function resolveSubjectVisual(subject = '', seedKey = '') {
  const lower = String(subject || '').toLowerCase();

  let Icon = BookOpen;
  let themeIndex = hashText(`${subject}-${seedKey}`) % PASTEL_THEMES.length;

  if (lower.includes('fen') || lower.includes('biyoloji') || lower.includes('kimya')) {
    Icon = FlaskConical;
    themeIndex = 1;
  } else if (lower.includes('fizik') || lower.includes('astronomi')) {
    Icon = Atom;
    themeIndex = 4;
  } else if (lower.includes('mat') || lower.includes('geometri')) {
    Icon = Calculator;
    themeIndex = 2;
  } else if (lower.includes('tarih') || lower.includes('inkılap') || lower.includes('sosyal')) {
    Icon = Landmark;
    themeIndex = 0;
  } else if (lower.includes('coğrafya') || lower.includes('cografya')) {
    Icon = Globe2;
    themeIndex = 1;
  } else if (lower.includes('ingilizce') || lower.includes('dil') || lower.includes('türkçe') || lower.includes('edebiyat')) {
    Icon = Languages;
    themeIndex = 3;
  } else if (lower.includes('bilişim') || lower.includes('kod') || lower.includes('yazılım') || lower.includes('bilgisayar')) {
    Icon = Code2;
    themeIndex = 4;
  } else if (lower.includes('sanat') || lower.includes('resim') || lower.includes('müzik')) {
    Icon = Palette;
    themeIndex = 5;
  }

  return {
    Icon,
    theme: PASTEL_THEMES[themeIndex],
  };
}

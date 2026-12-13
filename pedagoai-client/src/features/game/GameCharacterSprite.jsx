import { useState } from 'react';

const CHARACTER_CONFIG = {
  kahraman: {
    src: '/characters/kahraman.png',
    alt: 'Kaşif Robot Kahraman',
    defaultDirection: 'right',
    auraIdle: 'from-indigo-300/35 via-sky-200/25 to-transparent',
    auraAttack: 'from-amber-300/60 via-indigo-400/40 to-transparent',
    auraHit: 'from-rose-400/50 via-rose-200/30 to-transparent',
    auraCheer: 'from-emerald-300/55 via-amber-200/35 to-transparent',
  },
  muhafiz: {
    src: '/characters/muhafiz.png',
    alt: 'Kalkanlı Bulmaca Muhafızı',
    defaultDirection: 'left',
    auraIdle: 'from-violet-300/35 via-fuchsia-200/25 to-transparent',
    auraAttack: 'from-rose-400/55 via-violet-300/35 to-transparent',
    auraHit: 'from-rose-500/60 via-amber-300/35 to-transparent',
    auraCheer: 'from-violet-300/45 via-indigo-200/30 to-transparent',
  },
  rehber: {
    src: '/characters/rehber.png',
    alt: 'Gözlüklü Bilge Baykuş Rehber',
    defaultDirection: 'right',
    auraIdle: 'from-amber-300/35 via-emerald-200/25 to-transparent',
    auraAttack: 'from-amber-300/55 via-sky-200/35 to-transparent',
    auraHit: 'from-rose-300/45 via-amber-200/25 to-transparent',
    auraCheer: 'from-amber-300/60 via-emerald-300/40 to-transparent',
  },
};

const SIZE_CLASSES = {
  xs: 'h-14 w-14',
  sm: 'h-20 w-20 sm:h-24 sm:w-24',
  md: 'h-24 w-24 sm:h-32 sm:w-32',
  lg: 'h-28 w-28 sm:h-36 sm:w-36 md:h-40 md:w-40',
};

function FallbackCharacterSvg({ character }) {
  if (character === 'muhafiz') {
    return (
      <svg viewBox="0 0 120 120" fill="none" className="h-full w-full">
        <circle cx="60" cy="60" r="46" fill="#EDE9FE" />
        <path
          d="M60 18L94 32V60C94 82 78 97 60 104C42 97 26 82 26 60V32L60 18Z"
          fill="#6D28D9"
          stroke="#C4B5FD"
          strokeWidth="4"
        />
        <rect x="40" y="44" width="40" height="24" rx="12" fill="#F5F3FF" />
        <circle cx="51" cy="56" r="4.5" fill="#3B0764" />
        <circle cx="69" cy="56" r="4.5" fill="#3B0764" />
        <path d="M51 77H69" stroke="#FDE68A" strokeWidth="4" strokeLinecap="round" />
      </svg>
    );
  }

  if (character === 'rehber') {
    return (
      <svg viewBox="0 0 120 120" fill="none" className="h-full w-full">
        <circle cx="60" cy="62" r="44" fill="#FEF3C7" />
        <path d="M36 36L28 20L48 28Z" fill="#B45309" />
        <path d="M84 36L92 20L72 28Z" fill="#B45309" />
        <ellipse cx="60" cy="64" rx="34" ry="36" fill="#D97706" />
        <ellipse cx="60" cy="74" rx="22" ry="22" fill="#FFFBEB" />
        <circle cx="48" cy="54" r="10" fill="#FFFFFF" stroke="#78350F" strokeWidth="3" />
        <circle cx="72" cy="54" r="10" fill="#FFFFFF" stroke="#78350F" strokeWidth="3" />
        <path d="M58 54H62" stroke="#78350F" strokeWidth="3" />
        <circle cx="48" cy="54" r="4" fill="#1E293B" />
        <circle cx="72" cy="54" r="4" fill="#1E293B" />
        <path d="M55 64L60 72L65 64Z" fill="#F59E0B" />
      </svg>
    );
  }

  return (
    <svg viewBox="0 0 120 120" fill="none" className="h-full w-full">
      <circle cx="60" cy="60" r="46" fill="#E0E7FF" />
      <path d="M60 16V28" stroke="#4F46E5" strokeWidth="4" strokeLinecap="round" />
      <circle cx="60" cy="14" r="5" fill="#FBBF24" />
      <rect x="28" y="28" width="64" height="58" rx="22" fill="#4F46E5" />
      <rect x="38" y="42" width="44" height="28" rx="14" fill="#F8FAFC" />
      <circle cx="51" cy="56" r="4.5" fill="#1E1B4B" />
      <circle cx="69" cy="56" r="4.5" fill="#1E1B4B" />
      <path d="M53 64C55.5 67.5 64.5 67.5 67 64" stroke="#4F46E5" strokeWidth="3" strokeLinecap="round" />
      <rect x="44" y="88" width="32" height="14" rx="7" fill="#6366F1" />
    </svg>
  );
}

export default function GameCharacterSprite({
  character = 'kahraman',
  state = 'idle',
  size = 'md',
  direction,
  label,
  className = '',
}) {
  const [imageFailed, setImageFailed] = useState(false);

  const config = CHARACTER_CONFIG[character] || CHARACTER_CONFIG.kahraman;
  const resolvedDirection = direction || config.defaultDirection;
  const sizeClass = SIZE_CLASSES[size] || SIZE_CLASSES.md;

  let animationClass = 'animate-game-idle';
  let auraClass = config.auraIdle;

  if (state === 'attack') {
    animationClass =
      resolvedDirection === 'left' ? 'animate-game-attack-left' : 'animate-game-attack-right';
    auraClass = config.auraAttack;
  } else if (state === 'hit') {
    animationClass = 'animate-game-hit';
    auraClass = config.auraHit;
  } else if (state === 'cheer') {
    animationClass = 'animate-game-cheer';
    auraClass = config.auraCheer;
  }

  return (
    <div
      className={`relative inline-flex shrink-0 flex-col items-center justify-end select-none ${sizeClass} ${className}`}
      role="img"
      aria-label={label || config.alt}
    >
      <div
        aria-hidden="true"
        className={`pointer-events-none absolute inset-1 rounded-full bg-gradient-to-t blur-xl transition-all duration-300 ${auraClass}`}
      />

      <div className={`relative z-10 flex h-full w-full items-center justify-center ${animationClass}`}>
        {imageFailed ? (
          <FallbackCharacterSvg character={character} />
        ) : (
          <img
            src={config.src}
            alt={label || config.alt}
            onError={() => setImageFailed(true)}
            draggable={false}
            className="h-full w-full object-contain drop-shadow-md"
          />
        )}
      </div>

      <div
        aria-hidden="true"
        className="pointer-events-none -mt-2 h-2.5 w-3/4 rounded-full bg-slate-900/15 blur-[2px]"
      />
    </div>
  );
}

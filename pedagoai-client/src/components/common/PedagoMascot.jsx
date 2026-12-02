import { useId } from 'react';
import { useSelector } from 'react-redux';

const SIZE_MAP = {
  xs: 'h-9 w-9',
  sm: 'h-12 w-12',
  md: 'h-16 w-16',
  lg: 'h-24 w-24',
  xl: 'h-28 w-28',
};

const THEME_PALETTES = {
  default: {
    stops: ['#818CF8', '#6366F1', '#4F46E5'],
    sparkle1: '#FBBF24',
    sparkle2: '#34D399',
    sparkle3: '#F472B6',
    shadow: '#312E81',
    faceBg: '#F8FAFC',
    eyeColor: '#1E1B4B',
    cheekColor: '#FDA4AF',
  },
  classic: {
    stops: ['#475569', '#334155', '#1E293B'],
    sparkle1: '#FCD34D',
    sparkle2: '#93C5FD',
    sparkle3: '#A5B4FC',
    shadow: '#0F172A',
    faceBg: '#F8FAFC',
    eyeColor: '#0F172A',
    cheekColor: '#FCA5A5',
  },
  explorer: {
    stops: ['#FBBF24', '#F59E0B', '#D97706'],
    sparkle1: '#FEF08A',
    sparkle2: '#34D399',
    sparkle3: '#FB7185',
    shadow: '#92400E',
    faceBg: '#FFFBEB',
    eyeColor: '#451A03',
    cheekColor: '#FDA4AF',
  },
  owl: {
    stops: ['#C084FC', '#8B5CF6', '#6D28D9'],
    sparkle1: '#FDE047',
    sparkle2: '#67E8F9',
    sparkle3: '#F9A8D4',
    shadow: '#4C1D95',
    faceBg: '#FAF5FF',
    eyeColor: '#2E1065',
    cheekColor: '#F9A8D4',
  },
  'space-mascot': {
    stops: ['#38BDF8', '#4F46E5', '#1E1B4B'],
    sparkle1: '#FDE047',
    sparkle2: '#22D3EE',
    sparkle3: '#C084FC',
    shadow: '#0F172A',
    faceBg: '#ECFEFF',
    eyeColor: '#0F172A',
    cheekColor: '#93C5FD',
  },
  'forest-scholar': {
    stops: ['#34D399', '#10B981', '#047857'],
    sparkle1: '#FDE68A',
    sparkle2: '#A7F3D0',
    sparkle3: '#FBBF24',
    shadow: '#064E3B',
    faceBg: '#F0FDF4',
    eyeColor: '#064E3B',
    cheekColor: '#FDBA74',
  },
};

export default function PedagoMascot({
  size = 'md',
  mood = 'idle',
  theme,
  accessoryKey,
  frameKey,
  useEquipped = true,
  className = '',
  label = 'PedagoAI Asistanı',
}) {
  const uid = useId().replace(/:/g, '');
  const role = useSelector((state) => state.auth?.role);
  const profile = useSelector((state) => state.gamification?.profile);

  const shouldUseProfile = useEquipped && role === 'Student' && Boolean(profile);
  const resolvedTheme = (theme !== undefined ? theme : shouldUseProfile ? profile?.selectedMascotTheme : 'default') || 'default';
  const resolvedAccessory = accessoryKey !== undefined ? accessoryKey : shouldUseProfile ? profile?.equippedAccessoryKey : null;
  const resolvedFrame = frameKey !== undefined ? frameKey : shouldUseProfile ? profile?.equippedFrameKey : null;

  const palette = THEME_PALETTES[resolvedTheme] || THEME_PALETTES.default;
  const dimension = SIZE_MAP[size] || SIZE_MAP.md;

  const isThinking = mood === 'thinking';
  const isHappy = mood === 'happy';
  const isCelebrating = mood === 'celebrating';
  const isSpace = resolvedTheme === 'space-mascot';
  const isForest = resolvedTheme === 'forest-scholar';
  const isOwl = resolvedTheme === 'owl';
  const isExplorer = resolvedTheme === 'explorer';
  const hasWiseGlasses = resolvedAccessory === 'wise-glasses';
  const hasGoldenFrame = resolvedFrame === 'golden-frame';
  const hasAuroraFrame = resolvedFrame === 'aurora-frame';

  const bubbleGradId = `pedagoBubble-${uid}`;
  const highlightGradId = `pedagoHighlight-${uid}`;
  const visorGradId = `pedagoVisor-${uid}`;
  const goldGradId = `pedagoGold-${uid}`;
  const auroraGradId = `pedagoAurora-${uid}`;

  return (
    <div
      className={`relative inline-flex shrink-0 items-center justify-center ${dimension} ${className}`}
      role="img"
      aria-label={label}
    >
      <svg
        viewBox="0 0 96 96"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="h-full w-full overflow-visible"
      >
        <defs>
          <linearGradient id={bubbleGradId} x1="14" y1="12" x2="80" y2="82" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor={palette.stops[0]} />
            <stop offset="55%" stopColor={palette.stops[1]} />
            <stop offset="100%" stopColor={palette.stops[2]} />
          </linearGradient>
          <linearGradient id={highlightGradId} x1="22" y1="16" x2="54" y2="48" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.45" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>
          <linearGradient id={visorGradId} x1="20" y1="12" x2="76" y2="66" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#E0F2FE" stopOpacity="0.55" />
            <stop offset="50%" stopColor="#38BDF8" stopOpacity="0.12" />
            <stop offset="100%" stopColor="#818CF8" stopOpacity="0.28" />
          </linearGradient>
          <linearGradient id={goldGradId} x1="8" y1="8" x2="88" y2="88" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FDE68A" />
            <stop offset="50%" stopColor="#F59E0B" />
            <stop offset="100%" stopColor="#D97706" />
          </linearGradient>
          <linearGradient id={auroraGradId} x1="6" y1="12" x2="90" y2="84" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#2DD4BF" />
            <stop offset="45%" stopColor="#818CF8" />
            <stop offset="80%" stopColor="#34D399" />
            <stop offset="100%" stopColor="#A78BFA" />
          </linearGradient>
        </defs>

        {hasGoldenFrame && (
          <g>
            <circle
              cx="48"
              cy="47"
              r="41"
              stroke={`url(#${goldGradId})`}
              strokeWidth="3.2"
              strokeDasharray="6 4"
              opacity="0.88"
            />
            <circle
              cx="48"
              cy="47"
              r="37.5"
              stroke="#FEF3C7"
              strokeWidth="1.2"
              opacity="0.7"
            />
          </g>
        )}

        {hasAuroraFrame && (
          <g className="animate-aurora-orbit">
            <circle
              cx="48"
              cy="47"
              r="41.5"
              stroke={`url(#${auroraGradId})`}
              strokeWidth="3.4"
              strokeLinecap="round"
              strokeDasharray="24 10 14 8"
              opacity="0.92"
            />
            <circle cx="88" cy="40" r="2.6" fill="#2DD4BF" />
            <circle cx="10" cy="56" r="2.2" fill="#A78BFA" />
          </g>
        )}

        <g className="animate-mascot-sparkle-1">
          <path
            d="M15 19L17.2 13L19.4 19L25.4 21.2L19.4 23.4L17.2 29.4L15 23.4L9 21.2L15 19Z"
            fill={palette.sparkle1}
          />
        </g>

        <g className="animate-mascot-sparkle-2">
          <path
            d="M78 14L79.6 9.5L81.2 14L85.7 15.6L81.2 17.2L79.6 21.7L78 17.2L73.5 15.6L78 14Z"
            fill={palette.sparkle2}
          />
        </g>

        <g className="animate-mascot-sparkle-3">
          <circle cx="83" cy="68" r="3.2" fill={palette.sparkle3} />
        </g>

        <g className={isCelebrating ? 'animate-mascot-celebrate' : 'animate-mascot-float'}>
          <ellipse cx="48" cy="86" rx="20" ry="4" fill={palette.shadow} fillOpacity="0.14" />

          {isOwl && (
            <g>
              <path d="M29 24L24 13L38 19Z" fill={palette.stops[1]} />
              <path d="M67 24L72 13L58 19Z" fill={palette.stops[1]} />
            </g>
          )}

          {isForest && (
            <g>
              <path
                d="M48 18C47.5 11.5 41.5 7 35 8.5C36.8 14.5 42.2 18.2 48 18Z"
                fill="#34D399"
              />
              <path
                d="M48 18C49.5 10.5 55.8 6.5 62 9C59.8 15 54 18.4 48 18Z"
                fill="#10B981"
              />
              <path d="M48 19V11" stroke="#047857" strokeWidth="1.6" strokeLinecap="round" />
            </g>
          )}

          {isExplorer && (
            <g>
              <path
                d="M48 9L50.4 13.8L55.6 14.5L51.8 18.1L52.8 23.2L48 20.7L43.2 23.2L44.2 18.1L40.4 14.5L45.6 13.8L48 9Z"
                fill="#FEF3C7"
                stroke="#D97706"
                strokeWidth="1.2"
              />
            </g>
          )}

          <path
            d="M22 44C22 27.9837 33.6406 16 48 16C62.3594 16 74 27.9837 74 44C74 60.0163 62.3594 72 48 72C43.1 72 38.5 70.6 34.6 68.1L23.5 72.2C22.2 72.7 21 71.4 21.6 70.1L25.4 61.1C23.2 56.1 22 50.2 22 44Z"
            fill={`url(#${bubbleGradId})`}
          />

          <path
            d="M26 42C26 29.2 35.4 20 47.5 20C55.8 20 62.9 24.4 66.5 31C56.8 26.8 41.2 30.2 30.2 44.5C27.6 47.9 26 45.6 26 42Z"
            fill={`url(#${highlightGradId})`}
          />

          <rect x="29" y="31" width="38" height="27" rx="13.5" fill={palette.faceBg} />

          <circle cx="34.5" cy="49.5" r="3.1" fill={palette.cheekColor} fillOpacity="0.58" />
          <circle cx="61.5" cy="49.5" r="3.1" fill={palette.cheekColor} fillOpacity="0.58" />

          {isCelebrating ? (
            <g>
              <path
                d="M36.8 44.2C38.4 41.2 42.6 41.2 44.2 44.2"
                stroke={palette.eyeColor}
                strokeWidth="2.6"
                strokeLinecap="round"
              />
              <path
                d="M51.8 44.2C53.4 41.2 57.6 41.2 59.2 44.2"
                stroke={palette.eyeColor}
                strokeWidth="2.6"
                strokeLinecap="round"
              />
            </g>
          ) : (
            <g className={isThinking ? 'animate-mascot-glance' : ''}>
              <g className="animate-mascot-blink">
                <circle cx="40.5" cy="43.5" r="3.6" fill={palette.eyeColor} />
                <circle cx="41.8" cy="42.1" r="1.2" fill="#FFFFFF" />
              </g>
              <g className="animate-mascot-blink">
                <circle cx="55.5" cy="43.5" r="3.6" fill={palette.eyeColor} />
                <circle cx="56.8" cy="42.1" r="1.2" fill="#FFFFFF" />
              </g>
            </g>
          )}

          {hasWiseGlasses && (
            <g>
              <circle
                cx="40.5"
                cy="43.5"
                r="6.2"
                fill="#FFFFFF"
                fillOpacity="0.22"
                stroke="#B45309"
                strokeWidth="1.9"
              />
              <circle
                cx="55.5"
                cy="43.5"
                r="6.2"
                fill="#FFFFFF"
                fillOpacity="0.22"
                stroke="#B45309"
                strokeWidth="1.9"
              />
              <path d="M46.7 43.2H49.3" stroke="#B45309" strokeWidth="1.9" strokeLinecap="round" />
              <path d="M31.5 42.5L34.3 43.2" stroke="#B45309" strokeWidth="1.7" strokeLinecap="round" />
              <path d="M61.7 43.2L64.5 42.5" stroke="#B45309" strokeWidth="1.7" strokeLinecap="round" />
              <path d="M37.4 40.3L39.3 39.2" stroke="#FFFFFF" strokeWidth="1.1" strokeLinecap="round" opacity="0.85" />
              <path d="M52.4 40.3L54.3 39.2" stroke="#FFFFFF" strokeWidth="1.1" strokeLinecap="round" opacity="0.85" />
            </g>
          )}

          {isThinking ? (
            <g>
              <circle cx="44" cy="52" r="1.5" fill={palette.stops[1]} />
              <circle cx="48" cy="52" r="1.5" fill={palette.stops[1]} />
              <circle cx="52" cy="52" r="1.5" fill={palette.stops[1]} />
            </g>
          ) : isCelebrating ? (
            <path
              d="M41.5 49.5C43.5 55 52.5 55 54.5 49.5Z"
              fill={palette.eyeColor}
            />
          ) : isHappy ? (
            <path
              d="M42.5 50.5C44.1 54 51.9 54 53.5 50.5"
              stroke={palette.eyeColor}
              strokeWidth="2.4"
              strokeLinecap="round"
            />
          ) : (
            <path
              d="M43.5 51.2C45.3 53.6 50.7 53.6 52.5 51.2"
              stroke={palette.eyeColor}
              strokeWidth="2.2"
              strokeLinecap="round"
            />
          )}

          {isSpace && (
            <g>
              <circle
                cx="48"
                cy="44"
                r="31.5"
                fill={`url(#${visorGradId})`}
                stroke="#BAE6FD"
                strokeWidth="2.1"
              />
              <path
                d="M27 29C32 21 41 17 50 17.5"
                stroke="#FFFFFF"
                strokeWidth="2.2"
                strokeLinecap="round"
                opacity="0.72"
              />
              <ellipse
                cx="48"
                cy="48"
                rx="38"
                ry="11"
                transform="rotate(-16 48 48)"
                stroke="#38BDF8"
                strokeWidth="1.5"
                strokeDasharray="6 5"
                opacity="0.72"
              />
              <circle cx="82" cy="39" r="2.6" fill="#FDE047" />
            </g>
          )}
        </g>
      </svg>
    </div>
  );
}

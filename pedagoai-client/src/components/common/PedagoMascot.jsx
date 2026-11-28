const SIZE_MAP = {
  xs: 'h-9 w-9',
  sm: 'h-12 w-12',
  md: 'h-16 w-16',
  lg: 'h-24 w-24',
};

export default function PedagoMascot({
  size = 'md',
  mood = 'idle',
  className = '',
  label = 'PedagoAI Asistanı',
}) {
  const dimension = SIZE_MAP[size] || SIZE_MAP.md;
  const isThinking = mood === 'thinking';
  const isHappy = mood === 'happy';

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
          <linearGradient id="pedagoBubbleGrad" x1="14" y1="12" x2="80" y2="82" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#818CF8" />
            <stop offset="55%" stopColor="#6366F1" />
            <stop offset="100%" stopColor="#4F46E5" />
          </linearGradient>
          <linearGradient id="pedagoHighlight" x1="22" y1="16" x2="54" y2="48" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#FFFFFF" stopOpacity="0.45" />
            <stop offset="100%" stopColor="#FFFFFF" stopOpacity="0" />
          </linearGradient>
        </defs>

        <g className="animate-mascot-sparkle-1">
          <path
            d="M15 19L17.2 13L19.4 19L25.4 21.2L19.4 23.4L17.2 29.4L15 23.4L9 21.2L15 19Z"
            fill="#FBBF24"
          />
        </g>

        <g className="animate-mascot-sparkle-2">
          <path
            d="M78 14L79.6 9.5L81.2 14L85.7 15.6L81.2 17.2L79.6 21.7L78 17.2L73.5 15.6L78 14Z"
            fill="#34D399"
          />
        </g>

        <g className="animate-mascot-sparkle-3">
          <circle cx="83" cy="68" r="3.2" fill="#F472B6" />
        </g>

        <g className="animate-mascot-float">
          <ellipse cx="48" cy="86" rx="20" ry="4" fill="#312E81" fillOpacity="0.12" />

          <path
            d="M22 44C22 27.9837 33.6406 16 48 16C62.3594 16 74 27.9837 74 44C74 60.0163 62.3594 72 48 72C43.1 72 38.5 70.6 34.6 68.1L23.5 72.2C22.2 72.7 21 71.4 21.6 70.1L25.4 61.1C23.2 56.1 22 50.2 22 44Z"
            fill="url(#pedagoBubbleGrad)"
          />

          <path
            d="M26 42C26 29.2 35.4 20 47.5 20C55.8 20 62.9 24.4 66.5 31C56.8 26.8 41.2 30.2 30.2 44.5C27.6 47.9 26 45.6 26 42Z"
            fill="url(#pedagoHighlight)"
          />

          <rect x="29" y="31" width="38" height="27" rx="13.5" fill="#F8FAFC" />

          <circle cx="34.5" cy="49.5" r="3.1" fill="#FDA4AF" fillOpacity="0.55" />
          <circle cx="61.5" cy="49.5" r="3.1" fill="#FDA4AF" fillOpacity="0.55" />

          <g className={isThinking ? 'animate-mascot-glance' : ''}>
            <g className="animate-mascot-blink">
              <circle cx="40.5" cy="43.5" r="3.6" fill="#1E1B4B" />
              <circle cx="41.8" cy="42.1" r="1.2" fill="#FFFFFF" />
            </g>
            <g className="animate-mascot-blink">
              <circle cx="55.5" cy="43.5" r="3.6" fill="#1E1B4B" />
              <circle cx="56.8" cy="42.1" r="1.2" fill="#FFFFFF" />
            </g>
          </g>

          {isThinking ? (
            <g>
              <circle cx="44" cy="52" r="1.5" fill="#4F46E5" />
              <circle cx="48" cy="52" r="1.5" fill="#4F46E5" />
              <circle cx="52" cy="52" r="1.5" fill="#4F46E5" />
            </g>
          ) : isHappy ? (
            <path
              d="M42.5 50.5C44.1 54 51.9 54 53.5 50.5"
              stroke="#1E1B4B"
              strokeWidth="2.4"
              strokeLinecap="round"
            />
          ) : (
            <path
              d="M43.5 51.2C45.3 53.6 50.7 53.6 52.5 51.2"
              stroke="#1E1B4B"
              strokeWidth="2.2"
              strokeLinecap="round"
            />
          )}
        </g>
      </svg>
    </div>
  );
}

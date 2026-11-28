import { createLightTheme, BrandVariants, Theme } from '@fluentui/react-components'

/**
 * Microsoft Power Apps Maker Portal brand ramp (Plum / Purple / Orchid).
 */
export const powerAppsBrandRamp: BrandVariants = {
  10: '#1D061E',
  20: '#350D37',
  30: '#4B164C',
  40: '#5F1D61',
  50: '#742774',
  60: '#873387',
  70: '#9B409B',
  80: '#A4267C',
  90: '#B54799',
  100: '#C464AE',
  110: '#D281C1',
  120: '#DF9FD3',
  130: '#EBBCE3',
  140: '#F4D8F0',
  150: '#FAF0F8',
  160: '#FDF8FC',
}

export const powerAppsLightTheme: Theme = {
  ...createLightTheme(powerAppsBrandRamp),
  colorBrandBackground: '#742774',
  colorBrandBackgroundHover: '#5F1D61',
  colorBrandBackgroundPressed: '#4B164C',
  colorBrandForeground1: '#742774',
  colorBrandForeground2: '#A4267C',
  colorBrandStroke1: '#742774',
  colorNeutralBackground1: '#FFFFFF',
  colorNeutralBackground2: '#FAF9F8',
  colorNeutralBackground3: '#F5F5F5',
  colorNeutralForeground1: '#242424',
  colorNeutralForeground2: '#616161',
  colorNeutralStroke1: '#E1DFDD',
  colorNeutralStroke2: '#EDEBE9',
}

export const POWER_APPS_COLORS = {
  primary: '#742774',
  primaryHover: '#5F1D61',
  deepPlum: '#4B164C',
  accentMagenta: '#A4267C',
  accentIndigo: '#5B5FC7',
  softLavenderBg: '#F4EBF7',
  tableHeaderBg: '#F7F3FA',
  canvasGradient:
    'linear-gradient(135deg, #F5EEF8 0%, #FAF5FC 38%, #FDF4FA 72%, #F7F2FA 100%)',
  primaryGradient: 'linear-gradient(90deg, #742774 0%, #A4267C 100%)',
  textPrimary: '#242424',
  textSecondary: '#616161',
  border: '#E1DFDD',
}

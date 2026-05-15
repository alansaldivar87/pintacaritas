import type { Config } from 'tailwindcss';

const config: Config = {
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        pinta: {
          50: 'rgb(var(--pinta-50) / <alpha-value>)',
          100: 'rgb(var(--pinta-100) / <alpha-value>)',
          200: 'rgb(var(--pinta-200) / <alpha-value>)',
          500: 'rgb(var(--pinta-500) / <alpha-value>)',
          600: 'rgb(var(--pinta-600) / <alpha-value>)',
          900: 'rgb(var(--pinta-900) / <alpha-value>)',
        },
        fiesta: {
          rojo: 'rgb(var(--fiesta-rojo) / <alpha-value>)',
          naranja: 'rgb(var(--fiesta-naranja) / <alpha-value>)',
          amarillo: 'rgb(var(--fiesta-amarillo) / <alpha-value>)',
          verde: 'rgb(var(--fiesta-verde) / <alpha-value>)',
          azul: 'rgb(var(--fiesta-azul) / <alpha-value>)',
          morado: 'rgb(var(--fiesta-morado) / <alpha-value>)',
          rosa: 'rgb(var(--fiesta-rosa) / <alpha-value>)',
        },
      },
      fontFamily: {
        display: ['"Fredoka"', 'system-ui', 'sans-serif'],
        body: ['"Inter"', 'system-ui', 'sans-serif'],
      },
    },
  },
  plugins: [],
};

export default config;

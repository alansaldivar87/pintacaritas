import { PaletteHero } from './shared/ui/PaletteHero';

export default function App() {
  return (
    <main className="min-h-screen px-6 py-10">
      <div className="mx-auto max-w-4xl">
        <header className="mb-10">
          <h1 className="text-5xl font-bold text-pinta-600">Pintacaritas</h1>
          <p className="mt-2 text-lg text-pinta-900/80">
            Pinturas, eventos, y cotizaciones inteligentes para artistas faciales.
          </p>
        </header>

        <PaletteHero />

        <section className="mt-10 rounded-2xl bg-white p-6 shadow">
          <h2 className="mb-2 text-2xl">Sprint 0 listo</h2>
          <p>
            Backend .NET 9 (SharedKernel + Architecture tests), Postgres + Seq via Docker, CI en GitHub Actions, y este
            frontend Vite + React + Tailwind + TanStack Query. Catálogo llega en Sprint 1.
          </p>
        </section>
      </div>
    </main>
  );
}

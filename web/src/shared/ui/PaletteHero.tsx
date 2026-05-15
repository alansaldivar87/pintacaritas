const colors = [
  { name: 'Rojo',     className: 'bg-fiesta-rojo' },
  { name: 'Naranja',  className: 'bg-fiesta-naranja' },
  { name: 'Amarillo', className: 'bg-fiesta-amarillo' },
  { name: 'Verde',    className: 'bg-fiesta-verde' },
  { name: 'Azul',     className: 'bg-fiesta-azul' },
  { name: 'Morado',   className: 'bg-fiesta-morado' },
  { name: 'Rosa',     className: 'bg-fiesta-rosa' },
] as const;

export function PaletteHero() {
  return (
    <div data-testid="palette-hero" className="grid grid-cols-7 gap-2">
      {colors.map((c) => (
        <div key={c.name} className="flex flex-col items-center">
          <div className={`h-16 w-full rounded-xl ${c.className} shadow-inner`} aria-label={c.name} />
          <span className="mt-1 text-xs font-medium">{c.name}</span>
        </div>
      ))}
    </div>
  );
}

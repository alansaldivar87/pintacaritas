import { render, screen } from '@testing-library/react';
import { describe, it, expect } from 'vitest';
import { PaletteHero } from './PaletteHero';

describe('PaletteHero', () => {
  it('renders all seven fiesta colors', () => {
    render(<PaletteHero />);
    const hero = screen.getByTestId('palette-hero');
    expect(hero.children).toHaveLength(7);
  });

  it('labels each swatch with its color name', () => {
    render(<PaletteHero />);
    ['Rojo', 'Naranja', 'Amarillo', 'Verde', 'Azul', 'Morado', 'Rosa'].forEach((name) => {
      expect(screen.getByLabelText(name)).toBeInTheDocument();
    });
  });
});

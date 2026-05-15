import { test, expect } from '@playwright/test';

test('home page renders Pintacaritas header and palette', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByRole('heading', { name: 'Pintacaritas' })).toBeVisible();
  await expect(page.getByTestId('palette-hero')).toBeVisible();
});

import { expect, test } from '@playwright/test';

test('foundation portal states that business features are inactive', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByRole('heading', { name: 'Dashboard' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Inactive placeholder' })).toBeVisible();
  await expect(page.getByText(/Registration, partner records, repairs, reports, authentication, payments and integrations are not enabled/)).toBeVisible();
  await expect(page.getByText('Separate application · no UNICOMMERCE account, database, order, or inventory connection.')).toBeVisible();
});

test('portal navigation changes placeholder content only', async ({ page }) => {
  await page.goto('/');
  if (await page.getByRole('button', { name: 'Open navigation' }).isVisible()) {
    await page.getByRole('button', { name: 'Open navigation' }).click();
  }
  await page.getByRole('complementary', { name: 'Portal navigation' })
    .getByRole('button', { name: 'Partner management', exact: true }).click();
  await expect(page.locator('main h1')).toHaveText('Partner management');
  await expect(page.getByLabel('Foundation modules').getByText('Not implemented').first()).toBeVisible();
});

import { expect, test } from '@playwright/test';

test.describe('Auth and Route Guards', () => {
  test('guest is redirected to login from protected route', async ({ page }) => {
    await page.goto('/events');

    await expect(page).toHaveURL(/\/login/);
    await expect(page.getByRole('heading', { name: /sign in/i })).toBeVisible();
  });

  test('invalid credentials show error and stop submitting state', async ({ page }) => {
    await page.goto('/login');

    const submitButton = page.getByRole('button', { name: /sign in/i });
    await page.locator('input[formcontrolname="identifier"]').fill('wrong-user@example.com');
    await page.locator('input[formcontrolname="password"]').fill('wrongpass123');
    await submitButton.click();

    await expect(page.getByText(/invalid email or password|login failed/i)).toBeVisible();
    await expect(page).toHaveURL(/\/login/);
    await expect(submitButton).toBeEnabled();
    await expect(submitButton).toHaveText(/sign in/i);
  });
});

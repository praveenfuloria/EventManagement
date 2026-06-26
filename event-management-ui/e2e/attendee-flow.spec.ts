import { expect, test } from '@playwright/test';

function uniqueUser(prefix: string): { username: string; email: string; password: string } {
  const salt = `${Date.now()}${Math.floor(Math.random() * 10_000)}`;
  return {
    username: `${prefix}${salt}`,
    email: `${prefix}${salt}@example.com`,
    password: 'Pass@12345',
  };
}

test.describe('Attendee Duties', () => {
  test('register attendee, see attendee duties, and open bookings', async ({ page }) => {
    const user = uniqueUser('attendee');

    await page.goto('/register');
    await page.locator('input[formcontrolname="username"]').fill(user.username);
    await page.locator('input[formcontrolname="email"]').fill(user.email);
    await page.locator('input[formcontrolname="password"]').fill(user.password);
    await page.locator('select[formcontrolname="role"]').selectOption('Attendee');
    await page.getByRole('button', { name: /create account/i }).click();

    await expect(page).toHaveURL(/\/events/);
    await expect(page.getByRole('heading', { name: /events dashboard/i })).toBeVisible();
    await expect(page.getByRole('heading', { name: /attendee duties/i })).toBeVisible();

    const bookingButton = page.getByRole('button', { name: /^book$/i }).first();
    if (await bookingButton.isVisible().catch(() => false)) {
      await bookingButton.click();
      await expect(page).toHaveURL(/\/(events|bookings)/);
    }

    await page.goto('/bookings');
    await expect(page.getByRole('heading', { name: /my match bookings|my bookings/i })).toBeVisible();

    await page.getByRole('button', { name: /logout/i }).click();
    await expect(page).toHaveURL(/\/login/);
  });
});

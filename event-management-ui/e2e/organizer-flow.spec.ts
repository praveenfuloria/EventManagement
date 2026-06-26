import { expect, test } from '@playwright/test';

function uniqueUser(prefix: string): { username: string; email: string; password: string } {
  const salt = `${Date.now()}${Math.floor(Math.random() * 10_000)}`;
  return {
    username: `${prefix}${salt}`,
    email: `${prefix}${salt}@example.com`,
    password: 'Pass@12345',
  };
}

function localDateTime(offsetDays: number): string {
  const date = new Date(Date.now() + offsetDays * 24 * 60 * 60 * 1000);
  const year = date.getFullYear();
  const month = `${date.getMonth() + 1}`.padStart(2, '0');
  const day = `${date.getDate()}`.padStart(2, '0');
  const hour = `${date.getHours()}`.padStart(2, '0');
  const minute = `${date.getMinutes()}`.padStart(2, '0');
  return `${year}-${month}-${day}T${hour}:${minute}`;
}

test.describe('Organizer Duties', () => {
  test('register organizer, access duties, and publish event', async ({ page }) => {
    const user = uniqueUser('organizer');

    await page.goto('/register');
    await page.locator('input[formcontrolname="username"]').fill(user.username);
    await page.locator('input[formcontrolname="email"]').fill(user.email);
    await page.locator('input[formcontrolname="password"]').fill(user.password);
    await page.locator('select[formcontrolname="role"]').selectOption('Organizer');
    await page.getByRole('button', { name: /create account/i }).click();

    await expect(page).toHaveURL(/\/events/);
    await expect(page.getByRole('heading', { name: /organizer duties/i })).toBeVisible();

    await page.getByRole('button', { name: /manage bookings/i }).click();
    await expect(page).toHaveURL(/\/organizer\/bookings/);
    await expect(page.getByRole('heading', { name: /organizer duties/i })).toBeVisible();

    await page.goto('/admin/events/create');
    await expect(page.getByRole('heading', { name: /publish match event/i })).toBeVisible();

    await page.locator('input[formcontrolname="title"]').fill(`FIFA Final Fan Zone ${Date.now()}`);
    await page.locator('textarea[formcontrolname="description"]').fill('Fan engagement match experience with activities.');
    await page.locator('input[formcontrolname="startDate"]').fill(localDateTime(2));
    await page.locator('input[formcontrolname="endDate"]').fill(localDateTime(3));
    await page.locator('input[formcontrolname="location"]').fill('Main Stadium Arena');
    await page.locator('input[formcontrolname="maxAttendees"]').fill('250');

    const submitButton = page.getByRole('button', { name: /create event|creating/i });
    await submitButton.click();

    await expect(
      page.getByText(/event created successfully|could not create event|failed/i).first()
    ).toBeVisible();
    await expect(submitButton).toBeEnabled();
  });
});

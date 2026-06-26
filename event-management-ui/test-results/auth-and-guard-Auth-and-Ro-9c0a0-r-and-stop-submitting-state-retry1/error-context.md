# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: auth-and-guard.spec.ts >> Auth and Route Guards >> invalid credentials show error and stop submitting state
- Location: e2e\auth-and-guard.spec.ts:11:7

# Error details

```
Error: expect(locator).toBeVisible() failed

Locator: getByText(/invalid email or password|login failed/i)
Expected: visible
Timeout: 10000ms
Error: element(s) not found

Call log:
  - Expect "toBeVisible" with timeout 10000ms
  - waiting for getByText(/invalid email or password|login failed/i)

```

```yaml
- banner:
  - heading "Event Management Cup" [level=1]
  - paragraph: Tournament Control Center • Guest Mode
  - navigation:
    - link "Login":
      - /url: /login
    - link "Register":
      - /url: /register
- main:
  - heading "Sign In" [level=2]
  - text: Username or Email
  - textbox "Username or Email":
    - /placeholder: Enter username or email
    - text: wrong-user@example.com
  - text: Password
  - textbox "Password": wrongpass123
  - button "Signing in..." [disabled]
  - paragraph:
    - text: Need an account?
    - link "Create one":
      - /url: /register
```

# Test source

```ts
  1  | import { expect, test } from '@playwright/test';
  2  | 
  3  | test.describe('Auth and Route Guards', () => {
  4  |   test('guest is redirected to login from protected route', async ({ page }) => {
  5  |     await page.goto('/events');
  6  | 
  7  |     await expect(page).toHaveURL(/\/login/);
  8  |     await expect(page.getByRole('heading', { name: /sign in/i })).toBeVisible();
  9  |   });
  10 | 
  11 |   test('invalid credentials show error and stop submitting state', async ({ page }) => {
  12 |     await page.goto('/login');
  13 | 
  14 |     const submitButton = page.getByRole('button', { name: /sign in/i });
  15 |     await page.locator('input[formcontrolname="identifier"]').fill('wrong-user@example.com');
  16 |     await page.locator('input[formcontrolname="password"]').fill('wrongpass123');
  17 |     await submitButton.click();
  18 | 
> 19 |     await expect(page.getByText(/invalid email or password|login failed/i)).toBeVisible();
     |                                                                             ^ Error: expect(locator).toBeVisible() failed
  20 |     await expect(page).toHaveURL(/\/login/);
  21 |     await expect(submitButton).toBeEnabled();
  22 |     await expect(submitButton).toHaveText(/sign in/i);
  23 |   });
  24 | });
  25 | 
```
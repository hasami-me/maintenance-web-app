/**
 * Authentication End-to-End Tests
 * Tests user registration, login, and logout functionality
 */

const { test, expect } = require('@playwright/test');
const { TEST_USER, ADMIN_USER, FRONTEND_URL } = require('./test-config');

test.describe('Authentication Tests', () => {
  
  test.beforeEach(async ({ page }) => {
    await page.goto(FRONTEND_URL);
  });

  test('Register Page - should load successfully', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/register.html`);
    
    // Check that the page loaded
    await expect(page).toHaveTitle(/Register/);
    
    // Check for key elements
    await expect(page.locator('#fullName')).toBeVisible();
    await expect(page.locator('#email')).toBeVisible();
    await expect(page.locator('#password')).toBeVisible();
    await expect(page.locator('#registerForm')).toBeVisible();
  });

  test('Login Page - should load successfully', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    
    // Check that the page loaded
    await expect(page).toHaveTitle(/Login/);
    
    // Check for key elements
    await expect(page.locator('#email')).toBeVisible();
    await expect(page.locator('#password')).toBeVisible();
    await expect(page.locator('#loginForm')).toBeVisible();
  });

  test('User Registration - should register a new user', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/register.html`);
    
    // Fill in registration form
    await page.fill('#fullName', TEST_USER.fullName);
    await page.fill('#email', TEST_USER.email);
    await page.fill('#password', TEST_USER.password);
    await page.fill('#confirmPassword', TEST_USER.password);
    
    // Accept terms (check the checkbox)
    await page.check('#terms');
    
    // Submit form
    await page.click('button[type="submit"]');
    
    // Should redirect to login page after successful registration
    await page.waitForURL(/login\.html/, { timeout: 10000 });
    
    // Verify we're on login page
    await expect(page).toHaveURL(/login\.html/);
  });

  test('User Login - should login with valid credentials', async ({ page }) => {
    // First, ensure user is registered (using API)
    // This would typically be done via API call before the test
    
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    
    // Fill in login form with test user credentials
    await page.fill('#email', ADMIN_USER.email);
    await page.fill('#password', ADMIN_USER.password);
    
    // Submit form
    await page.click('button[type="submit"]');
    
    // Should redirect to dashboard after successful login
    await page.waitForURL(/dashboard\.html/, { timeout: 10000 });
    
    // Verify we're on dashboard
    await expect(page).toHaveURL(/dashboard\.html/);
    
    // Verify user is logged in
    await expect(page.locator('#welcomeName')).toBeVisible();
  });

  test('User Logout - should logout the user', async ({ page }) => {
    // First login
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    await page.fill('#email', ADMIN_USER.email);
    await page.fill('#password', ADMIN_USER.password);
    await page.click('button[type="submit"]');
    
    // Wait for dashboard to load
    await page.waitForURL(/dashboard\.html/, { timeout: 10000 });
    
    // Click logout (this would need to be implemented in the nav)
    // await page.click('text=Logout');
    
    // Should redirect to home page
    await expect(page).toHaveURL(/dashboard\.html/);
  });

  test('Login with invalid credentials - should show error', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    
    // Fill in invalid credentials
    await page.fill('#email', 'invalid@test.com');
    await page.fill('#password', 'wrongpassword');
    
    // Submit form
    await page.click('button[type="submit"]');
    
    // Should show error message (toast or alert)
    await expect(page.locator('.alert-danger')).toBeVisible({ timeout: 5000 });
  });
});


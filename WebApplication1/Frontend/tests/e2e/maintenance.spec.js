/**
 * Maintenance Request End-to-End Tests
 * Tests creating, viewing, and managing maintenance requests
 */

const { test, expect } = require('@playwright/test');
const { TEST_USER, ADMIN_USER, FRONTEND_URL } = require('./test-config');

test.describe('Maintenance Request Tests', () => {
  
  // Login before each test
  test.beforeEach(async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    await page.fill('#email', ADMIN_USER.email);
    await page.fill('#password', ADMIN_USER.password);
    await page.click('button[type="submit"]');
    await page.waitForURL(/dashboard\.html/, { timeout: 10000 });
  });

  test('Dashboard - should load and display stats', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/dashboard.html`);
    
    // Check for dashboard elements
    await expect(page.locator('#totalRequests')).toBeVisible();
    await expect(page.locator('#pendingRequests')).toBeVisible();
    await expect(page.locator('#inProgressRequests')).toBeVisible();
    await expect(page.locator('#completedRequests')).toBeVisible();
  });

  test('New Request Page - should load successfully', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/new-request.html`);
    
    // Check for key elements
    await expect(page.locator('#title')).toBeVisible();
    await expect(page.locator('#category')).toBeVisible();
    await expect(page.locator('#priority')).toBeVisible();
    await expect(page.locator('#description')).toBeVisible();
    await expect(page.locator('#requestForm')).toBeVisible();
  });

  test('Create Request - should create a new maintenance request', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/new-request.html`);
    
    // Fill in the request form
    await page.fill('#title', 'Test Maintenance Request');
    await page.selectOption('#category', 'Electrical');
    await page.selectOption('#priority', 'High');
    await page.fill('#location', 'Test Room 101');
    await page.fill('#description', 'This is a test maintenance request created by automated tests. The issue is with the electrical outlet.');
    await page.fill('#notes', 'Test notes');
    
    // Submit the form
    await page.click('button[type="submit"]');
    
    // Should redirect to my-requests page
    await page.waitForURL(/my-requests\.html/, { timeout: 10000 });
    
    // Verify we're on my-requests page
    await expect(page).toHaveURL(/my-requests\.html/);
    
    // Should see the new request in the list
    await expect(page.locator('text=Test Maintenance Request')).toBeVisible({ timeout: 5000 });
  });

  test('Create Request - should validate required fields', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/new-request.html`);
    
    // Try to submit without required fields
    await page.click('button[type="submit"]');
    
    // Should show validation error
    await expect(page.locator('.alert-warning')).toBeVisible({ timeout: 5000 });
  });

  test('My Requests Page - should display user requests', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/my-requests.html`);
    
    // Check for table or empty state
    await expect(page.locator('#requestsContainer')).toBeVisible();
  });

  test('My Requests - should filter by status', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/my-requests.html`);
    
    // Wait for requests to load
    await page.waitForSelector('.table', { timeout: 10000 });
    
    // Filter by status
    await page.selectOption('#filterStatus', 'Pending');
    await page.click('button:has-text("Apply Filters")');
    
    // Table should still be visible
    await expect(page.locator('.table')).toBeVisible();
  });

  test('Request Details - should display request details', async ({ page }) => {
    // First create a request
    await page.goto(`${FRONTEND_URL}/pages/new-request.html`);
    await page.fill('#title', 'Details Test Request');
    await page.selectOption('#category', 'Plumbing');
    await page.selectOption('#priority', 'Medium');
    await page.fill('#description', 'This is a test for request details page');
    await page.click('button[type="submit"]');
    await page.waitForURL(/my-requests\.html/, { timeout: 10000 });
    
    // Click on the request to view details
    await page.click('a:has-text("Details Test Request")');
    await page.waitForURL(/request-details\.html/, { timeout: 10000 });
    
    // Check for request details elements
    await expect(page.locator('text=Details Test Request')).toBeVisible();
    await expect(page.locator('#requestContainer')).toBeVisible();
  });
});


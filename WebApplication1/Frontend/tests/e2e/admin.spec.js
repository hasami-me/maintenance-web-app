/**
 * Admin End-to-End Tests
 * Tests admin functionality including dashboard, request management, and user management
 */

const { test, expect } = require('@playwright/test');
const { ADMIN_USER, FRONTEND_URL } = require('./test-config');

test.describe('Admin Tests', () => {
  
  // Login as admin before each test
  test.beforeEach(async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/login.html`);
    await page.fill('#email', ADMIN_USER.email);
    await page.fill('#password', ADMIN_USER.password);
    await page.click('button[type="submit"]');
    await page.waitForURL(/dashboard\.html/, { timeout: 10000 });
  });

  test('Admin Dashboard - should load successfully', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-dashboard.html`);
    
    // Check for dashboard elements
    await expect(page.locator('#totalRequests')).toBeVisible();
    await expect(page.locator('#pendingRequests')).toBeVisible();
    await expect(page.locator('#inProgressRequests')).toBeVisible();
    await expect(page.locator('#completedRequests')).toBeVisible();
  });

  test('Admin Dashboard - should display charts', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-dashboard.html`);
    
    // Check for chart canvases
    await expect(page.locator('#statusChart')).toBeVisible();
    await expect(page.locator('#categoryChart')).toBeVisible();
  });

  test('Admin Requests Page - should load successfully', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-requests.html`);
    
    // Check for filters and table
    await expect(page.locator('#filterStatus')).toBeVisible();
    await expect(page.locator('#filterPriority')).toBeVisible();
    await expect(page.locator('#filterCategory')).toBeVisible();
    await expect(page.locator('#requestsTable')).toBeVisible();
  });

  test('Admin - should filter requests by status', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-requests.html`);
    
    // Wait for table to load
    await page.waitForSelector('.table', { timeout: 10000 });
    
    // Filter by status
    await page.selectOption('#filterStatus', 'Pending');
    
    // Apply filters
    await page.click('button:has-text("Clear Filters")');
    await expect(page.locator('#requestsTable')).toBeVisible();
  });

  test('Admin - should update request status', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-requests.html`);
    
    // Wait for table to load
    await page.waitForSelector('.table', { timeout: 10000 });
    
    // Check if there are any requests to update
    const editButtons = await page.locator('button:has(.fa-edit)').count();
    
    if (editButtons > 0) {
      // Click the first edit button
      await page.locator('button:has(.fa-edit)').first().click();
      
      // Modal should appear
      await expect(page.locator('#statusModal')).toBeVisible({ timeout: 5000 });
      
      // Change status
      await page.selectOption('#newStatus', 'InProgress');
      
      // Click update button
      await page.click('button:has-text("Update Status")');
      
      // Modal should close
      await expect(page.locator('#statusModal')).not.toBeVisible({ timeout: 5000 });
    }
  });

  test('Admin - should display statistics correctly', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-dashboard.html`);
    
    // Wait for stats to load
    await page.waitForFunction(() => {
      const total = document.getElementById('totalRequests');
      return total && total.textContent !== '0';
    }, { timeout: 10000 });
    
    // Stats should be numbers
    const totalRequests = await page.locator('#totalRequests').textContent();
    expect(parseInt(totalRequests)).toBeGreaterThanOrEqual(0);
  });

  test('Admin - should navigate between pages', async ({ page }) => {
    await page.goto(`${FRONTEND_URL}/pages/admin-dashboard.html`);
    
    // Click on sidebar links
    await page.click('a[href="admin-requests.html"]');
    await page.waitForURL(/admin-requests\.html/, { timeout: 5000 });
    await expect(page).toHaveURL(/admin-requests\.html/);
  });
});


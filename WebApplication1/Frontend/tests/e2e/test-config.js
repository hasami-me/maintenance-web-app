/**
 * End-to-End Tests for Maintenance Portal Frontend
 * 
 * These tests can be run using Playwright, Puppeteer, or similar tools.
 * 
 * To run with Playwright:
 * 1. Install Playwright: npm install playwright
 * 2. Run tests: npx playwright test
 */

const { test, expect } = require('@playwright/test');

const API_BASE_URL = 'http://localhost:5000/api';
const FRONTEND_URL = 'http://localhost:8000';

// Test User Data
const TEST_USER = {
  fullName: 'Test User',
  email: 'test' + Date.now() + '@test.com',
  password: 'TestPassword123!'
};

// Admin User Data
const ADMIN_USER = {
  email: 'admin@maintenance.com',
  password: 'Admin@123'
};

module.exports = { TEST_USER, ADMIN_USER, API_BASE_URL, FRONTEND_URL };


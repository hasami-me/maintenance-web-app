// Playwright Configuration
// https://playwright.dev/docs/test-configuration

import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests/e2e',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: 'html',
  
  // Configure projects for different browsers
  projects: [
    {
      name: 'chromium',
      use: { 
        ...devices['Desktop Chrome'],
        baseURL: 'http://localhost:8000',
      },
    },
    {
      name: 'firefox',
      use: { 
        ...devices['Desktop Firefox'],
        baseURL: 'http://localhost:8000',
      },
    },
    {
      name: 'webkit',
      use: { 
        ...devices['Desktop Safari'],
        baseURL: 'http://localhost:8000',
      },
    },
  ],

  // Configure web server
  webServer: {
    command: 'python3 -m http.server 8000',
    url: 'http://localhost:8000',
    reuseExistingServer: !process.env.CI,
    timeout: 120000,
  },

  // Configure timeout
  timeout: 30000,
  
  // Use expect-webdriverio for assertions
  expect: {
    toHaveScreenshot: {
      maxDiffPixels: 100,
    },
  },

  // Configure paths to ignore
  testIgnore: /.*\.spec\.js/,
  
  // Configure snapshot paths
  snapshotDir: './tests/e2e/snapshots',
  
  // Configure output
  outputDir: './test-results/',
});


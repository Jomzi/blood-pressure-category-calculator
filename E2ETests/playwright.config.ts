
import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
    testDir: './tests',

    // Run tests in parallel.
    fullyParallel: true,

    // Prevent accidental test.only usage in GitHub Actions.
    forbidOnly: !!process.env.CI,

    // Retry failed tests in GitHub Actions.
    retries: process.env.CI ? 2 : 0,

    // Use one worker in CI to keep execution predictable.
    workers: process.env.CI ? 1 : undefined,

    // Generate an HTML test report.
    reporter: 'html',

    use: {
        // Capture a trace when a test is retried.
        trace: 'on-first-retry',
    },

    // Configure the browsers used for testing.
    projects: [
        {
            name: 'chromium',
            use: { ...devices['Desktop Chrome'] },
        },
        {
            name: 'firefox',
            use: { ...devices['Desktop Firefox'] },
        },

        // Run WebKit in GitHub Actions, but skip it locally.
        ...(process.env.CI
            ? [{
                name: 'webkit',
                use: { ...devices['Desktop Safari'] },
            }]
            : []),
    ],
});

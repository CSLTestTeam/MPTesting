# Playwright Tests

End-to-end UI tests for the Client Onboarding application.

## First-Time Setup

**Important:** Run all commands from the workspace root directory (not from inside `PlaywrightTests/`).

1. **Build the test project**
   ```bash
   dotnet build PlaywrightTests/PlaywrightTests.csproj
   ```

2. **Install Playwright browsers**
   
   **PowerShell:**
   ```powershell
   .\PlaywrightTests\bin\Debug\net10.0\playwright.ps1 install chromium
   ```
   
   **Git Bash:**
   ```bash
   powershell.exe -File PlaywrightTests/bin/Debug/net10.0/playwright.ps1 install chromium
   ```
   
   **Command Prompt:**
   ```cmd
   powershell.exe -File PlaywrightTests\bin\Debug\net10.0\playwright.ps1 install chromium
   ```

## Running Tests

### Option 1: Visual Studio Test Explorer (Recommended)

1. Open `PlaywrightTests/PlaywrightTests.slnx` in Visual Studio
2. Use Test Explorer as above

### Option 2: Command Line
```bash
# Run all tests
dotnet test PlaywrightTests/PlaywrightTests.csproj

# Run specific test class
dotnet test --filter "FullyQualifiedName~CSL22_ContactDetailsRetryJourney"

# Run specific test method
dotnet test --filter "FullyQualifiedName~ContactDetailsPhoneNumberValidation"
```

## Prerequisites

- Tests run against the QA environment by default: `https://webapp-co-mis-qa-3wrvpyv5fubrq.azurewebsites.net/`
- To run against localhost, create `appsettings.local.json` (see "Running Tests Locally" section below)
- Ensure you have network access to the target environment
- Tests run in non-headless mode (browser window will be visible)

## Running Tests Locally (Against Your Development Environment)

**Note:** Unlike the API E2E tests that use in-memory test servers, Playwright tests require actual running services because they use real browser automation.

To test your changes locally before deploying to QA:

### 1. Update Configuration
1. Create `PlaywrightTests/appsettings.local.json` (this file is gitignored):
```json
{
  "TestSettings": {
    "BaseUrl": "http://localhost:5096"
  }
}
```

2. Create `src/WebClient/Onboarding.Website/appsettings.local.json` (this file is gitignored):
```json
{
  "ApiOptions": {
        "ClientOnboardingApiUrl": "https://localhost:7221"
  }
}
```

**Note:** These files override settings in `appsettings.json` and won't be committed to source control.

### 2. Start Client and API in Visual Studio

1. Open `ClientOnboarding.slnx` in Visual Studio
2. Ensure LocalDB is running (usually starts automatically with Visual Studio)
3. Start the ClientOnboarding API (port 7221) and Client Website (port 5096)

### 3. Run Tests

**Option A: Visual Studio Test Explorer (separate instance):**
1. Open a second instance of Visual Studio
2. Open `PlaywrightTests/PlaywrightTests.slnx`
3. Use Test Explorer to run tests

**Option B: Command Line:**
```bash
dotnet test PlaywrightTests/PlaywrightTests.csproj
```

**Note:** Changes to validation messages in `Onboarding.Common` will be picked up by the ClientOnboarding API automatically.

## Using Environment Variables with DotNetEnv

This project uses the DotNetEnv package to load environment variables from a `.env` file for test user credentials and other settings.

### Setup Instructions

1. **Add DotNetEnv NuGet package**
   ```bash
   dotnet add package DotNetEnv
   ```

2. **Create a `.env` file in the project root**
   Example:
   ```env
   USER1_LOGIN=user1@example.com
   USER1_PASSWORD=pass1
   USER2_LOGIN=user2@example.com
   USER2_PASSWORD=pass2
   ```

3. **Access environment variables in your test code**
   The environment variables are loaded automatically for all tests. Use:
   ```csharp
   using DotNetEnv;
   string login = Env.GetString("USER1_LOGIN");
   string password = Env.GetString("USER1_PASSWORD");
   ```

DotNetEnv is loaded globally in MSTestSettings.cs, so you do not need to call `Env.Load()` in individual test files.

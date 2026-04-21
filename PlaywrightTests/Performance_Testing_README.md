**SETUP**  - VSCode
 Pull the repository and checkout to branch - `feature/performance-testing-1504`

Go to - `https://dotnet.microsoft.com/en-us/download/dotnet/10.0` and download and install the latest version - unless you already have it

In terminal run command `dotnet add package Microsoft.Playwright.MSTest` 

Ensure you have powershell installed.  If not - `https://docs.microsoft.com/powershell/scripting/install/installing-powershell`

 THEN run in command line `pwsh bin/Debug/net10/playwright.ps1 install`

Create a `.env` file in the root directory and copy in the details from the .`env.example`
Fill out the fields with provided login information and save th file.

Finally, in the terminal - run `dotnet build`

All the tests in the folder should be available to run.


Once the project is set up - use the below command to run the Performance tests 10 times and store reports for each run

1..10 | ForEach-Object {
  dotnet test .\PlaywrightTests.csproj `
    --filter "FullyQualifiedName~CSL_Performance_Test_Individual_Client_Journey|FullyQualifiedName~CSL_EntityJourney" `
    --logger "trx;LogFileName=Run_$_.trx" `
    --results-directory ".\TestResults\PerformanceRuns"
}
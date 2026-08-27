$env:ASPNETCORE_ENVIRONMENT='Development'
$env:ASPNETCORE_URLS='http://localhost:5030'
Set-Location 'C:\Users\Lion\Documents\github\insurance_site_Backend'
dotnet run --project 'InsuranceSite.BackEnd/InsuranceSite.BackEnd.csproj' --no-launch-profile *> 'C:\Users\Lion\Documents\github\insurance_site_Backend\backend-run.log'

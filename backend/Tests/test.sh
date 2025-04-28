dotnet test backend.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput="coverage/coverage.xml" /p:ExcludeByFile="**/Migrations/**/*.cs"
dotnet reportgenerator -reports:"**/coverage.xml" -targetdir:"coverage/html" -reporttypes:Html_BlueRed 
# xdg-open coverage/html/index.html

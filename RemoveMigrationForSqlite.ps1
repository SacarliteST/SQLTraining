dotnet ef migrations remove -c SqliteDbContext -s Src/Host/Host.csproj -p Src/Data/Data.csproj

Read-Host -Prompt "Press Enter to exit"

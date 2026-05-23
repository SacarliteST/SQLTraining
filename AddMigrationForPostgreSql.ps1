$MigrationName = Read-Host "Enter Migration name "
dotnet ef migrations add $MigrationName -c PostgreSqlDbContext -s Src/Host/Host.csproj -p Src/Data/Data.csproj -o Core/Migrations/PostgreSql -v -- --CreateMigrationOnly
Read-Host -Prompt "Press Enter to exit"

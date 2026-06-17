@echo off

echo Restoring tools...
dotnet tool restore

if %errorlevel% neq 0 (
    echo Tool restore failed.
    exit /b %errorlevel%
)

echo Running Cake...
dotnet cake
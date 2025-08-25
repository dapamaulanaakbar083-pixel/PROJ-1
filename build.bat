@echo off
echo Building AppFlowy MAUI VB.NET Application...
echo.

cd /d "C:\Users\User\Desktop\A\AppFlowyMAUI"

echo Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo Error: Failed to restore packages
    pause
    exit /b 1
)

echo.
echo Building application...
dotnet build --configuration Debug
if errorlevel 1 (
    echo Error: Build failed
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
echo.
echo To run the application:
echo   dotnet run --framework net8.0-windows10.0.19041.0
echo.
echo Or open the project in Visual Studio 2022 and press F5
echo.

pause
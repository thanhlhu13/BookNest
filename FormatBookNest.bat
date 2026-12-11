
@echo off
title Format BookNest

cd /d "%~dp0"

echo ========================================
echo        FORMATTING BOOKNEST
echo ========================================
echo.

dotnet csharpier format .

echo.
echo ========================================
echo          FORMATTING COMPLETED
echo ========================================
pause

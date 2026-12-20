@echo off
setlocal
chcp 65001 >nul
if "%~1"=="" (
  "%~dp0FTF-ZH.exe" restore
) else (
  "%~dp0FTF-ZH.exe" restore "%~1"
)
set "result=%errorlevel%"
if "%~1"=="" pause
exit /b %result%

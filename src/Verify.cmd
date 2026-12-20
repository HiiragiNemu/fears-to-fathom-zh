@echo off
setlocal
chcp 65001 >nul
if "%~1"=="" (
  "%~dp0FTF-ZH.exe" verify
) else (
  "%~dp0FTF-ZH.exe" verify "%~1"
)
set "result=%errorlevel%"
if "%~1"=="" pause
exit /b %result%

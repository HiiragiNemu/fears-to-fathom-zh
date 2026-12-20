@echo off
setlocal
chcp 65001 >nul
if "%~1"=="" (
  "%~dp0FTF-ZH.exe" install
) else (
  "%~dp0FTF-ZH.exe" install "%~1"
)
set "result=%errorlevel%"
if "%~1"=="" pause
exit /b %result%

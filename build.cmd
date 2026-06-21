@echo off
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-env.ps1" %*
exit /b %ERRORLEVEL%

@echo off
rem Runs Uninstall.ps1 with a double-click, without changing the system execution policy.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Uninstall.ps1"
pause

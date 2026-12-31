@echo off
rem Runs Install.ps1 with a double-click, without changing the system execution policy.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1"
pause

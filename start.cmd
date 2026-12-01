@echo off
rem Spusti aplikaci Uceni (okno se sklada v PowerShellu, Smart App Control ho neblokuje).
rem Pres start.vbs se nespusti zadne okno prikazoveho radku - zustane jen okno aplikace.
start "" /b wscript.exe //nologo "%~dp0start.vbs"
if errorlevel 1 (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File "%~dp0run.ps1"
    if errorlevel 1 pause
)

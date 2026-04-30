@echo off
echo ========================================
echo SQL Server Checker GUI - Compile
echo ========================================
echo.

set EXE_NAME=SQLChecker.exe

REM Check for icon file
set ICON_FILE=SQLServerChecker.ico
set HAS_ICON=0

if exist "%ICON_FILE%" (
    set HAS_ICON=1
    echo Icon file found: %ICON_FILE%
) else (
    echo No icon file found
    echo To add an icon:
    echo 1. Open icon-generator.html in a browser
    echo 2. Download the PNG icons
    echo 3. Convert to .ico at https://convertio.co/png-ico/
    echo 4. Save as SQLServerChecker.ico in this folder
    echo 5. Run this script again
    echo.
)

REM Find C# compiler
set CSC_PATH=
if exist "%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" (
    set CSC_PATH=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
    goto :COMPILE
)

if exist "%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe" (
    set CSC_PATH=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe
    goto :COMPILE
)

echo ERROR: C# Compiler not found
pause
exit /b 1

:COMPILE
echo Found compiler: %CSC_PATH%
echo.

if %HAS_ICON%==1 (
    echo Compiling GUI with icon...
) else (
    echo Compiling GUI without icon...
)
echo.

REM Build compile command with or without icon
if %HAS_ICON%==1 (
    "%CSC_PATH%" /target:winexe /out:%EXE_NAME% SQLCheckerGUI.cs /reference:System.Management.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /win32icon:%ICON_FILE%
) else (
    "%CSC_PATH%" /target:winexe /out:%EXE_NAME% SQLCheckerGUI.cs /reference:System.Management.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll
)

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo SUCCESS!
    echo ========================================
    echo.
    
    if %HAS_ICON%==1 (
        echo GUI executable created with custom icon
    ) else (
        echo GUI executable created (no custom icon)
    )
    
    echo.
    echo File: %EXE_NAME%
    echo.
    
    set /p RUN="Run the GUI checker now? (Y/N): "
    if /i "%RUN%"=="Y" (
        start %EXE_NAME%
    )
) else (
    echo.
    echo ERROR: Compilation failed
    echo.
)

pause

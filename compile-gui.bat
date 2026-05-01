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
    echo Building without icon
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

REM Build compile command with or without icon
if %HAS_ICON%==1 (
    "%CSC_PATH%" ^
        /target:winexe ^
        /out:%EXE_NAME% ^
        *.cs ^
        /reference:System.Management.dll ^
        /reference:System.Drawing.dll ^
        /reference:System.Windows.Forms.dll ^
        /win32icon:%ICON_FILE%
) else (
    "%CSC_PATH%" ^
        /target:winexe ^
        /out:%EXE_NAME% ^
        *.cs ^
        /reference:System.Management.dll ^
        /reference:System.Drawing.dll ^
        /reference:System.Windows.Forms.dll
)

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo SUCCESS!
    echo ========================================
    echo.
    echo File created: %EXE_NAME%
    echo.
    set /p RUN="Run the GUI checker now? (Y/N): "
    if /i "%RUN%"=="Y" (
        start %EXE_NAME%
    )
) else (
    echo.
    echo ERROR: Compilation failed
)

pause

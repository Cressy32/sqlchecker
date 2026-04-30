# SQL Server Requirements Checker GUI - Compile with Icon

Write-Host "========================================"
Write-Host "SQL Server Checker GUI - Compilation"
Write-Host "========================================"
Write-Host ""

# Output filename
$exeName = "SQLChecker.exe"

# Check if icon file exists
$iconFile = "SQLServerChecker.ico"
$hasIcon = Test-Path $iconFile

if ($hasIcon) {
    Write-Host "Icon file found: $iconFile" -ForegroundColor Green
} else {
    Write-Host "No icon file found" -ForegroundColor Yellow
    Write-Host "To add an icon:"
    Write-Host "1. Open icon-generator.html in a browser"
    Write-Host "2. Download the PNG icons"
    Write-Host "3. Convert to .ico at https://convertio.co/png-ico/"
    Write-Host "4. Save as SQLServerChecker.ico in this folder"
    Write-Host "5. Run this script again"
    Write-Host ""
}

# Find compiler
$cscPath = $null
$paths = @(
    "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "$env:SystemRoot\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)

foreach ($path in $paths) {
    if (Test-Path $path) {
        $cscPath = $path
        break
    }
}

if ($null -eq $cscPath) {
    Write-Host "ERROR: C# Compiler not found" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Found compiler: $cscPath" -ForegroundColor Green
Write-Host ""

# Build compilation arguments
$compileArgs = @(
    "/target:winexe"
    "/out:$exeName"
    "SQLCheckerGUI.cs"
    "/reference:System.Management.dll"
    "/reference:System.Drawing.dll"
    "/reference:System.Windows.Forms.dll"
)

# Add icon if available
if ($hasIcon) {
    $compileArgs += "/win32icon:$iconFile"
    Write-Host "Compiling GUI with icon..." -ForegroundColor Yellow
} else {
    Write-Host "Compiling GUI without icon..." -ForegroundColor Yellow
}

Write-Host ""

# Compile
try {
    $process = Start-Process -FilePath $cscPath -ArgumentList $compileArgs -NoNewWindow -Wait -PassThru
    
    if ($process.ExitCode -eq 0 -and (Test-Path $exeName)) {
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "SUCCESS!" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Green
        Write-Host ""
        
        if ($hasIcon) {
            Write-Host "GUI executable created with custom icon" -ForegroundColor Green
        } else {
            Write-Host "GUI executable created (no custom icon)" -ForegroundColor Green
        }
        
        Write-Host ""
        Write-Host "File: $exeName"
        
        $fileInfo = Get-Item $exeName
        $sizeKB = [math]::Round($fileInfo.Length / 1KB, 2)
        Write-Host "Size: $sizeKB KB"
        Write-Host ""
        
        $response = Read-Host "Run the GUI checker now? (Y/N)"
        if ($response -eq "Y" -or $response -eq "y") {
            Write-Host ""
            
            # Check if running as admin
            $currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
            $isAdmin = $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
            
            if (-not $isAdmin) {
                Write-Host "WARNING: Not running as Administrator" -ForegroundColor Yellow
                Write-Host "Some checks may not work properly" -ForegroundColor Yellow
                Write-Host ""
                
                $response = Read-Host "Restart as Administrator? (Y/N)"
                if ($response -eq "Y" -or $response -eq "y") {
                    Start-Process -FilePath ".\$exeName" -Verb RunAs
                    exit 0
                }
            }
            
            Start-Process -FilePath ".\$exeName"
        }
        
    } else {
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Red
        Write-Host "ERROR: Compilation failed" -ForegroundColor Red
        Write-Host "========================================" -ForegroundColor Red
        Write-Host ""
        Write-Host "Exit code: $($process.ExitCode)"
    }
} catch {
    Write-Host ""
    Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Read-Host "Press Enter to exit"

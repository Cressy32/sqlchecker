SQL Server 2019 Requirements Checker (WinForms GUI)
A small Windows Forms GUI tool that checks whether a machine meets key prerequisites for installing/running SQL Server 2019.
This repository contains source code + build script + assets. It is intended for internal use.

WHAT IT DOES
Runs a set of system checks and displays results in an installer-style window with:

Microsoft-blue gradient header
Clear overall status: SYSTEM READY / REQUIREMENTS NOT MET
Results shown in a scrollable list
“Check Again” and “Close” actions


CHECKS INCLUDED

Operating System (Windows 10/11, 64-bit)
Processor (Intel/AMD, minimum clock requirement)
Memory (RAM)
Disk Space (system drive)
.NET Framework (4.6.2+)
Disk Sector Size (STRICT) – most important check
Pending Reboots


RUNS AS ADMINISTRATOR (REQUIRED)
This tool requires Administrator by design because the Disk Sector Size check relies on:
fsutil fsinfo sectorinfo C:
On many environments this returns the correct sector values only when elevated.
UAC elevation is enforced via app.manifest.

BUILD / COMPILE
Using the batch file:
From the repo folder, run:
compile-gui.bat
This will:

Compile all *.cs files
Embed the icon if SQLServerChecker.ico exists
Embed app.manifest so the EXE always requests admin

Output:

SQLChecker.exe

ICON NOTE:
Windows Explorer sometimes caches icons. If it looks wrong:

delete the old EXE
rebuild
restart “Windows Explorer” from Task Manager


RUN
Run the EXE normally:

Double-click SQLChecker.exe
Accept the UAC prompt


DISK SECTOR SIZE CHECK (STRICT)
The sector-size check is strict:

FAIL if any relevant sector size is > 4096
FAIL if values cannot be obtained / parsed
Uses fsutil fsinfo sectorinfo when running normally

TESTING A FAIL (EMULATE 8192 SECTOR SIZE)
To simulate a machine that fails sector size, place this file next to the EXE:
sectorinfo_fail_8192.txt
Example contents:
LogicalBytesPerSector : 8192
PhysicalBytesPerSectorForAtomicity : 8192
PhysicalBytesPerSectorForPerformance : 8192
FileSystemEffectivePhysicalBytesPerSectorForAtomicity : 8192
FileSystemEffectivePhysicalBytesPerSectorForPerformance : 8192
If the file exists beside SQLChecker.exe, the tool will use it as a test override and the Disk Sector Size check should fail.
Optional override via environment variable:
set SQLCHECKER_SECTORINFO_PATH=C:\path\to\sectorinfo_fail_8192.txt
SQLChecker.exe
To go back to normal behaviour:
set SQLCHECKER_SECTORINFO_PATH=
SQLChecker.exe

INTERNAL “PROFESSIONAL” SIGNING (FREE)
WHY IT SHOWS “PUBLISHER: UNKNOWN”
UAC shows “Unknown publisher” when the EXE is unsigned or signed by a certificate the machine doesn’t trust.
For internal-only distribution, the free approach is:

Create an internal/self-signed code-signing certificate
Sign SQLChecker.exe
Deploy the public cert to internal machines as trusted (Root + Trusted Publishers)

SIGN USING POWERSHELL (NO SIGNTOOL REQUIRED)
List code signing certificates:
Get-ChildItem Cert:\CurrentUser\My |
Where-Object { $_.EnhancedKeyUsageList.FriendlyName -contains "Code Signing" } |
Select Subject, Thumbprint, NotAfter
Sign the EXE using a thumbprint:
$cert = Get-ChildItem Cert:\CurrentUser\My<THUMBPRINT>
Set-AuthenticodeSignature -FilePath ".\SQLChecker.exe" -Certificate $cert
Get-AuthenticodeSignature ".\SQLChecker.exe" | Format-List
TRUST THE CERTIFICATE (REMOVES “UNKNOWN PUBLISHER” ON THAT MACHINE)
Export the public cert:
Export-Certificate -Cert $cert -FilePath ".\SQLCheckerSigning.cer"
Then run PowerShell as Administrator and trust it in Local Machine stores:
certutil -addstore -f "Root" ".\SQLCheckerSigning.cer"
certutil -addstore -f "TrustedPublisher" ".\SQLCheckerSigning.cer"
For enterprise rollout, deploy the .cer via GPO/Intune to those stores.

REPO HYGIENE
Recommended:
Commit:

*.cs sources
compile-gui.bat
app.manifest
SQLServerChecker.ico
README.md
test fixtures (optional)

Do NOT commit:

SQLChecker.exe (build output)
*.pfx (private key / signing secret)
build folders (bin/, obj/)

A .gitignore is included to prevent common mistakes.

TROUBLESHOOTING
Disk Sector Size fails:

Confirm you accepted UAC (must run elevated)
Test manually:
fsutil fsinfo sectorinfo C:

Icon missing / wrong:

Delete old SQLChecker.exe, rebuild, restart Windows Explorer

Signed but still “Unknown publisher”:

The EXE may be signed, but the certificate isn’t trusted on that machine
Install the .cer into Trusted Root + Trusted Publishers (Local Machine)


FILES YOU SHOULD EXPECT IN THE REPO

SQLCheckerGUI.cs (UI)
Program.cs (entry point)
CheckResult.cs, ISystemCheck.cs, SystemUtils.cs
*Check.cs (individual checks)
compile-gui.bat (build script)
app.manifest (forces admin)
SQLServerChecker.ico (icon)
sectorinfo_fail_8192.txt (optional test fixture)
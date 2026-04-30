# SQL Server 2019 Requirements Checker - GUI Version

This is a Windows Forms (GUI) version of the SQL Server requirements checker that looks like a professional installer window.

## Features

- **Modern Windows Interface** - Looks like a professional installer
- **Blue gradient header** - Microsoft-style design
- **Progress bar** - Shows progress as checks run
- **Color-coded results** - Green checkmarks for pass, red X for fail
- **Scrollable results panel** - Easy to read all checks
- **Summary panel** - Shows overall pass/fail status
- **Re-check capability** - Run checks multiple times

## How to Compile

### Option 1: Using PowerShell (Recommended)
```powershell
.\compile-gui.ps1
```

### Option 2: Using Batch File
```batch
compile-gui.bat
```

**Both scripts automatically detect and include SQLServerChecker.ico if present!**

### Option 3: Manual Compilation

Without icon:
```bash
csc.exe /target:winexe /out:SQLServerCheckerGUI.exe SQLServerRequirementsCheckerGUI.cs /reference:System.Management.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll
```

With icon:
```bash
csc.exe /target:winexe /out:SQLServerCheckerGUI.exe SQLServerRequirementsCheckerGUI.cs /reference:System.Management.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /win32icon:SQLServerChecker.ico
```

## Key Differences from Console Version

1. **Target Type**: `/target:winexe` instead of `/target:exe`
   - `winexe` = Windows GUI application (no console window)
   - `exe` = Console application (command prompt window)

2. **Additional References**:
   - `System.Drawing.dll` - For colors, fonts, graphics
   - `System.Windows.Forms.dll` - For the GUI components

3. **Asynchronous Checks**: Uses `async/await` to keep UI responsive during checks

## Design Elements

### Header
- Gradient background (Microsoft blue: #0078D4)
- Large title: "SQL Server 2019"
- Subtitle: "System Requirements Checker"

### Results Panel
- Each check shown as a card with:
  - Green ✓ or Red ✗ icon
  - Check name in bold
  - Details in gray text
- Summary panel at bottom showing overall pass/fail

### Buttons
- **Start Check** - Blue button to begin verification
- **Close** - Gray button to exit

## Distribution

The compiled `SQLServerCheckerGUI.exe` can be distributed as a standalone file:
- No installation required
- Just double-click to run
- Requires .NET Framework 4.6.2+ (already on most Windows 10/11 systems)
- Run as Administrator for full checks (sector size, pending reboots)

## What It Checks

Same 7 checks as console version:
1. Operating System (Windows 10/11, Server 2016+)
2. Processor (Intel/AMD, 1.4 GHz+)
3. Memory (1 GB minimum, 4 GB recommended)
4. Disk Space (6 GB free)
5. .NET Framework (4.6.2+)
6. Disk Sector Size (≤ 4096 bytes)
7. Pending Reboots

## Technical Details

### Main Components

**Form (MainForm)**
- Size: 700x600 pixels
- Fixed size (not resizable)
- Centered on screen

**Panels**
- Header panel: 700x80, blue gradient
- Content panel: 700x420, white background
- Results panel: 640x310, scrollable, light gray background

**Controls**
- ProgressBar: Shows check progress (0-7)
- Labels: For titles and status
- Buttons: Start check, Close
- Panels: Container for results

### Threading

The GUI uses `async/await` to run checks on a background thread:
```csharp
private async void CheckButton_Click(object sender, EventArgs e)
{
    await Task.Run(() => RunAllChecks());
}
```

This prevents the UI from freezing while checks run.

### Cross-Thread UI Updates

Since checks run on a background thread, we use `Invoke` to update UI elements:
```csharp
if (statusLabel.InvokeRequired)
{
    statusLabel.Invoke(new Action(() => statusLabel.Text = message));
}
```

## Comparison: Console vs GUI

| Feature | Console | GUI |
|---------|---------|-----|
| Window Type | Command prompt | Windows Form |
| User Interaction | Press key to start | Click button |
| Results Display | Text with colors | Cards with icons |
| Progress Indicator | Text messages | Progress bar |
| File Size | ~15 KB | ~20 KB |
| Use Case | Automation, scripts | End users |

## When to Use Each Version

**Use Console Version:**
- Running from scripts
- Automation/deployment tools
- Server environments (no GUI)
- Quick command-line checks

**Use GUI Version:**
- End user computers
- Desktop environments
- Better visual presentation
- Users unfamiliar with command line

## Adding an Icon

The compilation scripts automatically detect and use `SQLServerChecker.ico` if it exists in the same folder.

**To create the icon:**

1. Open `icon-generator.html` in a web browser
2. Click "Download 256x256 PNG"
3. Go to https://convertio.co/png-ico/ (or any PNG to ICO converter)
4. Upload the PNG file
5. Select these sizes to include: 256, 128, 64, 48, 32, 16
6. Download the .ico file
7. Save it as `SQLServerChecker.ico` in the same folder as the source files
8. Run `compile-gui.ps1` again

The script will automatically detect the icon and include it in the compilation!

## Troubleshooting

**"System.Windows.Forms not found"**
- Ensure you're referencing the DLL: `/reference:System.Windows.Forms.dll`
- It's included with .NET Framework

**GUI doesn't appear**
- Make sure you used `/target:winexe` not `/target:exe`
- Check you didn't get compilation errors

**"Access Denied" on some checks**
- Right-click → Run as Administrator
- Some checks need elevated privileges

## Future Enhancements

Potential improvements:
- Save report to file (HTML, PDF)
- Export results to clipboard
- Detailed view button for each check
- System specifications summary
- Compare against different SQL Server versions
- Automatic fixes for some issues (e.g., trigger Windows Update)

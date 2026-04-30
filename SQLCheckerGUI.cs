using System;
using System.Drawing;
using System.Windows.Forms;
using System.Management;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SQLServerRequirementsChecker
{
    public class MainForm : Form
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Panel contentPanel;
        
        // Loading screen controls
        private Panel loadingPanel;
        private ProgressBar progressBar;
        private Label checkingLabel;
        
        // Results screen controls
        private Panel resultsPanel;
        private Label resultTitleLabel;
        private Label resultSummaryLabel;
        private Panel detailsPanel;
        private Button closeButton;
        private Button recheckButton;
        
        private int passCount = 0;
        private int failCount = 0;
        private int totalChecks = 7;
        private List<CheckResult> checkResults = new List<CheckResult>();

        public MainForm()
        {
            InitializeComponents();
            // Start checking immediately when form loads
            this.Load += async (s, e) => await StartChecking();
        }

        private void InitializeComponents()
        {
            // Form settings
            this.Text = "SQL Server 2019 Requirements Checker";
            this.ClientSize = new Size(720, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Header Panel
            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 80;
            headerPanel.BackColor = Color.FromArgb(0, 120, 212);
            headerPanel.Paint += HeaderPanel_Paint;
            this.Controls.Add(headerPanel);

            titleLabel = new Label();
            titleLabel.Text = "SQL Server 2019";
            titleLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 15);
            headerPanel.Controls.Add(titleLabel);

            subtitleLabel = new Label();
            subtitleLabel.Text = "System Requirements Checker";
            subtitleLabel.Font = new Font("Segoe UI", 10);
            subtitleLabel.ForeColor = Color.White;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(20, 48);
            headerPanel.Controls.Add(subtitleLabel);

            // Content Panel (contains both loading and results screens)
            contentPanel = new Panel();
            contentPanel.Location = new Point(0, 80);
            contentPanel.Size = new Size(720, 570);
            contentPanel.BackColor = Color.White;
            this.Controls.Add(contentPanel);

            CreateLoadingScreen();
            CreateResultsScreen();
            
            // Show loading screen initially
            ShowLoadingScreen();
        }

        private void CreateLoadingScreen()
        {
            loadingPanel = new Panel();
            loadingPanel.Location = new Point(0, 0);
            loadingPanel.Size = new Size(720, 570);
            loadingPanel.BackColor = Color.White;
            contentPanel.Controls.Add(loadingPanel);

            // Centered loading content
            int centerX = 350;
            int centerY = 180;

            // Animated checking icon (we'll use a label)
            Label iconLabel = new Label();
            iconLabel.Text = "⟳";
            iconLabel.Font = new Font("Segoe UI", 48, FontStyle.Bold);
            iconLabel.ForeColor = Color.FromArgb(0, 120, 212);
            iconLabel.AutoSize = true;
            iconLabel.Location = new Point(centerX - 30, centerY - 80);
            loadingPanel.Controls.Add(iconLabel);

            Label checkingTitle = new Label();
            checkingTitle.Text = "Checking System Requirements";
            checkingTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            checkingTitle.ForeColor = Color.FromArgb(50, 50, 50);
            checkingTitle.AutoSize = true;
            checkingTitle.Location = new Point(centerX - 180, centerY);
            loadingPanel.Controls.Add(checkingTitle);

            checkingLabel = new Label();
            checkingLabel.Text = "Starting checks...";
            checkingLabel.Font = new Font("Segoe UI", 11);
            checkingLabel.ForeColor = Color.FromArgb(100, 100, 100);
            checkingLabel.AutoSize = true;
            checkingLabel.Location = new Point(centerX - 80, centerY + 40);
            loadingPanel.Controls.Add(checkingLabel);

            progressBar = new ProgressBar();
            progressBar.Location = new Point(centerX - 200, centerY + 80);
            progressBar.Size = new Size(400, 25);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Maximum = totalChecks;
            progressBar.Value = 0;
            loadingPanel.Controls.Add(progressBar);

            Label progressLabel = new Label();
            progressLabel.Name = "progressLabel";
            progressLabel.Text = "0 of " + totalChecks + " checks complete";
            progressLabel.Font = new Font("Segoe UI", 9);
            progressLabel.ForeColor = Color.FromArgb(120, 120, 120);
            progressLabel.AutoSize = true;
            progressLabel.Location = new Point(centerX - 80, centerY + 115);
            loadingPanel.Controls.Add(progressLabel);
        }

        private void CreateResultsScreen()
        {
            resultsPanel = new Panel();
            resultsPanel.Location = new Point(0, 0);
            resultsPanel.Size = new Size(720, 570);
            resultsPanel.BackColor = Color.White;
            resultsPanel.Visible = false;
            contentPanel.Controls.Add(resultsPanel);

            // Big result icon and title at top
            resultTitleLabel = new Label();
            resultTitleLabel.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            resultTitleLabel.AutoSize = false;
            resultTitleLabel.Size = new Size(660, 70);
            resultTitleLabel.Location = new Point(20, 15);
            resultTitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            resultsPanel.Controls.Add(resultTitleLabel);

            resultSummaryLabel = new Label();
            resultSummaryLabel.Font = new Font("Segoe UI", 11);
            resultSummaryLabel.AutoSize = false;
            resultSummaryLabel.Size = new Size(660, 25);
            resultSummaryLabel.Location = new Point(20, 85);
            resultSummaryLabel.TextAlign = ContentAlignment.TopCenter;
            resultsPanel.Controls.Add(resultSummaryLabel);

            // Details panel (now bigger, no scrolling needed for 7 items)
            detailsPanel = new Panel();
            detailsPanel.Location = new Point(20, 120);
            detailsPanel.Size = new Size(660, 390);
            detailsPanel.BackColor = Color.FromArgb(250, 250, 250);
            detailsPanel.BorderStyle = BorderStyle.FixedSingle;
            detailsPanel.AutoScroll = false;
            resultsPanel.Controls.Add(detailsPanel);

            // Buttons at bottom (720px client width - need margins)
            recheckButton = new Button();
            recheckButton.Location = new Point(465, 520);
            recheckButton.Size = new Size(115, 38);
            recheckButton.Text = "Check Again";
            recheckButton.Font = new Font("Segoe UI", 10);
            recheckButton.BackColor = Color.FromArgb(0, 120, 212);
            recheckButton.ForeColor = Color.White;
            recheckButton.FlatStyle = FlatStyle.Flat;
            recheckButton.FlatAppearance.BorderSize = 0;
            recheckButton.Cursor = Cursors.Hand;
            recheckButton.Click += async (s, e) => await StartChecking();
            resultsPanel.Controls.Add(recheckButton);

            closeButton = new Button();
            closeButton.Location = new Point(590, 520);
            closeButton.Size = new Size(110, 38);
            closeButton.Text = "Close";
            closeButton.Font = new Font("Segoe UI", 10);
            closeButton.BackColor = Color.FromArgb(220, 220, 220);
            closeButton.ForeColor = Color.Black;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderSize = 1;
            closeButton.FlatAppearance.BorderColor = Color.FromArgb(180, 180, 180);
            closeButton.Cursor = Cursors.Hand;
            closeButton.Click += (s, e) => this.Close();
            resultsPanel.Controls.Add(closeButton);
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            using (System.Drawing.Drawing2D.LinearGradientBrush brush = 
                new System.Drawing.Drawing2D.LinearGradientBrush(
                    headerPanel.ClientRectangle,
                    Color.FromArgb(0, 120, 212),
                    Color.FromArgb(0, 90, 158),
                    90f))
            {
                e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
            }
        }

        private void ShowLoadingScreen()
        {
            loadingPanel.Visible = true;
            resultsPanel.Visible = false;
        }

        private void ShowResultsScreen()
        {
            loadingPanel.Visible = false;
            resultsPanel.Visible = true;
        }

        private async Task StartChecking()
        {
            ShowLoadingScreen();
            checkResults.Clear();
            passCount = 0;
            failCount = 0;
            progressBar.Value = 0;

            await Task.Run(() => RunAllChecks());
            
            DisplayResults();
            ShowResultsScreen();
        }

        private void RunAllChecks()
        {
            UpdateCheckingStatus("Checking Operating System...", 1);
            bool osResult = CheckOperatingSystem();
            checkResults.Add(new CheckResult("Operating System", osResult, GetOSDetails()));

            UpdateCheckingStatus("Checking Processor...", 2);
            bool cpuResult = CheckProcessor();
            checkResults.Add(new CheckResult("Processor", cpuResult, GetProcessorDetails()));

            UpdateCheckingStatus("Checking Memory...", 3);
            bool ramResult = CheckMemory();
            checkResults.Add(new CheckResult("Memory (RAM)", ramResult, GetMemoryDetails()));

            UpdateCheckingStatus("Checking Disk Space...", 4);
            bool diskResult = CheckDiskSpace();
            checkResults.Add(new CheckResult("Disk Space", diskResult, GetDiskDetails()));

            UpdateCheckingStatus("Checking .NET Framework...", 5);
            bool netResult = CheckDotNetFramework();
            checkResults.Add(new CheckResult(".NET Framework", netResult, GetDotNetDetails()));

            UpdateCheckingStatus("Checking Disk Sector Size...", 6);
            bool sectorResult = CheckDiskSectorSize();
            checkResults.Add(new CheckResult("Disk Sector Size", sectorResult, GetSectorDetails()));

            UpdateCheckingStatus("Checking for Pending Reboots...", 7);
            bool rebootResult = CheckPendingReboot();
            checkResults.Add(new CheckResult("Pending Reboots", rebootResult, GetRebootDetails()));

            // Small delay so user can see completion
            System.Threading.Thread.Sleep(500);
        }

        private void UpdateCheckingStatus(string message, int progress)
        {
            if (checkingLabel.InvokeRequired)
            {
                checkingLabel.Invoke(new Action(() => {
                    checkingLabel.Text = message;
                    progressBar.Value = progress;
                    
                    Label progressLabel = loadingPanel.Controls["progressLabel"] as Label;
                    if (progressLabel != null)
                    {
                        progressLabel.Text = progress + " of " + totalChecks + " checks complete";
                    }
                }));
            }
        }

        private void DisplayResults()
        {
            // Count results
            foreach (var result in checkResults)
            {
                if (result.Passed) passCount++;
                else failCount++;
            }

            bool allPassed = failCount == 0;

            // Set big result title
            if (allPassed)
            {
                resultTitleLabel.Text = "✓ SYSTEM READY";
                resultTitleLabel.ForeColor = Color.FromArgb(16, 124, 16);
                resultTitleLabel.BackColor = Color.FromArgb(230, 255, 230);
                resultSummaryLabel.Text = "This system meets all SQL Server 2019 requirements";
                resultSummaryLabel.ForeColor = Color.FromArgb(16, 124, 16);
            }
            else
            {
                resultTitleLabel.Text = "✗ REQUIREMENTS NOT MET";
                resultTitleLabel.ForeColor = Color.FromArgb(196, 43, 28);
                resultTitleLabel.BackColor = Color.FromArgb(255, 230, 230);
                resultSummaryLabel.Text = failCount + " requirement(s) failed - see details below";
                resultSummaryLabel.ForeColor = Color.FromArgb(196, 43, 28);
            }

            // Clear and populate details
            detailsPanel.Controls.Clear();
            
            int yPos = 10;
            
            // Show failed items first
            foreach (var result in checkResults)
            {
                if (!result.Passed)
                {
                    AddResultItem(result, ref yPos, true);
                }
            }
            
            // Then show passed items
            foreach (var result in checkResults)
            {
                if (result.Passed)
                {
                    AddResultItem(result, ref yPos, false);
                }
            }
        }

        private void AddResultItem(CheckResult result, ref int yPos, bool isFailed)
        {
            Panel itemPanel = new Panel();
            itemPanel.Location = new Point(5, yPos);
            itemPanel.Size = new Size(630, 48);
            itemPanel.BackColor = isFailed ? Color.FromArgb(255, 245, 245) : Color.White;

            // Icon
            Label icon = new Label();
            icon.Text = result.Passed ? "✓" : "✗";
            icon.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            icon.ForeColor = result.Passed ? Color.FromArgb(16, 124, 16) : Color.FromArgb(196, 43, 28);
            icon.Size = new Size(35, 35);
            icon.Location = new Point(8, 6);
            icon.TextAlign = ContentAlignment.MiddleCenter;
            itemPanel.Controls.Add(icon);

            // Check name
            Label name = new Label();
            name.Text = result.CheckName;
            name.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            name.ForeColor = Color.FromArgb(40, 40, 40);
            name.AutoSize = false;
            name.Size = new Size(570, 20);
            name.Location = new Point(50, 6);
            itemPanel.Controls.Add(name);

            // Details
            Label details = new Label();
            details.Text = result.Details;
            details.Font = new Font("Segoe UI", 8);
            details.ForeColor = Color.FromArgb(100, 100, 100);
            details.AutoSize = false;
            details.Size = new Size(570, 18);
            details.Location = new Point(50, 26);
            itemPanel.Controls.Add(details);

            detailsPanel.Controls.Add(itemPanel);
            yPos += 53;
        }

        // All check methods and details storage (same as before)
        private string osDetails = "";
        private string processorDetails = "";
        private string memoryDetails = "";
        private string diskDetails = "";
        private string dotNetDetails = "";
        private string sectorDetails = "";
        private string rebootDetails = "";

        private bool CheckOperatingSystem()
        {
            try
            {
                int buildNumber = GetWindowsBuildNumber();
                bool is64Bit = Environment.Is64BitOperatingSystem;

                if (!is64Bit)
                {
                    osDetails = "32-bit OS detected (64-bit required)";
                    return false;
                }

                bool supported = false;
                string detectedOS = "";

                if (buildNumber >= 26100)
                {
                    supported = true;
                    detectedOS = "Windows 11 24H2+ (Build " + buildNumber + ")";
                }
                else if (buildNumber >= 22000)
                {
                    supported = true;
                    detectedOS = "Windows 11 (Build " + buildNumber + ")";
                }
                else if (buildNumber >= 10240)
                {
                    supported = true;
                    detectedOS = "Windows 10 (Build " + buildNumber + ")";
                }
                else
                {
                    supported = false;
                    detectedOS = "Unsupported version (Build " + buildNumber + ")";
                }

                osDetails = detectedOS + " - 64-bit";
                return supported;
            }
            catch (Exception ex)
            {
                osDetails = "Error: " + ex.Message;
                return false;
            }
        }

        private string GetOSDetails() { return osDetails; }

        private bool CheckProcessor()
        {
            try
            {
                string processorName = "Unknown";
                string manufacturer = "Unknown";
                double speedGHz = 0;

                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor"))
                {
                    foreach (ManagementObject processor in searcher.Get())
                    {
                        processorName = processor["Name"].ToString().Trim();
                        if (processor["Manufacturer"] != null)
                        {
                            manufacturer = processor["Manufacturer"].ToString().Trim();
                        }
                        speedGHz = Convert.ToDouble(processor["MaxClockSpeed"]) / 1000.0;
                        break;
                    }
                }

                bool isIntelOrAMD = processorName.ToLower().Contains("intel") || 
                                    processorName.ToLower().Contains("amd") ||
                                    manufacturer.ToLower().Contains("intel") || 
                                    manufacturer.ToLower().Contains("amd");

                if (!isIntelOrAMD)
                {
                    processorDetails = processorName + " (Not Intel/AMD)";
                    return false;
                }

                if (speedGHz < 1.4)
                {
                    processorDetails = processorName + " @ " + speedGHz.ToString("F2") + " GHz (below 1.4 GHz minimum)";
                    return false;
                }

                processorDetails = processorName + " @ " + speedGHz.ToString("F2") + " GHz";
                return true;
            }
            catch (Exception ex)
            {
                processorDetails = "Error: " + ex.Message;
                return false;
            }
        }

        private string GetProcessorDetails() { return processorDetails; }

        private bool CheckMemory()
        {
            try
            {
                ulong totalMemoryMB = 0;

                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject memory in searcher.Get())
                    {
                        totalMemoryMB = Convert.ToUInt64(memory["TotalPhysicalMemory"]) / (1024 * 1024);
                        break;
                    }
                }

                double totalMemoryGB = totalMemoryMB / 1024.0;

                if (totalMemoryMB < 1024)
                {
                    memoryDetails = totalMemoryGB.ToString("F2") + " GB (minimum 1 GB required)";
                    return false;
                }

                memoryDetails = totalMemoryGB.ToString("F2") + " GB installed";
                return true;
            }
            catch (Exception ex)
            {
                memoryDetails = "Error: " + ex.Message;
                return false;
            }
        }

        private string GetMemoryDetails() { return memoryDetails; }

        private bool CheckDiskSpace()
        {
            try
            {
                DriveInfo systemDrive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
                long freeSpaceGB = systemDrive.AvailableFreeSpace / (1024 * 1024 * 1024);

                if (freeSpaceGB < 6)
                {
                    diskDetails = freeSpaceGB + " GB free (minimum 6 GB required)";
                    return false;
                }

                diskDetails = freeSpaceGB + " GB available on " + systemDrive.Name;
                return true;
            }
            catch (Exception ex)
            {
                diskDetails = "Error: " + ex.Message;
                return false;
            }
        }

        private string GetDiskDetails() { return diskDetails; }

        private bool CheckDotNetFramework()
        {
            try
            {
                int requiredRelease = 394802;
                int installedRelease = GetDotNetFrameworkRelease();

                if (installedRelease >= requiredRelease)
                {
                    dotNetDetails = ".NET Framework 4.6.2+ installed";
                    return true;
                }
                else
                {
                    dotNetDetails = "Version too old (need 4.6.2+)";
                    return false;
                }
            }
            catch (Exception ex)
            {
                dotNetDetails = "Error: " + ex.Message;
                return false;
            }
        }

        private string GetDotNetDetails() { return dotNetDetails; }

        private bool CheckDiskSectorSize()
        {
            try
            {
                DriveInfo systemDrive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
                string driveLetter = systemDrive.Name;
                
                List<string> failures = new List<string>();
                bool allPass = true;
                
                try
                {
                    // Use fsutil to get detailed sector information
                    System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo();
                    psi.FileName = "fsutil";
                    psi.Arguments = "fsinfo sectorinfo " + driveLetter;
                    psi.RedirectStandardOutput = true;
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    
                    System.Diagnostics.Process process = System.Diagnostics.Process.Start(psi);
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    
                    if (process.ExitCode == 0)
                    {
                        // Parse the output for the 4 critical values
                        string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        
                        foreach (string line in lines)
                        {
                            if (line.Contains("LogicalBytesPerSector"))
                            {
                                int value = ExtractNumberFromLine(line);
                                if (value > 4096)
                                {
                                    allPass = false;
                                    failures.Add("Logical: " + value);
                                }
                            }
                            else if (line.Contains("PhysicalBytesPerSectorForAtomicity"))
                            {
                                int value = ExtractNumberFromLine(line);
                                if (value > 4096)
                                {
                                    allPass = false;
                                    failures.Add("Atomicity: " + value);
                                }
                            }
                            else if (line.Contains("PhysicalBytesPerSectorForPerformance"))
                            {
                                int value = ExtractNumberFromLine(line);
                                if (value > 4096)
                                {
                                    allPass = false;
                                    failures.Add("Performance: " + value);
                                }
                            }
                            else if (line.Contains("FileSystemEffectivePhysicalBytesPerSectorForAtomicity"))
                            {
                                int value = ExtractNumberFromLine(line);
                                if (value > 4096)
                                {
                                    allPass = false;
                                    failures.Add("FSEffective: " + value);
                                }
                            }
                        }
                        
                        if (allPass)
                        {
                            sectorDetails = "All 4 sector values ≤ 4096 bytes";
                            return true;
                        }
                        else
                        {
                            sectorDetails = string.Join(", ", failures) + " > 4096 - Apply registry fix";
                            return false;
                        }
                    }
                }
                catch
                {
                    // If fsutil fails, fall back to basic WMI check
                }
                
                // Fallback: Basic WMI check
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"))
                {
                    foreach (ManagementObject disk in searcher.Get())
                    {
                        if (disk["BytesPerSector"] != null)
                        {
                            uint bytesPerSector = Convert.ToUInt32(disk["BytesPerSector"]);
                            
                            if (bytesPerSector > 4096)
                            {
                                sectorDetails = bytesPerSector + " bytes (max 4096) - Apply registry fix";
                                return false;
                            }
                            
                            sectorDetails = bytesPerSector + " bytes (basic check only)";
                            return true;
                        }
                    }
                }

                sectorDetails = "Could not determine sector size";
                return true; // Don't fail if we can't check
            }
            catch (Exception ex)
            {
                sectorDetails = "Error: " + ex.Message;
                return true; // Don't fail on error
            }
        }
        
        private int ExtractNumberFromLine(string line)
        {
            // Extract number from lines like "LogicalBytesPerSector :     512"
            string[] parts = line.Split(':');
            if (parts.Length > 1)
            {
                string numberPart = parts[1].Trim();
                int result;
                if (int.TryParse(numberPart, out result))
                {
                    return result;
                }
            }
            return 0;
        }

        private string GetSectorDetails() { return sectorDetails; }

        private bool CheckPendingReboot()
        {
            try
            {
                bool pendingReboot = false;
                string reason = "";

                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired"))
                {
                    if (key != null)
                    {
                        pendingReboot = true;
                        reason = "Windows Update requires reboot";
                    }
                }

                if (!pendingReboot)
                {
                    using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Component Based Servicing\RebootPending"))
                    {
                        if (key != null)
                        {
                            pendingReboot = true;
                            reason = "Component servicing requires reboot";
                        }
                    }
                }

                if (pendingReboot)
                {
                    rebootDetails = reason;
                    return false;
                }
                else
                {
                    rebootDetails = "No pending reboots";
                    return true;
                }
            }
            catch (Exception ex)
            {
                rebootDetails = "Error: " + ex.Message;
                return true;
            }
        }

        private string GetRebootDetails() { return rebootDetails; }

        private int GetWindowsBuildNumber()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        object buildValue = key.GetValue("CurrentBuildNumber");
                        if (buildValue != null)
                        {
                            int buildNumber;
                            if (int.TryParse(buildValue.ToString(), out buildNumber))
                            {
                                return buildNumber;
                            }
                        }
                    }
                }
            }
            catch { }
            return 0;
        }

        private int GetDotNetFrameworkRelease()
        {
            try
            {
                using (var ndpKey = Microsoft.Win32.RegistryKey.OpenBaseKey(
                    Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry32)
                    .OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\"))
                {
                    if (ndpKey != null)
                    {
                        object releaseKey = ndpKey.GetValue("Release");
                        if (releaseKey != null)
                        {
                            return (int)releaseKey;
                        }
                    }
                }
            }
            catch { }
            return 0;
        }
    }

    // Helper class to store check results
    public class CheckResult
    {
        public string CheckName { get; set; }
        public bool Passed { get; set; }
        public string Details { get; set; }

        public CheckResult(string name, bool passed, string details)
        {
            CheckName = name;
            Passed = passed;
            Details = details;
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
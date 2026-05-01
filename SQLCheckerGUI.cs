
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SQLServerRequirementsChecker
{
    public class SQLCheckerGUI : Form
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label subtitleLabel;
        private Panel contentPanel;

        private Panel loadingPanel;
        private ProgressBar progressBar;
        private Label checkingLabel;

        private Panel resultsPanel;
        private Label resultTitleLabel;
        private Label resultSummaryLabel;
        private Panel detailsPanel;
        private Button closeButton;
        private Button recheckButton;

        private int totalChecks;
        private int passCount;
        private int failCount;

        private readonly List<CheckResult> checkResults = new List<CheckResult>();

        private readonly List<ISystemCheck> checks = new List<ISystemCheck>
        {
            new OperatingSystemCheck(),
            new ProcessorCheck(),
            new MemoryCheck(),
            new DiskSpaceCheck(),
            new DotNetFrameworkCheck(),
            new DiskSectorSizeCheck(),
            new PendingRebootCheck()
        };

        public SQLCheckerGUI()
        {
            InitializeComponents();

            totalChecks = checks.Count;
            progressBar.Maximum = totalChecks;

            Load += async (s, e) => await StartChecking();
        }

        private void InitializeComponents()
        {
            Text = "SQL Server 2019 Requirements Checker";
            ClientSize = new Size(720, 650);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            headerPanel = new Panel { Dock = DockStyle.Top, Height = 80 };
            headerPanel.Paint += HeaderPanel_Paint;
            Controls.Add(headerPanel);

            titleLabel = new Label
            {
                Text = "SQL Server 2019",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 14),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            subtitleLabel = new Label
            {
                Text = "System Requirements Checker",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(220, 235, 255),
                AutoSize = true,
                Location = new Point(26, 48),
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(subtitleLabel);

            contentPanel = new Panel { Dock = DockStyle.Fill, Top = 80 };
            Controls.Add(contentPanel);

            CreateLoadingScreen();
            CreateResultsScreen();
            ShowLoadingScreen();
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                headerPanel.ClientRectangle,
                Color.FromArgb(0, 120, 212),
                Color.FromArgb(0, 90, 158),
                90f))
            {
                e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
            }
        }

        private void CreateLoadingScreen()
        {
            loadingPanel = new Panel { Dock = DockStyle.Fill };
            contentPanel.Controls.Add(loadingPanel);

            checkingLabel = new Label
            {
                Text = "Checking system requirements...",
                Font = new Font("Segoe UI", 11),
                AutoSize = true,
                Location = new Point(230, 160)
            };
            loadingPanel.Controls.Add(checkingLabel);

            progressBar = new ProgressBar
            {
                Location = new Point(160, 200),
                Size = new Size(400, 25),
                Style = ProgressBarStyle.Continuous
            };
            loadingPanel.Controls.Add(progressBar);

            Label progressText = new Label
            {
                Name = "progressLabel",
                AutoSize = true,
                Location = new Point(285, 235)
            };
            loadingPanel.Controls.Add(progressText);
        }

        private void CreateResultsScreen()
        {
            resultsPanel = new Panel { Dock = DockStyle.Fill, Visible = false };
            contentPanel.Controls.Add(resultsPanel);

            Panel statusPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(720, 120),
                BackColor = Color.FromArgb(245, 249, 255)
            };
            resultsPanel.Controls.Add(statusPanel);

            resultTitleLabel = new Label
            {
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                Size = new Size(660, 50),
                Location = new Point(30, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            statusPanel.Controls.Add(resultTitleLabel);

            resultSummaryLabel = new Label
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(660, 25),
                Location = new Point(30, 65),
                TextAlign = ContentAlignment.MiddleCenter
            };
            statusPanel.Controls.Add(resultSummaryLabel);

            detailsPanel = new Panel
            {
                Location = new Point(30, 140),
                Size = new Size(660, 360),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            resultsPanel.Controls.Add(detailsPanel);

            recheckButton = new Button
            {
                Text = "Check Again",
                Size = new Size(120, 36),
                Location = new Point(460, 520)
            };
            recheckButton.Click += async (s, e) => await StartChecking();
            resultsPanel.Controls.Add(recheckButton);

            closeButton = new Button
            {
                Text = "Close",
                Size = new Size(110, 36),
                Location = new Point(590, 520)
            };
            closeButton.Click += (s, e) => Close();
            resultsPanel.Controls.Add(closeButton);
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
            passCount = failCount = 0;
            progressBar.Value = 0;

            int progress = 0;

            foreach (ISystemCheck check in checks)
            {
                UpdateCheckingStatus("Checking " + check.Name + "...", progress);
                CheckResult result = await check.RunAsync();
                checkResults.Add(result);
                progress++;
                UpdateCheckingStatus(check.Name + " completed", progress);
            }

            DisplayResults();
            ShowResultsScreen();
        }

        private void UpdateCheckingStatus(string text, int progress)
        {
            checkingLabel.Text = text;
            progressBar.Value = progress;

            Label l = loadingPanel.Controls["progressLabel"] as Label;
            if (l != null)
                l.Text = string.Format("{0} of {1} checks complete", progress, totalChecks);
        }

        private void DisplayResults()
        {
            passCount = 0;
            failCount = 0;

            foreach (CheckResult r in checkResults)
            {
                if (r.Passed) passCount++;
                else failCount++;
            }

            bool allPassed = failCount == 0;

            if (allPassed)
            {
                resultTitleLabel.Text = "✓ SYSTEM READY";
                resultTitleLabel.ForeColor = Color.FromArgb(16, 124, 16);
                resultSummaryLabel.Text = "All requirements met.";
            }
            else
            {
                resultTitleLabel.Text = "✗ REQUIREMENTS NOT MET";
                resultTitleLabel.ForeColor = Color.FromArgb(196, 43, 28);
                resultSummaryLabel.Text = failCount + " requirement(s) failed.";
            }

            detailsPanel.Controls.Clear();
            int y = 12;

            foreach (CheckResult r in checkResults)
                if (!r.Passed) AddResultRow(r, ref y);

            foreach (CheckResult r in checkResults)
                if (r.Passed) AddResultRow(r, ref y);
        }

        private void AddResultRow(CheckResult result, ref int y)
        {
            Panel card = new Panel
            {
                Location = new Point(12, y),
                Size = new Size(630, 48),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label icon = new Label
            {
                Text = result.Passed ? "✓" : "✗",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = result.Passed
                    ? Color.FromArgb(16, 124, 16)
                    : Color.FromArgb(196, 43, 28),
                Location = new Point(12, 10),
                Size = new Size(28, 28),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label name = new Label
            {
                Text = result.CheckName,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(48, 7),
                Size = new Size(560, 18)
            };

            Label details = new Label
            {
                Text = result.Details,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(48, 24),
                Size = new Size(560, 18)
            };

            card.Controls.Add(icon);
            card.Controls.Add(name);
            card.Controls.Add(details);

            detailsPanel.Controls.Add(card);
            y += 54;
        }
    }
}

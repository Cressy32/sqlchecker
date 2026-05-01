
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

        private Panel statusPanel;
        private Label statusLabel;
        private Label summaryLabel;

        private ListView resultsList;

        private Panel footerPanel;
        private Button recheckButton;
        private Button closeButton;

        private int failCount;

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
            InitializeUI();
            Load += async (s, e) => await RunChecks();
        }

        private void InitializeUI()
        {
            Text = "SQL Server 2019 Requirements Checker";
            ClientSize = new Size(760, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            // ===== FOOTER (add first for correct Dock order) =====
            footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60
            };
            Controls.Add(footerPanel);

            recheckButton = new Button
            {
                Text = "Check Again",
                Size = new Size(120, 32),
                Location = new Point(500, 14)
            };
            recheckButton.Click += async (s, e) => await RunChecks();
            footerPanel.Controls.Add(recheckButton);

            closeButton = new Button
            {
                Text = "Close",
                Size = new Size(100, 32),
                Location = new Point(630, 14)
            };
            closeButton.Click += (s, e) => Close();
            footerPanel.Controls.Add(closeButton);

            // ===== RESULTS LIST =====
            resultsList = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true
            };
            resultsList.Columns.Add("Status", 80);
            resultsList.Columns.Add("Check", 220);
            resultsList.Columns.Add("Details", 420);
            Controls.Add(resultsList);

            // ===== STATUS PANEL =====
            statusPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(245, 249, 255)
            };
            Controls.Add(statusPanel);

            statusLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 40,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            statusPanel.Controls.Add(statusLabel);

            summaryLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font("Segoe UI", 9),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            statusPanel.Controls.Add(summaryLabel);

            // ===== HEADER (add last so it's always on top) =====
            headerPanel = new DoubleBufferedPanel
            {
                Dock = DockStyle.Top,
                Height = 80
            };
            headerPanel.Paint += DrawHeaderGradient;
            Controls.Add(headerPanel);

            titleLabel = new Label
            {
                Text = "SQL Server 2019",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 14),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(titleLabel);

            subtitleLabel = new Label
            {
                Text = "System Requirements Checker",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(220, 235, 255),
                Location = new Point(22, 45),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            headerPanel.Controls.Add(subtitleLabel);
        }

        private async Task RunChecks()
        {
            recheckButton.Enabled = false;
            closeButton.Enabled = false;

            statusLabel.Text = "CHECKING...";
            statusLabel.ForeColor = Color.FromArgb(0, 120, 212);
            summaryLabel.Text = "Running checks...";
            resultsList.BeginUpdate();
            resultsList.Items.Clear();
            failCount = 0;

            foreach (ISystemCheck check in checks)
            {
                CheckResult result;

                try
                {
                    result = await check.RunAsync();
                }
                catch (Exception ex)
                {
                    // Always show a row even on unexpected failure
                    result = new CheckResult(check.Name, false, "Error: " + ex.Message);
                }

                ListViewItem item = new ListViewItem(result.Passed ? "✓" : "✗");
                item.SubItems.Add(result.CheckName);
                item.SubItems.Add(result.Details);

                item.ForeColor = result.Passed ? Color.DarkGreen : Color.DarkRed;

                resultsList.Items.Add(item);

                if (!result.Passed)
                    failCount++;
            }

            resultsList.EndUpdate();

            // Columns resize to content, then to header size to keep readable
            resultsList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            resultsList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            UpdateStatus();

            recheckButton.Enabled = true;
            closeButton.Enabled = true;
        }

        private void UpdateStatus()
        {
            if (failCount == 0)
            {
                statusLabel.Text = "✓ SYSTEM READY";
                statusLabel.ForeColor = Color.FromArgb(16, 124, 16);
                summaryLabel.Text = "All requirements are met.";
            }
            else
            {
                statusLabel.Text = "✗ REQUIREMENTS NOT MET";
                statusLabel.ForeColor = Color.FromArgb(196, 43, 28);
                summaryLabel.Text = failCount + " requirement(s) failed.";
            }
        }

        private void DrawHeaderGradient(object sender, PaintEventArgs e)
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

        private sealed class DoubleBufferedPanel : Panel
        {
            public DoubleBufferedPanel()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}

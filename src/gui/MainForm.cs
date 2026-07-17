using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace RetroCLI_GUI
{
    public partial class MainForm : Form
    {
        private Process cliProcess;
        private List<string> queryHistory;
        private int historyIndex = -1;

        public MainForm()
        {
            InitializeComponent();
            queryHistory = new List<string>();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "RetroCLI-AI v1.0 - Offline AI Co-Pilot";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Icon = SystemIcons.Information;
            this.BackColor = Color.FromArgb(40, 40, 40);

            // Create menu strip
            MenuStrip menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.FromArgb(60, 60, 60);
            menuStrip.ForeColor = Color.White;

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add("&Clear History", null, (s, e) => ClearHistory());
            fileMenu.DropDownItems.Add("&Exit", null, (s, e) => this.Close());
            menuStrip.Items.Add(fileMenu);

            ToolStripMenuItem toolsMenu = new ToolStripMenuItem("&Tools");
            toolsMenu.DropDownItems.Add("&System Monitor", null, (s, e) => ShowSystemMonitor());
            toolsMenu.DropDownItems.Add("&Script Generator", null, (s, e) => ShowScriptGenerator());
            toolsMenu.DropDownItems.Add("&Backup Manager", null, (s, e) => ShowBackupManager());
            toolsMenu.DropDownItems.Add("&Registry Manager", null, (s, e) => ShowRegistryManager());
            menuStrip.Items.Add(toolsMenu);

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Help");
            helpMenu.DropDownItems.Add("&About", null, ShowAbout);
            helpMenu.DropDownItems.Add("&Documentation", null, ShowDocumentation);
            menuStrip.Items.Add(helpMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Status bar
            StatusStrip statusStrip = new StatusStrip();
            statusStrip.BackColor = Color.FromArgb(60, 60, 60);
            statusStrip.ForeColor = Color.White;
            Label statusLabel = new Label() { Name = "statusLabel", Text = "Ready", AutoSize = false, Width = 400 };
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);

            // Tab control
            TabControl tabControl = new TabControl() { Dock = DockStyle.Fill };
            tabControl.BackColor = Color.FromArgb(50, 50, 50);
            tabControl.ForeColor = Color.White;

            // Tab 1: Query
            TabPage queryTab = new TabPage("Query");
            queryTab.BackColor = Color.FromArgb(40, 40, 40);
            CreateQueryTab(queryTab);
            tabControl.TabPages.Add(queryTab);

            // Tab 2: Dashboard
            TabPage dashboardTab = new TabPage("Dashboard");
            dashboardTab.BackColor = Color.FromArgb(40, 40, 40);
            CreateDashboardTab(dashboardTab);
            tabControl.TabPages.Add(dashboardTab);

            // Tab 3: History
            TabPage historyTab = new TabPage("History");
            historyTab.BackColor = Color.FromArgb(40, 40, 40);
            CreateHistoryTab(historyTab);
            tabControl.TabPages.Add(historyTab);

            // Tab 4: Settings
            TabPage settingsTab = new TabPage("Settings");
            settingsTab.BackColor = Color.FromArgb(40, 40, 40);
            CreateSettingsTab(settingsTab);
            tabControl.TabPages.Add(settingsTab);

            this.Controls.Add(tabControl);
        }

        private void CreateQueryTab(TabPage tab)
        {
            Panel inputPanel = new Panel() { Height = 120, Dock = DockStyle.Top };
            inputPanel.BackColor = Color.FromArgb(50, 50, 50);

            Label inputLabel = new Label()
            {
                Text = "Query:",
                Location = new Point(10, 10),
                Width = 100,
                ForeColor = Color.White,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            inputPanel.Controls.Add(inputLabel);

            TextBox queryInput = new TextBox()
            {
                Name = "queryInput",
                Location = new Point(10, 35),
                Width = 870,
                Height = 25,
                Font = new Font("Courier New", 10),
                Multiline = false,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.Lime
            };
            queryInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Return)
                {
                    SubmitQuery(queryInput.Text);
                    e.Handled = true;
                }
            };
            inputPanel.Controls.Add(queryInput);

            Button submitButton = new Button()
            {
                Text = "Submit",
                Location = new Point(10, 65),
                Width = 100,
                Height = 25,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };
            submitButton.Click += (s, e) => SubmitQuery(queryInput.Text);
            inputPanel.Controls.Add(submitButton);

            Button statsButton = new Button()
            {
                Text = "Stats",
                Location = new Point(115, 65),
                Width = 100,
                Height = 25,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };
            statsButton.Click += ShowEngineStats;
            inputPanel.Controls.Add(statsButton);

            Button clearButton = new Button()
            {
                Text = "Clear",
                Location = new Point(220, 65),
                Width = 100,
                Height = 25,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };
            clearButton.Click += (s, e) => ClearOutput();
            inputPanel.Controls.Add(clearButton);

            tab.Controls.Add(inputPanel);

            RichTextBox outputBox = new RichTextBox()
            {
                Name = "outputBox",
                Location = new Point(10, 10),
                Width = 870,
                Height = 550,
                ReadOnly = true,
                Font = new Font("Courier New", 9),
                BackColor = Color.FromArgb(20, 20, 20),
                ForeColor = Color.Lime,
                Dock = DockStyle.Fill
            };
            tab.Controls.Add(outputBox);
        }

        private void CreateDashboardTab(TabPage tab)
        {
            Label dashboardLabel = new Label()
            {
                Text = "System Dashboard\n\nCPU: Monitoring...\nRAM: Querying...\nDisk: Analyzing...\n\nFeatures in development",
                Location = new Point(20, 20),
                Width = 850,
                Height = 600,
                ForeColor = Color.White,
                Font = new Font("Arial", 12)
            };
            tab.Controls.Add(dashboardLabel);
        }

        private void CreateHistoryTab(TabPage tab)
        {
            ListBox historyBox = new ListBox()
            {
                Name = "historyBox",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Courier New", 9)
            };
            tab.Controls.Add(historyBox);
        }

        private void CreateSettingsTab(TabPage tab)
        {
            Label settingsLabel = new Label()
            {
                Text = "Settings\n\n[X] Enable Verbose Output\n[X] Auto-save History\n[ ] Dark Mode\n[ ] Enable Telemetry\n\nApply  |  Reset",
                Location = new Point(20, 20),
                Width = 850,
                Height = 300,
                ForeColor = Color.White,
                Font = new Font("Arial", 11)
            };
            tab.Controls.Add(settingsLabel);
        }

        private void SubmitQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return;

            queryHistory.Add(query);
            RichTextBox outputBox = (RichTextBox)this.Controls.Find("outputBox", true)[0];
            outputBox.Clear();
            outputBox.AppendText($"[Query] {query}\n\n");
            outputBox.AppendText("[Processing...]\n\n");

            try
            {
                cliProcess = new Process();
                cliProcess.StartInfo.FileName = "ai.exe";
                cliProcess.StartInfo.Arguments = $"\"{query}\"";
                cliProcess.StartInfo.UseShellExecute = false;
                cliProcess.StartInfo.RedirectStandardOutput = true;
                cliProcess.StartInfo.RedirectStandardError = true;
                cliProcess.StartInfo.CreateNoWindow = true;

                cliProcess.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        this.Invoke((MethodInvoker)delegate { outputBox.AppendText(e.Data + "\n"); });
                    }
                };

                cliProcess.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        this.Invoke((MethodInvoker)delegate { outputBox.AppendText("[ERROR] " + e.Data + "\n"); });
                    }
                };

                cliProcess.Start();
                cliProcess.BeginOutputReadLine();
                cliProcess.BeginErrorReadLine();
                cliProcess.WaitForExit();
            }
            catch (Exception ex)
            {
                outputBox.AppendText($"[EXCEPTION] {ex.Message}\n");
            }
        }

        private void ShowEngineStats(object sender, EventArgs e)
        {
            RichTextBox outputBox = (RichTextBox)this.Controls.Find("outputBox", true)[0];
            outputBox.Clear();
            outputBox.AppendText("[Fetching engine statistics...]\n\n");

            try
            {
                cliProcess = new Process();
                cliProcess.StartInfo.FileName = "ai.exe";
                cliProcess.StartInfo.Arguments = "/stats";
                cliProcess.StartInfo.UseShellExecute = false;
                cliProcess.StartInfo.RedirectStandardOutput = true;
                cliProcess.StartInfo.CreateNoWindow = true;

                cliProcess.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        this.Invoke((MethodInvoker)delegate { outputBox.AppendText(e.Data + "\n"); });
                    }
                };

                cliProcess.Start();
                cliProcess.BeginOutputReadLine();
                cliProcess.WaitForExit();
            }
            catch (Exception ex)
            {
                outputBox.AppendText($"[EXCEPTION] {ex.Message}\n");
            }
        }

        private void ClearOutput()
        {
            RichTextBox outputBox = (RichTextBox)this.Controls.Find("outputBox", true)[0];
            outputBox.Clear();
        }

        private void ClearHistory()
        {
            queryHistory.Clear();
            MessageBox.Show("Query history cleared.");
        }

        private void ShowSystemMonitor()
        {
            MessageBox.Show("System Monitor tool coming soon!");
        }

        private void ShowScriptGenerator()
        {
            MessageBox.Show("Script Generator tool coming soon!");
        }

        private void ShowBackupManager()
        {
            MessageBox.Show("Backup Manager tool coming soon!");
        }

        private void ShowRegistryManager()
        {
            MessageBox.Show("Registry Manager tool coming soon!");
        }

        private void ShowAbout(object sender, EventArgs e)
        {
            MessageBox.Show(
                "RetroCLI-AI v1.0\n" +
                "Offline Local AI Co-Pilot for Legacy CMD Environments\n\n" +
                "Designed for Windows XP+ with minimal resource requirements.\n" +
                "100% offline operation. Zero internet dependency.\n\n" +
                "Repository: https://github.com/isagi1234/RetroCLI-AI",
                "About RetroCLI-AI"
            );
        }

        private void ShowDocumentation(object sender, EventArgs e)
        {
            MessageBox.Show("Documentation: See README.md and USAGE.md in the project.");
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

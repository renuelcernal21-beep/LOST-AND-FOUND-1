using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace LOST_AND_FOUND_1
{
   
    public class CampusItem
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public string Type { get; set; } 
        public string Location { get; set; }
        public string Description { get; set; }
        public string DateReported { get; set; }
        public string Status { get; set; } 
    }

    public class AdminAccount
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }

    public static class SystemData
    {
        public static List<CampusItem> Items = new List<CampusItem>();
        public static List<AdminAccount> Accounts = new List<AdminAccount>();
        public static string ActiveUser = "Admin";
        public static string LastLoginTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");
        public static string AppName = "Campus Find";
        public static string AppVersion = "1.0";

        static SystemData()
        {
            Accounts.Add(new AdminAccount { Username = "admin", Password = "admin123", Role = "Super Admin" });
            Accounts.Add(new AdminAccount { Username = "staff", Password = "123", Role = "Staff" });

            Items.AddRange(new[]
            {
                new CampusItem { Id = 1, ItemName = "Wallet", Category = "Personal Belongings", Type = "Found", Location = "Library", Description = "Brown leather wallet", DateReported = "2026-10-16", Status = "Unclaimed" },
                new CampusItem { Id = 2, ItemName = "Phone", Category = "Electronics", Type = "Lost", Location = "Engineering Bldg.", Description = "Black smartphone", DateReported = "2026-10-15", Status = "Unclaimed" },
                new CampusItem { Id = 3, ItemName = "ID Card", Category = "Personal Belongings", Type = "Found", Location = "Cafeteria", Description = "Student ID card", DateReported = "2026-10-14", Status = "Claimed" },
                new CampusItem { Id = 4, ItemName = "Backpack", Category = "Bags", Type = "Lost", Location = "Main Gate", Description = "Navy blue backpack", DateReported = "2026-10-13", Status = "Unclaimed" },
                new CampusItem { Id = 5, ItemName = "Headphones", Category = "Electronics", Type = "Found", Location = "Library", Description = "Wireless headphones", DateReported = "2026-10-12", Status = "Unclaimed" }
            });
        }

        public static int GetNextId()
        {
            return Items.Count == 0 ? 1 : Items.Max(i => i.Id) + 1;
        }
    }

  
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlLeft;
        private Panel pnlRight;
        private PictureBox picLogo;
        private Label lblBrand;
        private Label lblSubtitle;
        private Label lblTagline;
        private Label lblLoginTitle;
        private Label lblLoginDesc;
        private Panel pnlUserBox;
        private Label lblUserIcon;
        private TextBox txtUsername;
        private Panel pnlPassBox;
        private Label lblPassIcon;
        private TextBox txtPassword;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            BuildLoginForm();
            SetupEvents();
        }

        private void BuildLoginForm()
        {
            this.pnlLeft = new Panel();
            this.pnlRight = new Panel();
            this.picLogo = new PictureBox();
            this.lblBrand = new Label();
            this.lblSubtitle = new Label();
            this.lblTagline = new Label();
            this.lblLoginTitle = new Label();
            this.lblLoginDesc = new Label();
            this.pnlUserBox = new Panel();
            this.lblUserIcon = new Label();
            this.txtUsername = new TextBox();
            this.pnlPassBox = new Panel();
            this.lblPassIcon = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();

            this.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlUserBox.SuspendLayout();
            this.pnlPassBox.SuspendLayout();

            this.pnlLeft.BackColor = Color.FromArgb(20, 33, 46);
            this.pnlLeft.Dock = DockStyle.Left;
            this.pnlLeft.Size = new Size(340, 560);
            this.pnlLeft.Controls.Add(this.picLogo);
            this.pnlLeft.Controls.Add(this.lblBrand);
            this.pnlLeft.Controls.Add(this.lblSubtitle);
            this.pnlLeft.Controls.Add(this.lblTagline);

            this.picLogo.Location = new Point(100, 75);
            this.picLogo.Size = new Size(140, 140);
            this.picLogo.BackColor = Color.Transparent;
            this.picLogo.Paint += new PaintEventHandler(this.PicLogo_Paint);

            this.lblBrand.Text = "CAMPUS FIND";
            this.lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBrand.ForeColor = Color.White;
            this.lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            this.lblBrand.Location = new Point(10, 225);
            this.lblBrand.Size = new Size(320, 40);

            this.lblSubtitle.Text = "Lost and Found Management System";
            this.lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.FromArgb(190, 205, 220);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Location = new Point(10, 265);
            this.lblSubtitle.Size = new Size(320, 25);

            this.lblTagline.Text = "Help bring lost items\nback to their owners.";
            this.lblTagline.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblTagline.ForeColor = Color.FromArgb(210, 220, 230);
            this.lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTagline.Location = new Point(20, 360);
            this.lblTagline.Size = new Size(300, 50);

            this.pnlRight.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlRight.Dock = DockStyle.Fill;
            this.pnlRight.Controls.Add(this.lblLoginTitle);
            this.pnlRight.Controls.Add(this.lblLoginDesc);
            this.pnlRight.Controls.Add(this.pnlUserBox);
            this.pnlRight.Controls.Add(this.pnlPassBox);
            this.pnlRight.Controls.Add(this.btnLogin);

            this.lblLoginTitle.Text = "Login";
            this.lblLoginTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblLoginTitle.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblLoginTitle.Location = new Point(90, 105);
            this.lblLoginTitle.Size = new Size(200, 42);

            this.lblLoginDesc.Text = "Please enter your credentials\nto continue.";
            this.lblLoginDesc.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblLoginDesc.ForeColor = Color.FromArgb(100, 116, 139);
            this.lblLoginDesc.Location = new Point(92, 152);
            this.lblLoginDesc.Size = new Size(280, 45);

            this.pnlUserBox.BackColor = Color.White;
            this.pnlUserBox.BorderStyle = BorderStyle.FixedSingle;
            this.pnlUserBox.Location = new Point(92, 220);
            this.pnlUserBox.Size = new Size(340, 44);
            this.pnlUserBox.Controls.Add(this.lblUserIcon);
            this.pnlUserBox.Controls.Add(this.txtUsername);

            this.lblUserIcon.Text = "👤";
            this.lblUserIcon.Font = new Font("Segoe UI Emoji", 11F);
            this.lblUserIcon.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblUserIcon.TextAlign = ContentAlignment.MiddleCenter;
            this.lblUserIcon.Location = new Point(5, 6);
            this.lblUserIcon.Size = new Size(32, 30);

            this.txtUsername.BorderStyle = BorderStyle.None;
            this.txtUsername.Font = new Font("Segoe UI", 11F);
            this.txtUsername.ForeColor = Color.Gray;
            this.txtUsername.Text = "Username";
            this.txtUsername.Location = new Point(42, 11);
            this.txtUsername.Size = new Size(285, 24);

            this.pnlPassBox.BackColor = Color.White;
            this.pnlPassBox.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPassBox.Location = new Point(92, 280);
            this.pnlPassBox.Size = new Size(340, 44);
            this.pnlPassBox.Controls.Add(this.lblPassIcon);
            this.pnlPassBox.Controls.Add(this.txtPassword);

            this.lblPassIcon.Text = "🔒";
            this.lblPassIcon.Font = new Font("Segoe UI Emoji", 11F);
            this.lblPassIcon.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblPassIcon.TextAlign = ContentAlignment.MiddleCenter;
            this.lblPassIcon.Location = new Point(5, 6);
            this.lblPassIcon.Size = new Size(32, 30);

            this.txtPassword.BorderStyle = BorderStyle.None;
            this.txtPassword.Font = new Font("Segoe UI", 11F);
            this.txtPassword.ForeColor = Color.Gray;
            this.txtPassword.Text = "Password";
            this.txtPassword.Location = new Point(42, 11);
            this.txtPassword.Size = new Size(285, 24);

            this.btnLogin.BackColor = Color.FromArgb(13, 110, 253);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Text = "↪  Login";
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Location = new Point(92, 350);
            this.btnLogin.Size = new Size(340, 44);

                                this.ClientSize = new Size(860, 560);
                                      this.Controls.Add(this.pnlRight);
                                             this.Controls.Add(this.pnlLeft);
                                                   this.FormBorderStyle = FormBorderStyle.FixedSingle;
                                                         this.MaximizeBox = false;
                                                                this.StartPosition = FormStartPosition.CenterScreen;
                                                                     this.Text = "Campus Find - Login";

                     this.pnlLeft.ResumeLayout(false);
                          this.pnlRight.ResumeLayout(false);
                              ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
                                   this.pnlUserBox.ResumeLayout(false);
                                        this.pnlUserBox.PerformLayout();
                                              this.pnlPassBox.ResumeLayout(false);
                                                    this.pnlPassBox.PerformLayout();
                                                           this.ResumeLayout(false);
        }       

        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen handlePen = new Pen(Color.White, 12))
            {
                handlePen.StartCap = LineCap.Round;
                handlePen.EndCap = LineCap.Round;
                g.DrawLine(handlePen, 95, 95, 128, 128);
            }

            using (Pen ringPen = new Pen(Color.White, 10))
            {
                g.DrawEllipse(ringPen, 15, 15, 92, 92);
            }

            using (SolidBrush whiteBrush = new SolidBrush(Color.White))
            using (Pen strapPen = new Pen(Color.White, 4))
            using (Pen detailPen = new Pen(Color.FromArgb(20, 33, 46), 3))
            {
                g.DrawArc(strapPen, 52, 30, 18, 14, 180, 180);
                g.FillRectangle(whiteBrush, 42, 40, 38, 44);
                g.DrawLine(detailPen, 45, 62, 77, 62);
                g.DrawRectangle(detailPen, 48, 66, 26, 13);
            }
        }

        private void SetupEvents()
        {
            txtUsername.Enter += (s, e) =>
            {
                if (txtUsername.Text == "Username")
                {
                    txtUsername.Text = "";
                    txtUsername.ForeColor = Color.Black;
                }
            };
            txtUsername.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtUsername.Text = "Username";
                    txtUsername.ForeColor = Color.Gray;
                }
            };

            txtPassword.Enter += (s, e) =>
            {
                if (txtPassword.Text == "Password")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.UseSystemPasswordChar = true;
                }
            };
            txtPassword.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.UseSystemPasswordChar = false;
                    txtPassword.Text = "Password";
                    txtPassword.ForeColor = Color.Gray;
                }
            };

            btnLogin.Click += BtnLogin_Click;
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();

            var matched = SystemData.Accounts.FirstOrDefault(
                a => a.Username.Equals(user, StringComparison.OrdinalIgnoreCase) && a.Password == pass
            );

            if (matched != null)
            {
                SystemData.ActiveUser = char.ToUpper(matched.Username[0]) + matched.Username.Substring(1);
                SystemData.LastLoginTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");

                MessageBox.Show($"Login Successful! Welcome, {SystemData.ActiveUser}.", "Campus Find", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MainWorkspaceForm workspace = new MainWorkspaceForm();
                workspace.FormClosed += (s, args) => this.Close();
                workspace.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.\n(Default: admin / admin123)", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

   
  
    public class MainWorkspaceForm : Form
    {
        private Panel pnlSidebar;
        private Panel pnlMainHost;

        private Button btnNavDashboard;
        private Button btnNavForm;
        private Button btnNavTable;
        private Button btnNavAdmin;
        private Button btnLogout;

     
        private Panel pnlDashboardView;
        private Label lblWelcomeTitle;
        private Label lblClockText;
        private Label lblTotalCount;
        private Label lblLostCount;
        private Label lblFoundCount;
        private Label lblClaimedCount;
        private DataGridView dgvRecentReports;

        
        private Panel pnlFormView;
        private Label lblFormTitle;
        private TextBox txtItemName;
        private ComboBox cmbCategory;
        private ComboBox cmbType;
        private TextBox txtLocation;
        private TextBox txtDescription;
        private DateTimePicker dtpDateReported;
        private ComboBox cmbStatus;
        private Button btnSubmitItem;
        private Button btnResetItem;
        private int? editTargetId = null;


        private Panel pnlTableView;
        private TextBox txtSearchItem;
        private Button btnSearchItem;
        private DataGridView dgvAllItems;
        private Label lblShowingInfo;

        
        private Panel pnlAdminView;
        private Label lblInfoSystemName;
        private Label lblInfoVersion;
        private Label lblInfoDbStatus;
        private Label lblInfoLoggedUser;
        private Label lblInfoLastLogin;

        public MainWorkspaceForm()
        {
            this.Text = "Campus Find - Dashboard";
            this.ClientSize = new Size(1080, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            BuildLayout();
            NavigateTo("Dashboard");
        }

        private void BuildLayout()
        {
            pnlSidebar = new Panel
            {
                BackColor = Color.FromArgb(20, 33, 46),
                Dock = DockStyle.Left,
                Width = 220
            };

            Label lblLogo = new Label
            {
                Text = "🔍 CAMPUS FIND",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 25),
                Size = new Size(190, 35)
            };
            pnlSidebar.Controls.Add(lblLogo);

            btnNavDashboard = CreateSidebarButton("🏠  Dashboard", 85);
            btnNavForm = CreateSidebarButton("📝  Lost and Found Form", 133);
            btnNavTable = CreateSidebarButton("📋  Item Table", 181);
            btnNavAdmin = CreateSidebarButton("👤  Admin Panel", 229);

            btnNavDashboard.Click += (s, e) => NavigateTo("Dashboard");
            btnNavForm.Click += (s, e) => { ResetForm(); NavigateTo("Form"); };
            btnNavTable.Click += (s, e) => NavigateTo("Table");
            btnNavAdmin.Click += (s, e) => NavigateTo("Admin");

            btnLogout = new Button
            {
                Text = "↪  Logout",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(210, 220, 230),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Location = new Point(12, 575),
                Size = new Size(196, 40),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => Application.Restart();

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnNavDashboard, btnNavForm, btnNavTable, btnNavAdmin, btnLogout
            });

            pnlMainHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            BuildDashboardView();
            BuildLostFoundFormView();
            BuildItemTableView();
            BuildAdminPanelView();

            pnlMainHost.Controls.AddRange(new Control[]
            {
                pnlDashboardView, pnlFormView, pnlTableView, pnlAdminView
            });

            this.Controls.Add(pnlMainHost);
            this.Controls.Add(pnlSidebar);

            
        }

        private Button CreateSidebarButton(string text, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Location = new Point(12, top),
                Size = new Size(196, 40),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void SetActiveNav(Button active)
        {
            foreach (var b in new[] { btnNavDashboard, btnNavForm, btnNavTable, btnNavAdmin })
            {
                b.BackColor = Color.Transparent;
                b.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }
            active.BackColor = Color.FromArgb(13, 110, 253);
            active.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void NavigateTo(string target)
        {
            pnlDashboardView.Visible = false;
            pnlFormView.Visible = false;
            pnlTableView.Visible = false;
            pnlAdminView.Visible = false;

            switch (target)
            {
                case "Dashboard":
                    this.Text = $"{SystemData.AppName} - Dashboard";
                    SetActiveNav(btnNavDashboard);
                    RefreshDashboardData();
                    pnlDashboardView.Visible = true;
                    break;

                case "Form":
                    this.Text = $"{SystemData.AppName} - Lost and Found Form";
                    SetActiveNav(btnNavForm);
                    pnlFormView.Visible = true;
                    break;

                case "Table":
                    this.Text = $"{SystemData.AppName} - Item Table";
                    SetActiveNav(btnNavTable);
                    RefreshItemTable(txtSearchItem.Text);
                    pnlTableView.Visible = true;
                    break;

                case "Admin":
                    this.Text = $"{SystemData.AppName} - Admin Panel";
                    SetActiveNav(btnNavAdmin);
                    RefreshAdminInfo();
                    pnlAdminView.Visible = true;
                    break;
            }
        }

       
        private void BuildDashboardView()
        {
            pnlDashboardView = new Panel { Dock = DockStyle.Fill };

            lblWelcomeTitle = new Label
            {
                Text = $"Welcome, {SystemData.ActiveUser}!",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 22),
                Size = new Size(380, 38)
            };

            Label lblSub = new Label
            {
                Text = "Here's the summary of the system.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 60),
                Size = new Size(350, 22)
            };

            lblClockText = new Label
            {
                Text = "📅  " + DateTime.Now.ToString("MMMM dd, yyyy\nhh:mm tt"),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(650, 25),
                Size = new Size(185, 45)
            };

            pnlDashboardView.Controls.AddRange(new Control[] { lblWelcomeTitle, lblSub, lblClockText });

            AddSummaryCard(pnlDashboardView, "Total Items", "0", Color.FromArgb(37, 99, 235), 25, 105, out lblTotalCount);
            AddSummaryCard(pnlDashboardView, "Lost Items", "0", Color.FromArgb(220, 53, 69), 228, 105, out lblLostCount);
            AddSummaryCard(pnlDashboardView, "Found Items", "0", Color.FromArgb(25, 135, 84), 431, 105, out lblFoundCount);
            AddSummaryCard(pnlDashboardView, "Claimed Items", "0", Color.FromArgb(111, 66, 193), 634, 105, out lblClaimedCount);

            Panel pnlTableContainer = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(25, 235),
                Size = new Size(810, 370)
            };

            Label lblRecent = new Label
            {
                Text = "Recent Reports",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(18, 15),
                Size = new Size(220, 28)
            };
            pnlTableContainer.Controls.Add(lblRecent);

            dgvRecentReports = new DataGridView
            {
                Location = new Point(18, 52),
                Size = new Size(772, 300),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };
            StyleGrid(dgvRecentReports);
            pnlTableContainer.Controls.Add(dgvRecentReports);

            pnlDashboardView.Controls.Add(pnlTableContainer);
        }

        private void AddSummaryCard(Panel parent, string title, string count, Color bg, int x, int y, out Label countLabel)
        {
            Panel card = new Panel
            {
                BackColor = bg,
                Location = new Point(x, y),
                Size = new Size(188, 105)
            };

            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 38),
                Size = new Size(158, 22)
            };

            countLabel = new Label
            {
                Text = count,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(13, 60),
                Size = new Size(158, 38)
            };

            card.Controls.Add(lblT);
            card.Controls.Add(countLabel);
            parent.Controls.Add(card);
        }

        private void RefreshDashboardData()
        {
            lblWelcomeTitle.Text = $"Welcome, {SystemData.ActiveUser}!";
            lblTotalCount.Text = SystemData.Items.Count.ToString();
            lblLostCount.Text = SystemData.Items.Count(x => x.Type == "Lost").ToString();
            lblFoundCount.Text = SystemData.Items.Count(x => x.Type == "Found").ToString();
            lblClaimedCount.Text = SystemData.Items.Count(x => x.Status == "Claimed").ToString();

            dgvRecentReports.DataSource = SystemData.Items
                .OrderByDescending(x => x.Id)
                .Take(5)
                .Select(x => new
                {
                    Num = x.Id,
                    ItemName = x.ItemName,
                    x.Type,
                    x.Location,
                    DateReported = x.DateReported,
                    x.Status
                })
                .ToList();
        }

      
        private void BuildLostFoundFormView()
        {
            pnlFormView = new Panel { Dock = DockStyle.Fill };

            lblFormTitle = new Label
            {
                Text = "Lost and Found Form",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 22),
                Size = new Size(400, 38)
            };

            Label lblSub = new Label
            {
                Text = "Fill in the details of the item.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 60),
                Size = new Size(350, 22)
            };

            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(25, 95),
                Size = new Size(810, 495)
            };

        
            AddLabel(card, "Item Name", 28, 22);
            txtItemName = new TextBox { Font = new Font("Segoe UI", 10.5F), Location = new Point(28, 48), Size = new Size(355, 30) };

            AddLabel(card, "Category", 28, 92);
            cmbCategory = new ComboBox { Font = new Font("Segoe UI", 10.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(28, 118), Size = new Size(355, 30) };
            cmbCategory.Items.AddRange(new[] { "Personal Belongings", "Electronics", "Bags", "IDs & Documents", "Others" });
            cmbCategory.SelectedIndex = 0;

            AddLabel(card, "Location", 28, 162);
            txtLocation = new TextBox { Font = new Font("Segoe UI", 10.5F), Location = new Point(28, 188), Size = new Size(355, 30) };

            AddLabel(card, "Date Reported", 28, 232);
            dtpDateReported = new DateTimePicker { Font = new Font("Segoe UI", 10.5F), Format = DateTimePickerFormat.Short, Location = new Point(28, 258), Size = new Size(355, 30) };


            AddLabel(card, "Type", 425, 22);
            cmbType = new ComboBox { Font = new Font("Segoe UI", 10.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(425, 48), Size = new Size(355, 30) };
            cmbType.Items.AddRange(new[] { "Lost", "Found" });
            cmbType.SelectedIndex = 0;

            AddLabel(card, "Description", 425, 92);
            txtDescription = new TextBox { Font = new Font("Segoe UI", 10.5F), Multiline = true, Location = new Point(425, 118), Size = new Size(355, 100) };

            AddLabel(card, "Status", 425, 232);
            cmbStatus = new ComboBox { Font = new Font("Segoe UI", 10.5F), DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(425, 258), Size = new Size(355, 30) };
            cmbStatus.Items.AddRange(new[] { "Unclaimed", "Claimed" });
            cmbStatus.SelectedIndex = 0;

            btnSubmitItem = new Button
            {
                Text = "✈  Submit",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(28, 350),
                Size = new Size(355, 42),
                Cursor = Cursors.Hand
            };
            btnSubmitItem.FlatAppearance.BorderSize = 0;
            btnSubmitItem.Click += BtnSubmitItem_Click;

            btnResetItem = new Button
            {
                Text = "↻  Reset",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(100, 116, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(425, 350),
                Size = new Size(355, 42),
                Cursor = Cursors.Hand
            };
            btnResetItem.FlatAppearance.BorderSize = 0;
            btnResetItem.Click += (s, e) => ResetForm();

            card.Controls.AddRange(new Control[]
            {
                txtItemName, cmbCategory, txtLocation, dtpDateReported,
                cmbType, txtDescription, cmbStatus, btnSubmitItem, btnResetItem
            });

            pnlFormView.Controls.AddRange(new Control[] { lblFormTitle, lblSub, card });
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(x, y),
                Size = new Size(200, 22)
            });
        }

        private void ResetForm()
        {
            editTargetId = null;
            lblFormTitle.Text = "Lost and Found Form";
            btnSubmitItem.Text = "✈  Submit";
            txtItemName.Clear();
            txtLocation.Clear();
            txtDescription.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            dtpDateReported.Value = DateTime.Now;
        }

        private void BtnSubmitItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text) || string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please fill out Item Name and Location.", "Missing Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (editTargetId == null)
            {
                SystemData.Items.Add(new CampusItem
                {
                    Id = SystemData.GetNextId(),
                    ItemName = txtItemName.Text.Trim(),
                    Category = cmbCategory.SelectedItem.ToString(),
                    Type = cmbType.SelectedItem.ToString(),
                    Location = txtLocation.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    DateReported = dtpDateReported.Value.ToString("yyyy-MM-dd"),
                    Status = cmbStatus.SelectedItem.ToString()
                });
                MessageBox.Show("Item report saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var found = SystemData.Items.FirstOrDefault(x => x.Id == editTargetId.Value);
                if (found != null)
                {
                    found.ItemName = txtItemName.Text.Trim();
                    found.Category = cmbCategory.SelectedItem.ToString();
                    found.Type = cmbType.SelectedItem.ToString();
                    found.Location = txtLocation.Text.Trim();
                    found.Description = txtDescription.Text.Trim();
                    found.DateReported = dtpDateReported.Value.ToString("yyyy-MM-dd");
                    found.Status = cmbStatus.SelectedItem.ToString();
                }
                MessageBox.Show("Item report updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ResetForm();
            NavigateTo("Table");
        }

        
        private void BuildItemTableView()
        {
            pnlTableView = new Panel { Dock = DockStyle.Fill };

            Label lblTitle = new Label
            {
                Text = "Item Table",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 22),
                Size = new Size(300, 38)
            };

            Label lblSub = new Label
            {
                Text = "View and manage all lost and found items.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 60),
                Size = new Size(360, 22)
            };

            txtSearchItem = new TextBox
            {
                Font = new Font("Segoe UI", 10.5F),
                Location = new Point(515, 28),
                Size = new Size(210, 32)
            };
            txtSearchItem.TextChanged += (s, e) => RefreshItemTable(txtSearchItem.Text);

            btnSearchItem = new Button
            {
                Text = "🔍 Search",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(732, 27),
                Size = new Size(103, 33),
                Cursor = Cursors.Hand
            };
            btnSearchItem.FlatAppearance.BorderSize = 0;
            btnSearchItem.Click += (s, e) => RefreshItemTable(txtSearchItem.Text);

            Panel tableBox = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(25, 95),
                Size = new Size(810, 495)
            };

            dgvAllItems = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(778, 430),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };
            StyleGrid(dgvAllItems);
            dgvAllItems.CellClick += DgvAllItems_CellClick;

            lblShowingInfo = new Label
            {
                Text = "Showing items",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(18, 455),
                Size = new Size(400, 25)
            };

            tableBox.Controls.Add(dgvAllItems);
            tableBox.Controls.Add(lblShowingInfo);

            pnlTableView.Controls.AddRange(new Control[] { lblTitle, lblSub, txtSearchItem, btnSearchItem, tableBox });
        }

        private void RefreshItemTable(string query)
        {
            dgvAllItems.Columns.Clear();

            var list = SystemData.Items
                .Where(x => string.IsNullOrWhiteSpace(query) ||
                           x.ItemName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                           x.Category.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                           x.Location.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(x => new
                {
                    x.Id,
                    x.ItemName,
                    x.Category,
                    x.Type,
                    x.Location,
                    x.DateReported,
                    x.Status
                })
                .ToList();

            dgvAllItems.DataSource = list;

            dgvAllItems.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 65
            });

            dgvAllItems.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 75
            });

            lblShowingInfo.Text = $"Showing {list.Count} of {SystemData.Items.Count} items";
        }

        private void DgvAllItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvAllItems.Rows[e.RowIndex].Cells["Id"].Value);

            if (dgvAllItems.Columns[e.ColumnIndex].Name == "Edit")
            {
                var target = SystemData.Items.FirstOrDefault(x => x.Id == id);
                if (target != null)
                {
                    editTargetId = target.Id;
                    lblFormTitle.Text = $"Edit Item #{target.Id}";
                    btnSubmitItem.Text = "💾  Update Item";
                    txtItemName.Text = target.ItemName;
                    cmbCategory.SelectedItem = target.Category;
                    cmbType.SelectedItem = target.Type;
                    txtLocation.Text = target.Location;
                    txtDescription.Text = target.Description;
                    cmbStatus.SelectedItem = target.Status;
                    if (DateTime.TryParse(target.DateReported, out DateTime dt)) dtpDateReported.Value = dt;
                    NavigateTo("Form");
                }
            }
            else if (dgvAllItems.Columns[e.ColumnIndex].Name == "Delete")
            {
                var ans = MessageBox.Show($"Delete Item #{id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ans == DialogResult.Yes)
                {
                    SystemData.Items.RemoveAll(x => x.Id == id);
                    RefreshItemTable(txtSearchItem.Text);
                }
            }
        }

       
        private void BuildAdminPanelView()
        {
            pnlAdminView = new Panel { Dock = DockStyle.Fill };

            Label lblTitle = new Label
            {
                Text = "Admin Panel",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(25, 22),
                Size = new Size(300, 38)
            };

            Label lblSub = new Label
            {
                Text = "Manage system settings and user accounts.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(27, 60),
                Size = new Size(380, 22)
            };

            AddAdminActionCard(pnlAdminView, "👥", "Manage Users", "Add, edit or remove admin\naccounts.", "Manage Users", 25, 105, (s, e) => ShowManageUsersModal());
            AddAdminActionCard(pnlAdminView, "⚙", "System Settings", "Configure system information\nand preferences.", "Settings", 225, 105, (s, e) => ShowSystemSettingsModal());
            AddAdminActionCard(pnlAdminView, "🗄", "Database Backup", "Backup or restore the\ndatabase.", "Backup", 425, 105, (s, e) => BackupItemsCsv());

            Panel pnlInfo = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(625, 105),
                Size = new Size(210, 275)
            };

            Label lblInfoHead = new Label
            {
                Text = "System Information",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(14, 14),
                Size = new Size(180, 25)
            };
            pnlInfo.Controls.Add(lblInfoHead);

            AddInfoRow(pnlInfo, "System Name", 55, out lblInfoSystemName, SystemData.AppName);
            AddInfoRow(pnlInfo, "Version", 92, out lblInfoVersion, SystemData.AppVersion);
            AddInfoRow(pnlInfo, "Database", 129, out lblInfoDbStatus, "● Connected");
            lblInfoDbStatus.ForeColor = Color.FromArgb(25, 135, 84);
            AddInfoRow(pnlInfo, "Logged In As", 166, out lblInfoLoggedUser, SystemData.ActiveUser);
            AddInfoRow(pnlInfo, "Last Login", 203, out lblInfoLastLogin, SystemData.LastLoginTime);

            pnlAdminView.Controls.AddRange(new Control[] { lblTitle, lblSub, pnlInfo });
        }

        private void AddAdminActionCard(Panel parent, string icon, string title, string desc, string btnText, int x, int y, EventHandler onClick)
        {
            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(x, y),
                Size = new Size(188, 275)
            };

            Label lblIcon = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 26F), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(10, 22), Size = new Size(168, 52) };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(10, 82), Size = new Size(168, 25) };
            Label lblDesc = new Label { Text = desc, Font = new Font("Segoe UI", 8.8F), ForeColor = Color.FromArgb(100, 116, 139), TextAlign = ContentAlignment.TopCenter, Location = new Point(10, 114), Size = new Size(168, 45) };

            Button btn = new Button
            {
                Text = btnText,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(18, 205),
                Size = new Size(152, 38),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += onClick;

            card.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblDesc, btn });
            parent.Controls.Add(card);
        }

        private void AddInfoRow(Panel parent, string key, int top, out Label valLbl, string val)
        {
            parent.Controls.Add(new Label
            {
                Text = key,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(14, top),
                Size = new Size(85, 20)
            });

            valLbl = new Label
            {
                Text = val,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(98, top),
                Size = new Size(98, 20)
            };
            parent.Controls.Add(valLbl);
        }

        private void RefreshAdminInfo()
        {
            lblInfoSystemName.Text = SystemData.AppName;
            lblInfoVersion.Text = SystemData.AppVersion;
            lblInfoLoggedUser.Text = SystemData.ActiveUser;
            lblInfoLastLogin.Text = SystemData.LastLoginTime;
        }

        private void ShowManageUsersModal()
        {
            Form modal = new Form { Text = "Manage Users", Size = new Size(380, 320), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
            ListBox lst = new ListBox { Location = new Point(18, 18), Size = new Size(328, 130), Font = new Font("Segoe UI", 10F) };
            Action reload = () =>
            {
                lst.Items.Clear();
                foreach (var a in SystemData.Accounts) lst.Items.Add($"{a.Username} ({a.Role})");
            };
            reload();

            TextBox txtU = new TextBox { Location = new Point(18, 160), Size = new Size(155, 28) };
            TextBox txtP = new TextBox { Location = new Point(191, 160), Size = new Size(155, 28) };

            Button btnAdd = new Button { Text = "Add User", Location = new Point(18, 202), Size = new Size(155, 36), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtU.Text) && !string.IsNullOrWhiteSpace(txtP.Text))
                {
                    SystemData.Accounts.Add(new AdminAccount { Username = txtU.Text.Trim(), Password = txtP.Text.Trim(), Role = "Admin" });
                    txtU.Clear(); txtP.Clear(); reload();
                }
            };

            Button btnRemove = new Button { Text = "Remove", Location = new Point(191, 202), Size = new Size(155, 36), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRemove.Click += (s, e) =>
            {
                if (lst.SelectedIndex > 0) { SystemData.Accounts.RemoveAt(lst.SelectedIndex); reload(); }
                else MessageBox.Show("Primary admin cannot be deleted.");
            };

            modal.Controls.AddRange(new Control[] { lst, txtU, txtP, btnAdd, btnRemove });
            modal.ShowDialog();
        }

        private void ShowSystemSettingsModal()
        {
            Form modal = new Form { Text = "System Settings", Size = new Size(360, 190), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
            Label lbl = new Label { Text = "System Name:", Font = new Font("Segoe UI", 10F, FontStyle.Bold), Location = new Point(18, 18), Size = new Size(150, 22) };
            TextBox txtName = new TextBox { Text = SystemData.AppName, Font = new Font("Segoe UI", 10.5F), Location = new Point(18, 45), Size = new Size(305, 30) };
            Button btnSave = new Button { Text = "Save", Location = new Point(223, 92), Size = new Size(100, 35), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtName.Text))
                {
                    SystemData.AppName = txtName.Text.Trim();
                    RefreshAdminInfo();
                    modal.Close();
                }
            };
            modal.Controls.AddRange(new Control[] { lbl, txtName, btnSave });
            modal.ShowDialog();
        }

        private void BackupItemsCsv()
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = $"CampusFind_Backup_{DateTime.Now:yyyyMMdd}.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var lines = SystemData.Items.Select(x => $"{x.Id},\"{x.ItemName}\",\"{x.Category}\",\"{x.Type}\",\"{x.Location}\",\"{x.DateReported}\",\"{x.Status}\"");
                    File.WriteAllLines(sfd.FileName, new[] { "ID,ItemName,Category,Type,Location,DateReported,Status" }.Concat(lines));
                    MessageBox.Show("Backup exported successfully!", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.RowTemplate.Height = 36;
        }
    }
}
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LOST_AND_FOUND_1
{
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

            // Left Dark Panel
            this.pnlLeft.BackColor = Color.FromArgb(20, 33, 46);
            this.pnlLeft.Dock = DockStyle.Left;
            this.pnlLeft.Size = new Size(340, 560);
            this.pnlLeft.Controls.Add(this.picLogo);
            this.pnlLeft.Controls.Add(this.lblBrand);
            this.pnlLeft.Controls.Add(this.lblSubtitle);
            this.pnlLeft.Controls.Add(this.lblTagline);

            // Logo Canvas
            this.picLogo.Location = new Point(100, 75);
            this.picLogo.Size = new Size(140, 140);
            this.picLogo.BackColor = Color.Transparent;
            this.picLogo.Paint += new PaintEventHandler(this.PicLogo_Paint);

            // Brand Title
            this.lblBrand.Text = "CAMPUS FIND";
            this.lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBrand.ForeColor = Color.White;
            this.lblBrand.TextAlign = ContentAlignment.MiddleCenter;
            this.lblBrand.Location = new Point(10, 225);
            this.lblBrand.Size = new Size(320, 40);

            // Subtitle
            this.lblSubtitle.Text = "Lost and Found Management System";
            this.lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.FromArgb(190, 205, 220);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Location = new Point(10, 265);
            this.lblSubtitle.Size = new Size(320, 25);

            // Bottom Tagline
            this.lblTagline.Text = "Help bring lost items\nback to their owners.";
            this.lblTagline.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.lblTagline.ForeColor = Color.FromArgb(210, 220, 230);
            this.lblTagline.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTagline.Location = new Point(20, 360);
            this.lblTagline.Size = new Size(300, 50);

            // Right Light Panel
            this.pnlRight.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlRight.Dock = DockStyle.Fill;
            this.pnlRight.Controls.Add(this.lblLoginTitle);
            this.pnlRight.Controls.Add(this.lblLoginDesc);
            this.pnlRight.Controls.Add(this.pnlUserBox);
            this.pnlRight.Controls.Add(this.pnlPassBox);
            this.pnlRight.Controls.Add(this.btnLogin);

            // Login Header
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

            // Username Box Container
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

            // Password Box Container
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

            // Login Button
            this.btnLogin.BackColor = Color.FromArgb(13, 110, 253);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Text = "↪  Login";
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Location = new Point(92, 350);
            this.btnLogin.Size = new Size(340, 44);

            // Form1 Settings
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

            // Gumagana kahit lowercase 'admin' o capitalized 'Admin'
            if (user.Equals("admin", StringComparison.OrdinalIgnoreCase) && pass.Equals("admin123", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Login Successful! Welcome, Admin.", "Campus Find", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Bubukas ang B. Dashboard Window
                DashboardWindow dash = new DashboardWindow();
                dash.FormClosed += (s, args) => this.Close();
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // =========================================================================
    // B. DASHBOARD WINDOW (Awtomatikong bubukas pagkatapos mag-login)
    // =========================================================================
    public class DashboardWindow : Form
    {
        public DashboardWindow()
        {
            this.Text = "Campus Find - Dashboard";
            this.ClientSize = new Size(1050, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            BuildDashboard();
        }

        private void BuildDashboard()
        {
            // Left Sidebar
            Panel pnlSidebar = new Panel { BackColor = Color.FromArgb(20, 33, 46), Dock = DockStyle.Left, Width = 220 };

            Label lblLogo = new Label
            {
                Text = "🔍 CAMPUS FIND",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 25),
                Size = new Size(190, 35)
            };
            pnlSidebar.Controls.Add(lblLogo);

            string[] menuItems = { "🏠  Dashboard", "📝  Lost and Found Form", "📋  Item Table", "👤  Admin Panel" };
            int yPos = 85;
            for (int i = 0; i < menuItems.Length; i++)
            {
                Button btnNav = new Button
                {
                    Text = menuItems[i],
                    Font = new Font("Segoe UI", 10F, i == 0 ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = Color.White,
                    BackColor = i == 0 ? Color.FromArgb(13, 110, 253) : Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    Location = new Point(12, yPos),
                    Size = new Size(196, 40),
                    Cursor = Cursors.Hand
                };
                btnNav.FlatAppearance.BorderSize = 0;
                pnlSidebar.Controls.Add(btnNav);
                yPos += 48;
            }

            Button btnLogout = new Button
            {
                Text = "↪  Logout",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(210, 220, 230),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Location = new Point(12, 555),
                Size = new Size(196, 40),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => Application.Restart();
            pnlSidebar.Controls.Add(btnLogout);

            // Header
            Label lblWelcome = new Label
            {
                Text = "Welcome, Admin!",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(245, 22),
                Size = new Size(350, 38)
            };

            Label lblSub = new Label
            {
                Text = "Here's the summary of the system.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(247, 60),
                Size = new Size(350, 22)
            };

            Label lblDate = new Label
            {
                Text = "📅  " + DateTime.Now.ToString("MMMM dd, yyyy\nhh:mm tt"),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(840, 25),
                Size = new Size(180, 45)
            };

            // 4 Summary Cards
            AddSummaryCard("Total Items", "25", Color.FromArgb(37, 99, 235), 245, 105);
            AddSummaryCard("Lost Items", "10", Color.FromArgb(220, 53, 69), 440, 105);
            AddSummaryCard("Found Items", "15", Color.FromArgb(25, 135, 84), 635, 105);
            AddSummaryCard("Claimed Items", "8", Color.FromArgb(111, 66, 193), 830, 105);

            // Recent Reports Section
            Panel pnlTableContainer = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(245, 235),
                Size = new Size(775, 355)
            };

            Label lblRecent = new Label
            {
                Text = "Recent Reports",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(18, 15),
                Size = new Size(200, 28)
            };
            pnlTableContainer.Controls.Add(lblRecent);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(18, 52),
                Size = new Size(738, 285),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.RowTemplate.Height = 38;

            dgv.Columns.Add("Num", "#");
            dgv.Columns.Add("ItemName", "Item Name");
            dgv.Columns.Add("Type", "Type");
            dgv.Columns.Add("Location", "Location");
            dgv.Columns.Add("DateReported", "Date Reported");
            dgv.Columns.Add("Status", "Status");

            dgv.Columns[0].Width = 40;
            dgv.Rows.Add("1", "Wallet", "Found", "Library", "2026-10-16", "Unclaimed");
            dgv.Rows.Add("2", "Phone", "Lost", "Engineering Bldg.", "2026-10-15", "Unclaimed");
            dgv.Rows.Add("3", "ID Card", "Found", "Cafeteria", "2026-10-14", "Claimed");
            dgv.Rows.Add("4", "Backpack", "Lost", "Main Gate", "2026-10-13", "Unclaimed");
            dgv.Rows.Add("5", "Headphones", "Found", "Library", "2026-10-12", "Unclaimed");

            pnlTableContainer.Controls.Add(dgv);

            this.Controls.Add(pnlSidebar);
            this.Controls.Add(lblWelcome);
            this.Controls.Add(lblSub);
            this.Controls.Add(lblDate);
            this.Controls.Add(pnlTableContainer);
        }

        private void AddSummaryCard(string title, string count, Color bg, int x, int y)
        {
            Panel card = new Panel
            {
                BackColor = bg,
                Location = new Point(x, y),
                Size = new Size(185, 105)
            };

            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 38),
                Size = new Size(155, 22)
            };

            Label lblC = new Label
            {
                Text = count,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(13, 60),
                Size = new Size(155, 38)
            };

            card.Controls.Add(lblT);
            card.Controls.Add(lblC);
            this.Controls.Add(card);
        }
    }
}
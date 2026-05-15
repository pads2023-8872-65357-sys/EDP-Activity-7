using System;
using System.Drawing;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
    public class LoginForm : Form
    {
        // ── Theme ────────────────────────────────────────────────────
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color NavyMid = Color.FromArgb(15, 40, 100);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color GoldLight = Color.FromArgb(240, 210, 90);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);
        private readonly Color TextGray = Color.FromArgb(80, 80, 100);

        // ── Currently logged-in user (set after successful login) ────
        public static SystemUser? CurrentUser { get; private set; }

        private Panel leftPanel = null!;
        private Label lblTitle = null!;
        private Label lblSub = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
        private Label lblError = null!;

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "BookRent — Login";
            Size = new Size(860, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Cream;
            Font = new Font("Segoe UI", 9f);

            // ── Left panel ───────────────────────────────────────────
            leftPanel = new Panel
            {
                Size = new Size(360, 540),
                Location = new Point(0, 0),
                BackColor = NavyDark
            };

            lblTitle = new Label
            {
                Text = "📚 BookRent",
                ForeColor = Gold,
                Font = new Font("Georgia", 26f, FontStyle.Bold | FontStyle.Italic),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblSub = new Label
            {
                Text = "Book Rental\nInformation System",
                ForeColor = Color.FromArgb(180, 195, 230),
                Font = new Font("Segoe UI", 12f),
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            leftPanel.Controls.Add(lblTitle);
            leftPanel.Controls.Add(lblSub);
            leftPanel.Resize += (s, e) => CenterLeft();
            CenterLeft();
            Controls.Add(leftPanel);

            // ── Right panel ──────────────────────────────────────────
            var right = new Panel
            {
                Size = new Size(500, 540),
                Location = new Point(360, 0),
                BackColor = Cream
            };

            right.Controls.Add(MkLabel("Welcome Back",
                new Font("Georgia", 22f, FontStyle.Bold), NavyDark,
                new Point(60, 75)));

            right.Controls.Add(MkLabel("Sign in to your account",
                new Font("Segoe UI", 10f), TextGray,
                new Point(60, 118)));

            right.Controls.Add(MkSmallLabel("USERNAME", new Point(60, 172)));
            var userBox = CreateInputPanel(60, 192, out txtUser);

            right.Controls.Add(MkSmallLabel("PASSWORD", new Point(60, 262)));
            var passBox = CreateInputPanel(60, 282, out txtPass);
            txtPass.UseSystemPasswordChar = true;

            btnLogin = new Button
            {
                Text = "SIGN IN",
                Size = new Size(375, 48),
                Location = new Point(60, 358),
                FlatStyle = FlatStyle.Flat,
                BackColor = NavyDark,
                ForeColor = Gold,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = NavyMid;
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = NavyDark;

            // Press Enter in password box → login
            txtPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(null, null!); };

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(60, 415)
            };

            var lnkForgot = new LinkLabel
            {
                Text = "Forgot Password?",
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(60, 436),
                LinkColor = Gold
            };
            lnkForgot.LinkClicked += (s, e) => new PasswordRecoveryForm().ShowDialog(this);

            // Debug button (for troubleshooting)
            var btnDebug = new Button
            {
                Text = "Debug",
                Size = new Size(60, 20),
                Location = new Point(420, 438),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(150, 150, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 7f),
                Cursor = Cursors.Hand
            };
            btnDebug.FlatAppearance.BorderSize = 0;
            btnDebug.Click += (s, e) => new DatabaseDebugForm().ShowDialog(this);

            right.Controls.AddRange(new Control[]
            {
                userBox, passBox, btnLogin, lblError, lnkForgot, btnDebug
            });
            Controls.Add(right);
        }

        // ── Helpers ──────────────────────────────────────────────────
        private void CenterLeft()
        {
            int h = lblTitle.Height + 10 + lblSub.Height;
            int y = (leftPanel.Height - h) / 2;
            lblTitle.Left = (leftPanel.Width - lblTitle.Width) / 2;
            lblTitle.Top = y;
            lblSub.Left = (leftPanel.Width - lblSub.Width) / 2;
            lblSub.Top = lblTitle.Bottom + 10;
        }

        private static Label MkLabel(string text, Font font, Color color, Point loc)
            => new Label { Text = text, Font = font, ForeColor = color, AutoSize = true, Location = loc };

        private static Label MkSmallLabel(string text, Point loc)
            => new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 140),
                AutoSize = true,
                Location = loc
            };

        private static Panel CreateInputPanel(int x, int y, out TextBox txt)
        {
            var p = new Panel
            {
                Size = new Size(375, 44),
                Location = new Point(x, y),
                BackColor = Color.White
            };
            p.Paint += (s, e) =>
                ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle,
                    Color.FromArgb(200, 205, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 205, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 205, 220), 1, ButtonBorderStyle.Solid,
                    Color.FromArgb(200, 205, 220), 1, ButtonBorderStyle.Solid);

            txt = new TextBox
            {
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.None,
                Location = new Point(14, 12),
                Size = new Size(345, 22),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 50)
            };
            p.Controls.Add(txt);
            return p;
        }

        // ── Login logic ──────────────────────────────────────────────
        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            try
            {
                var account = UserRepository.Authenticate(user, pass);
                if (account == null)
                {
                    lblError.Text = "Invalid username or password, or account is inactive.";
                    txtPass.Clear();
                    txtPass.Focus();
                    return;
                }

                CurrentUser = account;
                Hide();
                var dash = new DashboardForm();
                dash.FormClosed += (_, _) => Close();
                dash.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message,
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
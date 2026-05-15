using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
    public class PasswordRecoveryForm : Form
    {
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);

        private int step = 1;
        private SystemUser? _user;         
        private string _code = "";     

        private Panel panelStep1 = null!;
        private Panel panelStep2 = null!;
        private Panel panelStep3 = null!;
        private Panel stepBar = null!;

        public PasswordRecoveryForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "Password Recovery";
            Size = new Size(480, 510);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Cream;

            // Header
            var header = new Panel { Size = new Size(480, 100), Location = new Point(0, 0), BackColor = NavyDark };
            header.Controls.Add(new Label
            {
                Text = "Password Recovery",
                Font = new Font("Georgia", 16f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(30, 22),
                BackColor = Color.Transparent
            });
            header.Controls.Add(new Label
            {
                Text = "Reset your account password",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(160, 175, 210),
                AutoSize = true,
                Location = new Point(30, 56),
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            // Step bar
            stepBar = new Panel { Size = new Size(480, 50), Location = new Point(0, 100), BackColor = Color.FromArgb(245, 243, 235) };
            stepBar.Paint += (s, e) => DrawSteps(e.Graphics);
            Controls.Add(stepBar);

            panelStep1 = BuildStep1(); panelStep1.Location = new Point(0, 150); Controls.Add(panelStep1);
            panelStep2 = BuildStep2(); panelStep2.Location = new Point(0, 150); panelStep2.Visible = false; Controls.Add(panelStep2);
            panelStep3 = BuildStep3(); panelStep3.Location = new Point(0, 150); panelStep3.Visible = false; Controls.Add(panelStep3);
        }

        private void DrawSteps(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            string[] steps = { "1. Verify Email", "2. Enter Code", "3. New Password" };
            int x = 40;
            for (int i = 0; i < 3; i++)
            {
                bool active = i + 1 == step;
                bool done = i + 1 < step;
                Color c = done ? Color.FromArgb(50, 180, 100)
                        : active ? NavyDark
                        : Color.FromArgb(180, 185, 200);
                using var br = new SolidBrush(c);
                g.FillEllipse(br, x, 13, 24, 24);
                string num = done ? "✓" : (i + 1).ToString();
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var wbr = new SolidBrush(Color.White);
                g.DrawString(num, new Font("Segoe UI", 8f, FontStyle.Bold), wbr, new RectangleF(x, 13, 24, 24), sf);
                using var tbr = new SolidBrush(active ? NavyDark : Color.FromArgb(130, 135, 150));
                g.DrawString(steps[i], new Font("Segoe UI", 8f, active ? FontStyle.Bold : FontStyle.Regular), tbr, x + 28, 20);
                if (i < 2)
                {
                    using var lp = new Pen(Color.FromArgb(200, 205, 215), 1);
                    g.DrawLine(lp, x + 90, 25, x + 110, 25);
                }
                x += 145;
            }
        }

        // ── Step 1: Enter email ──────────────────────────────────────
        private Panel BuildStep1()
        {
            var p = new Panel { Size = new Size(480, 340), BackColor = Cream };

            p.Controls.Add(MkInfo("Enter your registered email address.\nA verification code will be shown."));

            p.Controls.Add(MkSmLbl("EMAIL ADDRESS", new Point(50, 95)));
            var txtEmail = new TextBox { Location = new Point(50, 115), Size = new Size(375, 28), Font = new Font("Segoe UI", 10.5f), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(txtEmail);

            var lblStatus = new Label { AutoSize = true, Location = new Point(50, 152), Font = new Font("Segoe UI", 9f), ForeColor = Color.Firebrick };
            p.Controls.Add(lblStatus);

            var btn = MkBtn("SEND VERIFICATION CODE", 50, 185);
            btn.Click += (s, e) =>
            {
                lblStatus.ForeColor = Color.Firebrick;
                string email = txtEmail.Text.Trim();
                if (!email.Contains("@")) { lblStatus.Text = "Please enter a valid email."; return; }

                try
                {
                    _user = UserRepository.FindByEmail(email);
                    if (_user == null) { lblStatus.Text = "No account found with that email."; return; }

                    _code = new Random().Next(100000, 999999).ToString();
                    MessageBox.Show(
                        $"Verification code for {email}:\n\n  {_code}\n",
                        "Code Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    step = 2;
                    panelStep1.Visible = false;
                    panelStep2.Visible = true;
                    stepBar.Invalidate();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("DB error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            p.Controls.Add(btn);
            return p;
        }

        // ── Step 2: Verify code ──────────────────────────────────────
        private Panel BuildStep2()
        {
            var p = new Panel { Size = new Size(480, 340), BackColor = Cream };
            p.Controls.Add(MkInfo("Enter the 6-digit code shown in the demo dialog."));

            p.Controls.Add(MkSmLbl("VERIFICATION CODE", new Point(50, 95)));
            var txtCode = new TextBox
            {
                Location = new Point(50, 115),
                Size = new Size(375, 38),
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center,
                MaxLength = 6
            };
            p.Controls.Add(txtCode);

            var lblErr = new Label { AutoSize = true, Location = new Point(50, 162), Font = new Font("Segoe UI", 9f), ForeColor = Color.Firebrick };
            p.Controls.Add(lblErr);

            var btn = MkBtn("VERIFY CODE", 50, 190);
            btn.Click += (s, e) =>
            {
                if (txtCode.Text.Trim() != _code) { lblErr.Text = "Incorrect code. Try again."; return; }
                step = 3;
                panelStep2.Visible = false;
                panelStep3.Visible = true;
                stepBar.Invalidate();
            };
            p.Controls.Add(btn);
            return p;
        }

        // ── Step 3: New password ─────────────────────────────────────
        private Panel BuildStep3()
        {
            var p = new Panel { Size = new Size(480, 340), BackColor = Cream };
            p.Controls.Add(MkInfo("Create your new password (min. 6 characters)."));

            p.Controls.Add(MkSmLbl("NEW PASSWORD", new Point(50, 85)));
            var txtNew = new TextBox { Location = new Point(50, 105), Size = new Size(375, 28), Font = new Font("Segoe UI", 10.5f), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };
            p.Controls.Add(txtNew);

            p.Controls.Add(MkSmLbl("CONFIRM PASSWORD", new Point(50, 148)));
            var txtConf = new TextBox { Location = new Point(50, 168), Size = new Size(375, 28), Font = new Font("Segoe UI", 10.5f), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };
            p.Controls.Add(txtConf);

            var lblErr = new Label { AutoSize = true, Location = new Point(50, 205), Font = new Font("Segoe UI", 9f), ForeColor = Color.Firebrick };
            p.Controls.Add(lblErr);

            var btn = MkBtn("RESET PASSWORD", 50, 225);
            btn.Click += (s, e) =>
            {
                if (txtNew.Text.Length < 6) { lblErr.Text = "Password must be at least 6 characters."; return; }
                if (txtNew.Text != txtConf.Text) { lblErr.Text = "Passwords do not match."; return; }

                try
                {
                    UserRepository.UpdatePassword(_user!.UserId, txtNew.Text);
                    MessageBox.Show("Password reset successfully!\nYou may now log in.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("DB error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            p.Controls.Add(btn);
            return p;
        }

        // ── UI helpers ───────────────────────────────────────────────
        private Label MkInfo(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(80, 80, 100),
            AutoSize = true,
            Location = new Point(50, 25)
        };

        private static Label MkSmLbl(string text, Point loc) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 110, 140),
            AutoSize = true,
            Location = loc
        };

        private Button MkBtn(string text, int x, int y)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(375, 45),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = NavyDark,
                ForeColor = Gold,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(15, 40, 100);
            b.MouseLeave += (s, e) => b.BackColor = NavyDark;
            return b;
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
    // ════════════════════════════════════════════════════════════════════════
    //  UserManagementForm  — list, search, add, edit, activate/deactivate
    // ════════════════════════════════════════════════════════════════════════
    public partial class UserManagementForm : Form
    {
        private readonly Color Navy = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Bg = Color.FromArgb(235, 238, 248);

        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public UserManagementForm()
        {
            InitializeComponents();
            LoadUsers();
        }

        private void InitializeComponents()
        {
            Text = "User Management";
            Size = new Size(1020, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Bg;
            Font = new Font("Segoe UI", 9F);

            // Header
            var header = new Panel { Size = new Size(1020, 65), Location = new Point(0, 0), BackColor = Navy };
            header.Controls.Add(new Label
            {
                Text = "👤  User Management",
                ForeColor = Gold,
                Font = new Font("Georgia", 14f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18),
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            // Toolbar
            var bar = new Panel { Size = new Size(1020, 56), Location = new Point(0, 65), BackColor = Color.White };

            txtSearch = new TextBox
            {
                Location = new Point(20, 14),
                Size = new Size(260, 26),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍  Search users..."
            };
            txtSearch.TextChanged += (s, e) => LoadUsers(txtSearch.Text);
            bar.Controls.Add(txtSearch);

            var btnAdd = MkBtn("➕  Add User", 330, Color.FromArgb(40, 170, 110));
            var btnEdit = MkBtn("✏️  Edit", 450, Color.FromArgb(67, 97, 238));
            var btnAct = MkBtn("✅  Activate", 560, Color.FromArgb(21, 128, 61));
            var btnDact = MkBtn("🚫  Deactivate", 675, Color.FromArgb(160, 100, 20));
            var btnDel = MkBtn("🗑️  Delete", 795, Color.FromArgb(210, 70, 70));
            var btnRef = MkBtn("🔄  Refresh", 910, Color.FromArgb(100, 110, 140));

            btnAdd.Click += (s, e) => { new AddEditUserForm(null).ShowDialog(this); LoadUsers(); };
            btnEdit.Click += (s, e) => EditSelected();
            btnAct.Click += (s, e) => ToggleStatus(true);
            btnDact.Click += (s, e) => ToggleStatus(false);
            btnDel.Click += (s, e) => DeleteSelected();
            btnRef.Click += (s, e) => LoadUsers(txtSearch.Text);

            bar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnAct, btnDact, btnDel, btnRef });
            Controls.Add(bar);

            // Grid
            dgv = new DataGridView
            {
                Location = new Point(0, 121),
                Size = new Size(1020, 539),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9.5f),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 36 }
            };
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 228, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Navy;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", FillWeight = 30 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUname", HeaderText = "Username", FillWeight = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFull", HeaderText = "Full Name", FillWeight = 160 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEmail", HeaderText = "Email", FillWeight = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPhone", HeaderText = "Phone", FillWeight = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRole", HeaderText = "Role", FillWeight = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Status", FillWeight = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCreated", HeaderText = "Created", FillWeight = 110 });

            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
            Controls.Add(dgv);
        }

        // ── Load / filter ────────────────────────────────────────────
        private void LoadUsers(string filter = "")
        {
            dgv.Rows.Clear();
            try
            {
                var users = UserRepository.GetAll(filter);
                foreach (var u in users)
                {
                    int r = dgv.Rows.Add(
                        u.UserId, u.Username, u.FullName, u.Email,
                        u.Phone, u.Role, u.StatusLabel,
                        u.CreatedAt.ToString("MM/dd/yyyy"));

                    dgv.Rows[r].Tag = u.UserId;
                    var statusCell = dgv.Rows[r].Cells["colStatus"];
                    statusCell.Style.ForeColor = u.IsActive
                        ? Color.FromArgb(40, 160, 90)
                        : Color.FromArgb(200, 60, 60);
                    statusCell.Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users:\n" + ex.Message, "DB Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? SelectedId()
        {
            if (dgv.SelectedRows.Count == 0) return null;
            return (int)dgv.SelectedRows[0].Tag!;
        }

        private void EditSelected()
        {
            var id = SelectedId();
            if (id == null) { Info("Please select a user to edit."); return; }
            var u = UserRepository.GetById(id.Value);
            if (u != null) { new AddEditUserForm(u).ShowDialog(this); LoadUsers(txtSearch.Text); }
        }

        private void ToggleStatus(bool activate)
        {
            var id = SelectedId();
            if (id == null) { Info("Please select a user."); return; }

            // Prevent deactivating yourself
            if (!activate && id == LoginForm.CurrentUser?.UserId)
            {
                MessageBox.Show("You cannot deactivate your own account.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = activate ? "activate" : "deactivate";
            if (MessageBox.Show($"Are you sure you want to {action} this account?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserRepository.SetStatus(id.Value, activate);
                LoadUsers(txtSearch.Text);
            }
        }

        private void DeleteSelected()
        {
            var id = SelectedId();
            if (id == null) { Info("Please select a user to delete."); return; }

            if (id == LoginForm.CurrentUser?.UserId)
            {
                MessageBox.Show("You cannot delete your own account.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Permanently delete this user account?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                UserRepository.Delete(id.Value);
                LoadUsers(txtSearch.Text);
            }
        }

        private static void Info(string msg) =>
            MessageBox.Show(msg, "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private static Button MkBtn(string text, int x, Color color)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(105, 30),
                Location = new Point(x, 13),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    //  AddEditUserForm  — add a new account OR edit/update an existing one
    // ════════════════════════════════════════════════════════════════════════
    public class AddEditUserForm : Form
    {
        private readonly Color Navy = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);

        private readonly SystemUser? _user;
        private TextBox txtUsername = null!, txtFullName = null!,
                         txtEmail = null!, txtPhone = null!,
                         txtPassword = null!, txtConfirm = null!;
        private ComboBox cboRole = null!;
        private CheckBox chkActive = null!;

        public AddEditUserForm(SystemUser? user)
        {
            _user = user;
            InitializeComponents();
            if (user != null) Populate();
        }

        private void InitializeComponents()
        {
            bool isEdit = _user != null;
            Text = isEdit ? "Edit User Account" : "Add New User";
            Size = new Size(500, isEdit ? 580 : 650);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Cream;

            var header = new Panel { Size = new Size(500, 65), Location = new Point(0, 0), BackColor = Navy };
            header.Controls.Add(new Label
            {
                Text = isEdit ? "✏️  Edit User Account" : "➕  Add New User",
                Font = new Font("Georgia", 13f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(20, 18),
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            int y = 80;

            // Username (disabled when editing)
            AddFieldLabel("USERNAME *", 30, y); y += 20;
            txtUsername = AddTextBox(30, y); y += 50;
            if (isEdit) { txtUsername.ReadOnly = true; txtUsername.BackColor = Color.FromArgb(240, 240, 245); }

            // Full name
            AddFieldLabel("FULL NAME *", 30, y); y += 20;
            txtFullName = AddTextBox(30, y); y += 50;

            // Email
            AddFieldLabel("EMAIL *", 30, y); y += 20;
            txtEmail = AddTextBox(30, y); y += 50;

            // Phone
            AddFieldLabel("PHONE", 30, y); y += 20;
            txtPhone = AddTextBox(30, y); y += 50;

            // Role
            AddFieldLabel("ROLE *", 30, y); y += 20;
            cboRole = new ComboBox
            {
                Location = new Point(30, y),
                Size = new Size(420, 28),
                Font = new Font("Segoe UI", 10.5f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboRole.Items.AddRange(new object[] { "admin", "staff" });
            cboRole.SelectedIndex = 1;
            Controls.Add(cboRole); y += 50;

            // Password (shown always on add; optional on edit)
            if (!isEdit)
            {
                AddFieldLabel("PASSWORD *", 30, y); y += 20;
                txtPassword = AddTextBox(30, y, true); y += 50;
                AddFieldLabel("CONFIRM PASSWORD *", 30, y); y += 20;
                txtConfirm = AddTextBox(30, y, true); y += 50;
            }
            else
            {
                AddFieldLabel("NEW PASSWORD (leave blank to keep current)", 30, y); y += 20;
                txtPassword = AddTextBox(30, y, true); y += 50;
            }

            // Active checkbox
            chkActive = new CheckBox
            {
                Text = "Account is Active",
                Location = new Point(30, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f),
                ForeColor = Navy,
                Checked = true
            };
            Controls.Add(chkActive); y += 40;

            // Buttons
            var btnSave = new Button
            {
                Text = isEdit ? "💾  Save Changes" : "➕  Create Account",
                Size = new Size(200, 42),
                Location = new Point(30, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Navy,
                ForeColor = Gold,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            Controls.Add(btnSave);

            var btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(120, 42),
                Location = new Point(245, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 232, 240),
                ForeColor = Color.FromArgb(80, 80, 100),
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => Close();
            Controls.Add(btnCancel);

            // Adjust form height to content
            ClientSize = new Size(480, y + 60);
        }

        private void AddFieldLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 110, 140),
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        private TextBox AddTextBox(int x, int y, bool pwd = false)
        {
            var t = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(420, 28),
                Font = new Font("Segoe UI", 10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = pwd
            };
            Controls.Add(t);
            return t;
        }

        private void Populate()
        {
            txtUsername.Text = _user!.Username;
            txtFullName.Text = _user.FullName;
            txtEmail.Text = _user.Email;
            txtPhone.Text = _user.Phone;
            cboRole.SelectedItem = _user.Role;
            chkActive.Checked = _user.IsActive;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            // ── Validation ───────────────────────────────────────────
            string uname = txtUsername.Text.Trim();
            string full = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string role = cboRole.SelectedItem?.ToString() ?? "staff";
            string pwd = txtPassword.Text;
            bool active = chkActive.Checked;

            if (string.IsNullOrEmpty(uname) || string.IsNullOrEmpty(full) || string.IsNullOrEmpty(email))
            { Warn("Username, Full Name, and Email are required."); return; }

            if (!email.Contains("@") || !email.Contains("."))
            { Warn("Please enter a valid email address."); return; }

            bool isEdit = _user != null;

            if (!isEdit && string.IsNullOrEmpty(pwd))
            { Warn("Password is required for new accounts."); return; }

            if (!isEdit && pwd.Length < 6)
            { Warn("Password must be at least 6 characters."); return; }

            if (!isEdit && pwd != txtConfirm.Text)
            { Warn("Passwords do not match."); return; }

            if (!string.IsNullOrEmpty(pwd) && pwd.Length < 6)
            { Warn("Password must be at least 6 characters."); return; }

            try
            {
                int excludeId = _user?.UserId ?? 0;

                if (UserRepository.UsernameExists(uname, excludeId))
                { Warn("That username is already taken."); return; }

                if (UserRepository.EmailExists(email, excludeId))
                { Warn("That email is already registered."); return; }

                if (isEdit)
                {
                    // Update profile
                    _user!.FullName = full;
                    _user.Email = email;
                    _user.Phone = phone;
                    _user.Role = role;
                    UserRepository.UpdateProfile(_user);

                    // Change password only if provided
                    if (!string.IsNullOrEmpty(pwd))
                        UserRepository.UpdatePassword(_user.UserId, pwd);

                    // Toggle status
                    UserRepository.SetStatus(_user.UserId, active);

                    MessageBox.Show("Account updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var newUser = new SystemUser
                    {
                        Username = uname,
                        PasswordHash = UserRepository.HashPassword(pwd),
                        FullName = full,
                        Email = email,
                        Phone = phone,
                        Role = role,
                        IsActive = active
                    };
                    UserRepository.Add(newUser);
                    MessageBox.Show("Account created successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Warn(string msg) =>
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
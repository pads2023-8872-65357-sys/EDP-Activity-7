using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
    public class DashboardForm : Form
    {
        private readonly Color Navy = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Bg = Color.FromArgb(235, 238, 248);

        private Panel sidebar = null!;
        private Panel content = null!;
        private FlowLayoutPanel cardsPanel = null!;
        private DataGridView dgv = null!;
        private Label lblTotalSales = null!;

        public DashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            Text = "BookRent - Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1250, 720);
            MinimumSize = new Size(1100, 650);
            BackColor = Bg;
            Font = new Font("Segoe UI", 9F);

            content = new Panel { Dock = DockStyle.Fill, BackColor = Bg, Padding = new Padding(24) };
            Controls.Add(content);

            sidebar = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Navy };
            Controls.Add(sidebar);

            sidebar.Controls.Add(new Label
            {
                Text = "📚",
                ForeColor = Gold,
                Font = new Font("Segoe UI Emoji", 28F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(65, 18)
            });

            AddNavButton("Dashboard", 90, LoadDashboard);
            AddNavButton("Book Inventory", 140, () => { new BookInventoryForm().ShowDialog(); LoadDashboard(); });
            AddNavButton("Borrower History", 190, () => { new BorrowerHistoryReportForm().ShowDialog(); LoadDashboard(); });
            AddNavButton("Sales Report", 240, () => { new SalesForm().ShowDialog(); LoadDashboard(); });
            AddNavButton("User Management", 290, () => { new UserManagementForm().ShowDialog(); LoadDashboard(); });
            AddNavButton("About", 340, () => new AboutForm().ShowDialog());
            AddNavButton("Logout", 600, Logout);
        }

        private void AddNavButton(string text, int top, Action action)
        {
            var btn = new Button
            {
                Text = text,
                Width = sidebar.Width,
                Height = 44,
                Location = new Point(0, top),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => action();
            sidebar.Controls.Add(btn);
        }

        private void LoadDashboard()
        {
            content.Controls.Clear();

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Bg
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.Controls.Add(layout);

            layout.Controls.Add(new Label
            {
                Text = "Dashboard",
                Font = new Font("Georgia", 18F, FontStyle.Bold),
                ForeColor = Navy,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            }, 0, 0);

            layout.Controls.Add(new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy"),
                ForeColor = Color.DimGray,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 14)
            }, 0, 1);

            cardsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true, Margin = new Padding(0, 0, 0, 16) };
            layout.Controls.Add(cardsPanel, 0, 2);
            AddStatCards();

            layout.Controls.Add(BuildTableSection(), 0, 3);
            LoadGridData();
        }

        private Control BuildTableSection()
        {
            var section = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Bg, Padding = new Padding(0) };
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            section.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            section.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            section.Controls.Add(new Label
            {
                Text = "Recent Sales",
                Font = new Font("Georgia", 16F, FontStyle.Bold),
                ForeColor = Navy,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            dgv = BuildGrid();
            section.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0), Controls = { dgv } }, 0, 1);

            lblTotalSales = new Label
            {
                Text = "Total Sales: ₱0.00",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.SeaGreen,
                TextAlign = ContentAlignment.MiddleRight
            };
            section.Controls.Add(lblTotalSales, 0, 2);
            return section;
        }

        private void AddStatCards()
        {
            cardsPanel.Controls.Clear();
            DataStore.Reload();
            cardsPanel.Controls.Add(MakeCard("Total Books", DataStore.Books.Count.ToString()));
            cardsPanel.Controls.Add(MakeCard("Available", DataStore.Books.Sum(b => b.AvailableCopies).ToString()));
            cardsPanel.Controls.Add(MakeCard("Rented", DataStore.Rentals.Count(r => r.Status == "Rented").ToString()));
            cardsPanel.Controls.Add(MakeCard("Overdue", DataStore.Rentals.Count(r => r.Status == "Overdue").ToString()));
            cardsPanel.Controls.Add(MakeCard("Revenue", $"₱{DataStore.Rentals.Sum(r => r.RentalAmount):N2}"));
        }

        private Panel MakeCard(string label, string value)
        {
            var panel = new Panel { Size = new Size(170, 86), BackColor = Color.White, Margin = new Padding(0, 0, 12, 0), BorderStyle = BorderStyle.FixedSingle };
            panel.Controls.Add(new Label { Text = value, Font = new Font("Georgia", 16F, FontStyle.Bold), ForeColor = Navy, AutoSize = true, Location = new Point(15, 16) });
            panel.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 9F), ForeColor = Color.DimGray, AutoSize = true, Location = new Point(15, 50) });
            return panel;
        }

        private DataGridView BuildGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AutoGenerateColumns = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 233, 242)
            };
            grid.EnableHeadersVisualStyles = false;
            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 228, 255);
            grid.DefaultCellStyle.SelectionForeColor = Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;

            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "No", HeaderText = "No.", FillWeight = 35f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "SaleId", HeaderText = "Sale ID", FillWeight = 80f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "BookTitle", HeaderText = "Book Title", FillWeight = 150f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Borrower", HeaderText = "Borrower", FillWeight = 130f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "RentDate", HeaderText = "Rent Date", FillWeight = 85f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "DueDate", HeaderText = "Due Date", FillWeight = 85f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", FillWeight = 75f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Items", HeaderText = "No. of Items", FillWeight = 80f });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Amount", HeaderText = "Amount (₱)", MinimumWidth = 105, FillWeight = 100f, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight } });
            return grid;
        }

        private void LoadGridData(string keyword = "")
        {
            if (dgv == null) return;
            DataStore.Reload();
            dgv.Rows.Clear();

            var rentals = DataStore.Rentals.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string search = keyword.ToLower();
                rentals = rentals.Where(r => r.BookTitle.ToLower().Contains(search) || r.BorrowerName.ToLower().Contains(search) || r.Status.ToLower().Contains(search));
            }

            int no = 1;
            decimal totalSales = 0;
            foreach (var r in rentals)
            {
                totalSales += r.RentalAmount;
                dgv.Rows.Add(no, $"SALE-{no:0000}", (r.BookTitle ?? "").Trim(), (r.BorrowerName ?? "").Trim(), r.RentDate.ToString("MM/dd/yyyy"), r.DueDate.ToString("MM/dd/yyyy"), (r.Status ?? "").Trim(), 1, r.RentalAmount);
                no++;
            }

            lblTotalSales.Text = $"Total Sales: ₱{totalSales:N2}";
            dgv.ClearSelection();
        }

        private void Logout()
        {
            if (MessageBox.Show("Logout?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Hide();
                var login = new LoginForm();
                login.FormClosed += (_, _) => Close();
                login.Show();
            }
        }
    }
}

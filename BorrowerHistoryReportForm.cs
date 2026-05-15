using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using bookrent;

namespace bookrent.Forms
{
    public class BorrowerHistoryReportForm : Form
    {
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Bg = Color.FromArgb(240, 243, 250);

        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private Label lblCount = null!;
        private Label lblFines = null!;

        public BorrowerHistoryReportForm()
        {
            InitializeComponents();
            LoadRentals();
        }

        private void InitializeComponents()
        {
            Text = "Borrower History Report";
            ClientSize = new Size(1450, 720);
            MinimumSize = new Size(1320, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Bg;
            Font = new Font("Segoe UI", 9F);

            var header = new Panel { Size = new Size(1450, 70), Location = new Point(0, 0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = NavyDark };
            header.Controls.Add(new Label
            {
                Text = "📋  Borrower History Report",
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            var toolbar = new Panel { Size = new Size(1450, 60), Location = new Point(0, 70), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.White };
            txtSearch = new TextBox
            {
                Location = new Point(20, 17),
                Size = new Size(280, 26),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Search history..."
            };
            txtSearch.TextChanged += (_, _) => FilterRows();

            var btnAdd = MakeToolButton("➕ Add Rental", 320, Color.FromArgb(40, 170, 110));
            btnAdd.Click += (_, _) => { new AddRentalForm().ShowDialog(); LoadRentals(); };

            var btnEdit = MakeToolButton("✏️ Edit", 480, Color.FromArgb(67, 97, 238));
            btnEdit.Click += (_, _) => EditSelected();

            var btnDelete = MakeToolButton("🗑️ Delete", 640, Color.FromArgb(210, 70, 70));
            btnDelete.Click += (_, _) => DeleteSelected();

            var btnExcel = MakeToolButton("📤 Export Excel", 800, Color.FromArgb(21, 128, 61));
            btnExcel.Click += (_, _) => ExportToExcel();

            var btnRefresh = MakeToolButton("🔄 Refresh", 960, Color.FromArgb(100, 110, 140));
            btnRefresh.Click += (_, _) => { txtSearch.Clear(); LoadRentals(); };

            lblCount = new Label
            {
                Text = "Total Rentals: 0",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = NavyDark,
                AutoSize = true,
                Location = new Point(1120, 14)
            };

            lblFines = new Label
            {
                Text = "Total Fines: ₱0.00",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 60, 60),
                AutoSize = true,
                Location = new Point(1120, 36)
            };

            toolbar.Controls.AddRange(new Control[] { txtSearch, btnAdd, btnEdit, btnDelete, btnExcel, btnRefresh, lblCount, lblFines });
            Controls.Add(toolbar);

            dgv = new DataGridView
            {
                Location = new Point(0, 130),
                Size = new Size(1450, 540),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9.5F),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 233, 242)
            };
            ApplyGridStyle(dgv);

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "Rental ID", FillWeight = 55f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBorrowerName", HeaderText = "Borrower Name", FillWeight = 110f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colContact", HeaderText = "Contact", FillWeight = 100f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBook", HeaderText = "Book Title", FillWeight = 145f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colISBN", HeaderText = "ISBN", FillWeight = 95f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRentDate", HeaderText = "Rent Date", FillWeight = 85f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDueDate", HeaderText = "Due Date", FillWeight = 85f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colReturnDate", HeaderText = "Returned Date", FillWeight = 95f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Status", FillWeight = 75f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRentalAmt", HeaderText = "Rental (₱)", MinimumWidth = 95, FillWeight = 80f, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFine", HeaderText = "Fine (₱)", MinimumWidth = 90, FillWeight = 75f, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTotal", HeaderText = "Total (₱)", MinimumWidth = 95, FillWeight = 80f, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });

            dgv.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EditSelected(); };
            Controls.Add(dgv);
        }

        private void ApplyGridStyle(DataGridView grid)
        {
            grid.RowTemplate.Height = 38;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = NavyDark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 228, 255);
            grid.DefaultCellStyle.SelectionForeColor = NavyDark;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 252);
        }

        private Button MakeToolButton(string text, int x, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(130, 32),
                Location = new Point(x, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadRentals()
        {
            DataStore.Reload();
            dgv.Rows.Clear();
            foreach (var r in DataStore.Rentals)
            {
                dgv.Rows.Add(r.Id, r.BorrowerName, r.ContactNumber, r.BookTitle, r.ISBN, r.RentDate.ToString("MM/dd/yyyy"), r.DueDate.ToString("MM/dd/yyyy"), r.ReturnedDate?.ToString("MM/dd/yyyy") ?? "Not Returned", r.Status, r.RentalAmount, r.Fine, r.TotalAmount);
            }
            lblCount.Text = $"Total Rentals: {DataStore.Rentals.Count}";
            lblFines.Text = $"Total Fines: ₱{DataStore.Rentals.Sum(x => x.Fine):N2}";
            dgv.ClearSelection();
        }

        private void FilterRows()
        {
            string kw = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                row.Visible = string.IsNullOrWhiteSpace(kw) ||
                              row.Cells["colId"].Value?.ToString()?.ToLower().Contains(kw) == true ||
                              row.Cells["colBorrowerName"].Value?.ToString()?.ToLower().Contains(kw) == true ||
                              row.Cells["colBook"].Value?.ToString()?.ToLower().Contains(kw) == true ||
                              row.Cells["colISBN"].Value?.ToString()?.ToLower().Contains(kw) == true ||
                              row.Cells["colStatus"].Value?.ToString()?.ToLower().Contains(kw) == true;
            }
        }

        private void EditSelected()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            var rental = DataStore.Rentals.FirstOrDefault(x => x.Id == id);
            if (rental == null) return;
            new EditRentalForm(rental).ShowDialog();
            LoadRentals();
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            var rental = DataStore.Rentals.FirstOrDefault(x => x.Id == id);
            if (rental == null) return;
            if (MessageBox.Show($"Delete rental for {rental.BorrowerName} - {rental.BookTitle}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DataStore.DeleteRental(id);
                LoadRentals();
            }
        }

        private void ExportToExcel()
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"BorrowerHistory_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            string signedBy = Microsoft.VisualBasic.Interaction.InputBox("Enter the name of the authorized signatory:", "Report Signatory", "");

            using var package = ExcelReportHelper.CreatePackage();
            var ws = package.Workbook.Worksheets.Add("Borrower History");
            int cols = 12;
            ExcelReportHelper.Header(ws, "Borrower History Report", cols);
            string[] hdr = { "Rental ID", "Borrower", "Contact", "Book Title", "ISBN", "Rent Date", "Due Date", "Returned Date", "Status", "Rental Amount", "Fine", "Total Amount" };
            for (int i = 0; i < hdr.Length; i++) ExcelReportHelper.TableHeader(ws.Cells[5, i + 1], hdr[i]);
            int row = 6;
            foreach (var r in DataStore.Rentals)
            {
                ws.Cells[row, 1].Value = r.Id;
                ws.Cells[row, 2].Value = r.BorrowerName;
                ws.Cells[row, 3].Value = r.ContactNumber;
                ws.Cells[row, 4].Value = r.BookTitle;
                ws.Cells[row, 5].Value = r.ISBN;
                ws.Cells[row, 6].Value = r.RentDate.ToString("MM/dd/yyyy");
                ws.Cells[row, 7].Value = r.DueDate.ToString("MM/dd/yyyy");
                ws.Cells[row, 8].Value = r.ReturnedDate?.ToString("MM/dd/yyyy") ?? "Not Returned";
                ws.Cells[row, 9].Value = r.Status;
                ws.Cells[row, 10].Value = (double)r.RentalAmount;
                ws.Cells[row, 11].Value = (double)r.Fine;
                ws.Cells[row, 12].Value = (double)r.TotalAmount;
                ws.Cells[row, 10, row, 12].Style.Numberformat.Format = "₱#,##0.00";
                if (row % 2 == 0) ExcelReportHelper.LightRow(ws, row, cols);
                row++;
            }
            ExcelReportHelper.ThinBorder(ws.Cells[5, 1, Math.Max(5, row - 1), cols]);
            ExcelReportHelper.Signature(ws, row + 2, cols, signedBy);
            if (ws.Dimension != null) ws.Cells[ws.Dimension.Address].AutoFitColumns();

            var ws2 = package.Workbook.Worksheets.Add("History Chart");
            var byBorrower = DataStore.Rentals.GroupBy(r => r.BorrowerName).Select(g => (Label: g.Key, Value: (double)g.Count())).OrderByDescending(g => g.Value).ToArray();
            ExcelReportHelper.BarChartSheet(ws2, "Borrower History Chart - Rentals per Borrower", "Borrower", "Rental Count", byBorrower);

            package.SaveAs(new FileInfo(sfd.FileName));
            MessageBox.Show($"Exported successfully!\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

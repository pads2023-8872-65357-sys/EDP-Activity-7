using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using bookrent.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using bookrent;

namespace bookrent.Forms
{
    public partial class SalesForm : Form
    {
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Bg = Color.FromArgb(240, 243, 250);

        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private Label lblTotalSales = null!;

        public SalesForm()
        {
            InitializeComponents();
            LoadGridData();
        }

        private void InitializeComponents()
        {
            Text = "Sales Report";
            ClientSize = new Size(1380, 720);
            MinimumSize = new Size(1280, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Bg;
            Font = new Font("Segoe UI", 9F);

            var header = new Panel { Size = new Size(1380, 70), Location = new Point(0, 0), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = NavyDark };
            header.Controls.Add(new Label
            {
                Text = "💰  Sales Report",
                Font = new Font("Georgia", 15F, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            });
            Controls.Add(header);

            var toolbar = new Panel { Size = new Size(1380, 60), Location = new Point(0, 70), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.White };
            txtSearch = new TextBox
            {
                Location = new Point(20, 17),
                Size = new Size(300, 26),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Search sales..."
            };
            txtSearch.TextChanged += (_, _) => LoadGridData(txtSearch.Text.Trim());

            var btnAdd = MakeBtn("➕ Add Sale", 340, Color.FromArgb(40, 170, 110));
            btnAdd.Click += (_, _) =>
            {
                using var f = new AddRentalForm();
                if (f.ShowDialog() == DialogResult.OK) LoadGridData(txtSearch.Text.Trim());
            };

            var btnEdit = MakeBtn("✏️ Edit Sale", 510, Color.FromArgb(37, 99, 235));
            btnEdit.Click += (_, _) => EditSelectedRental();

            var btnExcel = MakeBtn("📤 Export Excel", 690, Color.FromArgb(21, 128, 61));
            btnExcel.Click += (_, _) => ExportToExcel();

            var btnRefresh = MakeBtn("🔄 Refresh", 870, Color.FromArgb(100, 110, 140));
            btnRefresh.Click += (_, _) => { txtSearch.Clear(); LoadGridData(); };

            lblTotalSales = new Label
            {
                Text = "Total Sales: ₱0.00",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 128, 61),
                AutoSize = true,
                Location = new Point(1160, 22)
            };

            toolbar.Controls.AddRange(new Control[] { txtSearch, btnAdd, btnEdit, btnExcel, btnRefresh, lblTotalSales });
            Controls.Add(toolbar);

            dgv = new DataGridView
            {
                Location = new Point(0, 130),
                Size = new Size(1380, 540),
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

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", Visible = false });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNo", HeaderText = "No.", FillWeight = 35f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSaleId", HeaderText = "Sale ID", FillWeight = 75f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colISBN", HeaderText = "ISBN", FillWeight = 95f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBook", HeaderText = "Book Title", FillWeight = 145f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBorrower", HeaderText = "Borrower", FillWeight = 110f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colRentDate", HeaderText = "Rent Date", FillWeight = 85f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDueDate", HeaderText = "Due Date", FillWeight = 85f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Status", FillWeight = 75f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colItems", HeaderText = "No. of Items", FillWeight = 80f });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAmount", HeaderText = "Amount (₱)", MinimumWidth = 115, FillWeight = 110f, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" } });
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

        private Button MakeBtn(string text, int x, Color color)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(145, 32),
                Location = new Point(x, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }


        private void EditSelectedRental()
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a sale/rental record to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rentalId = Convert.ToInt32(dgv.CurrentRow.Cells["colId"].Value);
            var rental = DataStore.Rentals.FirstOrDefault(r => r.Id == rentalId || r.RentalId == rentalId);
            if (rental == null)
            {
                MessageBox.Show("Selected rental record was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var f = new EditRentalForm(rental);
            if (f.ShowDialog() == DialogResult.OK) LoadGridData(txtSearch.Text.Trim());
        }

        private void LoadGridData(string keyword = "")
        {
            DataStore.Reload();
            dgv.Rows.Clear();
            var rentals = DataStore.Rentals.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.ToLower();
                rentals = rentals.Where(r => r.BookTitle.ToLower().Contains(kw) || r.BorrowerName.ToLower().Contains(kw) || r.ISBN.ToLower().Contains(kw) || r.Status.ToLower().Contains(kw));
            }

            int no = 1;
            decimal total = 0m;
            foreach (var r in rentals)
            {
                total += r.RentalAmount;
                dgv.Rows.Add(r.RentalId, no, $"SALE-{no:0000}", r.ISBN, r.BookTitle, r.BorrowerName, r.RentDate.ToString("MM/dd/yyyy"), r.DueDate.ToString("MM/dd/yyyy"), r.Status, 1, r.RentalAmount);
                no++;
            }
            lblTotalSales.Text = $"Total Sales: ₱{total:N2}";
            dgv.ClearSelection();
        }

        private void ExportToExcel()
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"SalesReport_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            string signedBy = Microsoft.VisualBasic.Interaction.InputBox("Enter the name of the authorized signatory:", "Report Signatory", "");

            using var package = ExcelReportHelper.CreatePackage();
            var ws = package.Workbook.Worksheets.Add("Sales Report");
            int cols = 10;
            ExcelReportHelper.Header(ws, "Sales Report", cols);
            string[] hdr = { "No.", "Sale ID", "ISBN", "Book Title", "Borrower", "Rent Date", "Due Date", "Status", "No. of Items", "Amount" };
            for (int i = 0; i < hdr.Length; i++) ExcelReportHelper.TableHeader(ws.Cells[5, i + 1], hdr[i]);

            int row = 6;
            int no = 1;
            foreach (var r in DataStore.Rentals)
            {
                ws.Cells[row, 1].Value = no;
                ws.Cells[row, 2].Value = $"SALE-{no:0000}";
                ws.Cells[row, 3].Value = r.ISBN;
                ws.Cells[row, 4].Value = r.BookTitle;
                ws.Cells[row, 5].Value = r.BorrowerName;
                ws.Cells[row, 6].Value = r.RentDate.ToString("MM/dd/yyyy");
                ws.Cells[row, 7].Value = r.DueDate.ToString("MM/dd/yyyy");
                ws.Cells[row, 8].Value = r.Status;
                ws.Cells[row, 9].Value = 1;
                ws.Cells[row, 10].Value = (double)r.RentalAmount;
                ws.Cells[row, 10].Style.Numberformat.Format = "₱#,##0.00";
                if (row % 2 == 0) ExcelReportHelper.LightRow(ws, row, cols);
                row++; no++;
            }
            ExcelReportHelper.ThinBorder(ws.Cells[5, 1, Math.Max(5, row - 1), cols]);
            ws.Cells[row + 1, 9].Value = "Total Sales:";
            ws.Cells[row + 1, 10].Value = (double)DataStore.Rentals.Sum(x => x.RentalAmount);
            ws.Cells[row + 1, 10].Style.Numberformat.Format = "₱#,##0.00";
            ExcelReportHelper.Signature(ws, row + 3, cols, signedBy);
            if (ws.Dimension != null) ws.Cells[ws.Dimension.Address].AutoFitColumns();

            var ws2 = package.Workbook.Worksheets.Add("Sales Chart");
            var salesByBook = DataStore.Rentals.GroupBy(r => r.BookTitle).Select(g => (Label: g.Key, Value: (double)g.Sum(x => x.RentalAmount))).OrderByDescending(x => x.Value).ToArray();
            ExcelReportHelper.BarChartSheet(ws2, "Sales Chart - Amount per Book", "Book Title", "Total Sales", salesByBook);

            package.SaveAs(new FileInfo(sfd.FileName));
            MessageBox.Show($"Exported successfully!\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

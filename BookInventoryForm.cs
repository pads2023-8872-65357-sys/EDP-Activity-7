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
    public class BookInventoryForm : Form
    {
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);

        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;
        private Label lblCount = null!;

        public BookInventoryForm()
        {
            InitializeComponents();
            LoadBooks();
        }

        private void InitializeComponents()
        {
            this.Text = "Book Inventory";
            this.Size = new Size(1280, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 243, 250);

            // Header
            Panel header = new Panel
            {
                Size = new Size(1280, 70),
                Location = new Point(0, 0),
                BackColor = NavyDark
            };

            Label lblTitle = new Label
            {
                Text = "📖  Book Inventory",
                Font = new Font("Georgia", 15f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(20, 20),
                BackColor = Color.Transparent
            };

            header.Controls.Add(lblTitle);
            this.Controls.Add(header);

            // Toolbar
            Panel toolbar = new Panel
            {
                Size = new Size(1280, 60),
                Location = new Point(0, 70),
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Location = new Point(20, 17),
                Size = new Size(260, 26),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Search books..."
            };

            txtSearch.TextChanged += (s, e) => FilterBooks();

            Button btnAdd = MakeToolButton("➕ Add Book", 300, Color.FromArgb(40, 170, 110));
            btnAdd.Click += (s, e) =>
            {
                new AddEditBookForm(null).ShowDialog();
                LoadBooks();
            };

            Button btnEdit = MakeToolButton("✏️ Edit Book", 455, Color.FromArgb(37, 99, 235));
            btnEdit.Click += (s, e) => EditSelected();

            Button btnDelete = MakeToolButton("🗑️ Delete", 610, Color.FromArgb(210, 70, 70));
            btnDelete.Click += (s, e) => DeleteSelected();

            Button btnExcel = MakeToolButton("📤 Export Excel", 765, Color.FromArgb(21, 128, 61));
            btnExcel.Click += (s, e) => ExportToExcel();

            Button btnRefresh = MakeToolButton("🔄 Refresh", 925, Color.FromArgb(100, 110, 140));
            btnRefresh.Click += (s, e) => LoadBooks();

            lblCount = new Label
            {
                Text = $"Total: {DataStore.Books.Count} books",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(100, 110, 140),
                AutoSize = true,
                Location = new Point(1120, 22)
            };

            toolbar.Controls.AddRange(new Control[]
            {
                txtSearch,
                btnAdd,
                btnEdit,
                btnDelete,
                btnExcel,
                btnRefresh,
                lblCount
            });

            this.Controls.Add(toolbar);

            // DataGridView
            dgv = new DataGridView
            {
                Location = new Point(0, 130),
                Size = new Size(1280, 510),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9.5f),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgv.RowTemplate.Height = 38;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = NavyDark;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgv.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 228, 255);

            dgv.DefaultCellStyle.SelectionForeColor = NavyDark;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 249, 252);

            dgv.EnableHeadersVisualStyles = false;

            dgv.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    EditSelected();
            };

            // Columns
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                FillWeight = 30
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colISBN",
                HeaderText = "ISBN",
                FillWeight = 120
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTitle",
                HeaderText = "Title",
                FillWeight = 180
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAuthor",
                HeaderText = "Author",
                FillWeight = 120
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colGenre",
                HeaderText = "Genre",
                FillWeight = 80
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRackNo",
                HeaderText = "Rack No.",
                FillWeight = 70
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Rental Price (₱)",
                FillWeight = 80
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTotalCopies",
                HeaderText = "Total Copies",
                FillWeight = 70
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBorrowed",
                HeaderText = "Borrowed",
                FillWeight = 60
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAvailableCopies",
                HeaderText = "Available",
                FillWeight = 60
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDamagedLost",
                HeaderText = "Damaged/Lost",
                FillWeight = 80
            });


            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                FillWeight = 70
            });

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDate",
                HeaderText = "Date Added",
                FillWeight = 90
            });

            this.Controls.Add(dgv);
        }

        private Button MakeToolButton(string text, int x, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(120, 32),
                Location = new Point(x, 14),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadBooks(string filter = "")
        {
            try { DataStore.Reload(); } catch { }

            dgv.Rows.Clear();

            foreach (var b in DataStore.Books)
            {
                if (!string.IsNullOrEmpty(filter) &&
                    !b.Title.ToLower().Contains(filter.ToLower()) &&
                    !b.Author.ToLower().Contains(filter.ToLower()) &&
                    !b.Genre.ToLower().Contains(filter.ToLower()))
                    continue;

                int row = dgv.Rows.Add(
                    b.Id,
                    b.ISBN,
                    b.Title,
                    b.Author,
                    b.Genre,
                    b.RackNo,
                    $"₱{b.RentalPrice:F2}",
                    b.TotalCopies,
                    b.Borrowed,
                    b.AvailableCopies,
                    b.DamagedLost,
                    b.Available ? "✅ Available" : "❌ Unavailable",
                    b.DateAdded.ToString("MM/dd/yyyy")
                );

                dgv.Rows[row].Cells["colStatus"].Style.ForeColor =
                    b.Available
                    ? Color.FromArgb(40, 160, 90)
                    : Color.FromArgb(200, 60, 60);

                dgv.Rows[row].Cells["colStatus"].Style.Font =
                    new Font("Segoe UI", 9f, FontStyle.Bold);

                dgv.Rows[row].Tag = b.Id;
            }

            lblCount.Text = $"Total: {dgv.Rows.Count} books";
        }

        private void FilterBooks()
        {
            LoadBooks(txtSearch.Text);
        }

        private void EditSelected()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a book to edit.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            int id = (int)dgv.SelectedRows[0].Tag!;

            var book = DataStore.Books.Find(b => b.Id == id);

            if (book != null)
            {
                new AddEditBookForm(book).ShowDialog();
                LoadBooks();
            }
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a book to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            int id = (int)dgv.SelectedRows[0].Tag!;

            var book = DataStore.Books.Find(b => b.Id == id);

            if (book == null)
                return;

            if (MessageBox.Show(
                $"Delete \"{book.Title}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DataStore.DeleteBook(book.Id);
                    LoadBooks();
                    MessageBox.Show(
                        "Book deleted successfully.",
                        "Deleted",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Cannot delete this book because it may already have rental records.\n\n" + ex.Message,
                        "Delete Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void ExportToExcel()
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"BookInventory_{DateTime.Now:yyyyMMdd}.xlsx",
                Title = "Export Book Inventory"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            string signedBy = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter the name of the authorized signatory:", "Report Signatory", "");

            using var package = ExcelReportHelper.CreatePackage();
            var ws = package.Workbook.Worksheets.Add("Book Inventory");
            int cols = 14;
            ExcelReportGenerator.Header(ws, "Book Inventory Report", cols);

            string[] headers = { "ID", "ISBN", "Title", "Author", "Genre", "Rack No", "Rental Price (₱)", "Total Copies", "Borrowed", "Available", "Damaged/Lost", "Remarks", "Status", "Date Added" };
            for (int i = 0; i < headers.Length; i++) ExcelReportHelper.TableHeader(ws.Cells[5, i + 1], headers[i]);

            int row = 6;
            foreach (var b in DataStore.Books)
            {
                ws.Cells[row, 1].Value = b.Id;
                ws.Cells[row, 2].Value = b.ISBN;
                ws.Cells[row, 3].Value = b.Title;
                ws.Cells[row, 4].Value = b.Author;
                ws.Cells[row, 5].Value = b.Genre;
                ws.Cells[row, 6].Value = b.RackNo;
                ws.Cells[row, 7].Value = (double)b.RentalPrice;
                ws.Cells[row, 7].Style.Numberformat.Format = "₱#,##0.00";
                ws.Cells[row, 8].Value = b.TotalCopies;
                ws.Cells[row, 9].Value = b.Borrowed;
                ws.Cells[row, 10].Value = b.AvailableCopies;
                ws.Cells[row, 11].Value = b.DamagedLost;
                ws.Cells[row, 12].Value = b.AvailableCopies <= 0 ? "Needs restock" : "OK";
                ws.Cells[row, 13].Value = b.Available ? "Available" : "Unavailable";
                ws.Cells[row, 14].Value = b.DateAdded.ToString("MM/dd/yyyy");
                if (row % 2 == 0) ExcelReportHelper.LightRow(ws, row, cols);
                row++;
            }
            ExcelReportHelper.ThinBorder(ws.Cells[5, 1, Math.Max(5, row - 1), cols]);
            ExcelReportHelper.Signature(ws, row + 2, cols, signedBy);
            if (ws.Dimension != null) ws.Cells[ws.Dimension.Address].AutoFitColumns();

            var ws2 = package.Workbook.Worksheets.Add("Inventory Graph");
            var data = DataStore.Books
                .Select(b => (Label: b.Title.Length > 28 ? b.Title.Substring(0, 28) + "..." : b.Title, Value: (double)b.AvailableCopies))
                .ToArray();
            ExcelReportHelper.BarChartSheet(ws2, "Inventory Bar Chart - Available Copies", "Book", "Available Copies", data);

            package.SaveAs(new FileInfo(sfd.FileName));
            MessageBox.Show($"Exported successfully!\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

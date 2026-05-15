using System;
using System.Drawing;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
   
    public class AddEditBookForm : Form
    {
        private readonly Color NavyDark = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);

        private Book? _editingBook;

        private TextBox txtTitle = null!;
        private TextBox txtAuthor = null!;
        private TextBox txtGenre = null!;
        private TextBox txtISBN = null!;
        private TextBox txtRentalPrice = null!;
        private TextBox txtTotalCopies = null!;
        private TextBox txtBorrowed = null!;
        private TextBox txtRackNo = null!;
        private TextBox txtDamagedLost = null!;
        private CheckBox chkAvailable = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
        private Label lblError = null!;

        public AddEditBookForm(Book? book)
        {
            _editingBook = book;
            InitializeComponents();
            if (book != null)
            {
                LoadBookData(book);
            }
            else
            {
                txtRentalPrice.Text = "50.00";
                txtTotalCopies.Text = "1";
                txtBorrowed.Text = "0";
                txtDamagedLost.Text = "0";
                chkAvailable.Checked = true;
            }
        }

        private void InitializeComponents()
        {
            this.Text = _editingBook == null ? "Add New Book" : $"Edit Book - {_editingBook.Title}";
            this.Size = new Size(620, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Cream;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = NavyDark
            };

            var lblTitle = new Label
            {
                Text = _editingBook == null ? "📚 Add New Book" : "📚 Edit Book",
                Font = new Font("Georgia", 14f, FontStyle.Bold),
                ForeColor = Gold,
                AutoSize = true,
                Location = new Point(28, 20),
                BackColor = Color.Transparent
            };
            header.Controls.Add(lblTitle);
            this.Controls.Add(header);

            // Form content
            var panel = new Panel
            {
                Location = new Point(0, 70),
                Size = new Size(ClientSize.Width, ClientSize.Height - 70),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Padding = new Padding(0),
                AutoScroll = true
            };

            int y = 22;
            const int leftMargin = 36;
            const int labelWidth = 135;
            const int fieldX = 175;
            const int fieldWidth = 370;
            const int lineHeight = 45;

            // Title
            panel.Controls.Add(MakeLabel("Title:", leftMargin, y));
            txtTitle = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtTitle);
            y += lineHeight;

            // Author
            panel.Controls.Add(MakeLabel("Author:", leftMargin, y));
            txtAuthor = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtAuthor);
            y += lineHeight;

            // Genre
            panel.Controls.Add(MakeLabel("Genre:", leftMargin, y));
            txtGenre = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtGenre);
            y += lineHeight;

            // ISBN
            panel.Controls.Add(MakeLabel("ISBN:", leftMargin, y));
            txtISBN = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtISBN);
            y += lineHeight;

            // Rental Price
            panel.Controls.Add(MakeLabel("Rental Price (₱):", leftMargin, y));
            txtRentalPrice = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtRentalPrice);
            y += lineHeight;

            // Rack Number
            panel.Controls.Add(MakeLabel("Rack No:", leftMargin, y));
            txtRackNo = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtRackNo);
            y += lineHeight;

            // Total Copies
            panel.Controls.Add(MakeLabel("Total Copies:", leftMargin, y));
            txtTotalCopies = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtTotalCopies);
            y += lineHeight;

            // Borrowed
            panel.Controls.Add(MakeLabel("Borrowed:", leftMargin, y));
            txtBorrowed = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtBorrowed);
            y += lineHeight;

            // Damaged/Lost
            panel.Controls.Add(MakeLabel("Damaged/Lost:", leftMargin, y));
            txtDamagedLost = MakeTextBox(fieldX, y);
            panel.Controls.Add(txtDamagedLost);
            y += lineHeight;

            // Available checkbox
            chkAvailable = new CheckBox
            {
                Text = "Available for Rental",
                Location = new Point(fieldX, y + 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f)
            };
            panel.Controls.Add(chkAvailable);
            y += lineHeight;

            // Error label
            lblError = new Label
            {
                Location = new Point(leftMargin, y),
                Size = new Size(fieldWidth + labelWidth, 32),
                ForeColor = Color.Firebrick,
                Font = new Font("Segoe UI", 9f),
                Text = ""
            };
            panel.Controls.Add(lblError);
            y += 35;

            // Buttons
            btnSave = new Button
            {
                Text = "💾 Save",
                Location = new Point(fieldX, y + 8),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = NavyDark,
                ForeColor = Gold,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            panel.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "❌ Cancel",
                Location = new Point(fieldX + 155, y + 8),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 200, 200),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            panel.Controls.Add(btnCancel);

            this.Controls.Add(panel);
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y + 7),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
        }

        private TextBox MakeTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(370, 28),
                Font = new Font("Segoe UI", 9.5f),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void LoadBookData(Book book)
        {
            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtGenre.Text = book.Genre;
            txtISBN.Text = book.ISBN;
            txtRentalPrice.Text = book.RentalPrice.ToString("F2");
            txtRackNo.Text = book.RackNo;
            txtTotalCopies.Text = book.TotalCopies.ToString();
            txtBorrowed.Text = book.Borrowed.ToString();
            txtDamagedLost.Text = book.DamagedLost.ToString();
            chkAvailable.Checked = book.Available;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";

            // Validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblError.Text = "Title is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                lblError.Text = "Author is required.";
                return;
            }

            if (!decimal.TryParse(txtRentalPrice.Text, out decimal price) || price < 0)
            {
                lblError.Text = "Rental price must be a valid number.";
                return;
            }

            if (!int.TryParse(txtTotalCopies.Text, out int totalCopies) || totalCopies < 0)
            {
                lblError.Text = "Total copies must be a valid number.";
                return;
            }

            if (!int.TryParse(txtBorrowed.Text, out int borrowed) || borrowed < 0)
            {
                lblError.Text = "Borrowed count must be a valid number.";
                return;
            }

            if (!int.TryParse(txtDamagedLost.Text, out int damagedLost) || damagedLost < 0)
            {
                lblError.Text = "Damaged/Lost count must be a valid number.";
                return;
            }

            int availableCopies = totalCopies - borrowed - damagedLost;
            if (availableCopies < 0)
            {
                lblError.Text = "Borrowed + damaged/lost cannot be greater than total copies.";
                return;
            }

            try
            {
                if (_editingBook == null)
                {
                    // Create new book
                    var newBook = new Book
                    {
                        Title = txtTitle.Text.Trim(),
                        Author = txtAuthor.Text.Trim(),
                        Genre = txtGenre.Text.Trim(),
                        ISBN = txtISBN.Text.Trim(),
                        RentalPrice = price,
                        RackNo = txtRackNo.Text.Trim(),
                        TotalCopies = totalCopies,
                        Borrowed = borrowed,
                        AvailableCopies = availableCopies,
                        DamagedLost = damagedLost,
                        Available = chkAvailable.Checked,
                        DateAdded = DateTime.Now,
                        Quantity = totalCopies
                    };
                    DataStore.AddBook(newBook);
                    MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Update existing book
                    _editingBook.Title = txtTitle.Text.Trim();
                    _editingBook.Author = txtAuthor.Text.Trim();
                    _editingBook.Genre = txtGenre.Text.Trim();
                    _editingBook.ISBN = txtISBN.Text.Trim();
                    _editingBook.RentalPrice = price;
                    _editingBook.RackNo = txtRackNo.Text.Trim();
                    _editingBook.TotalCopies = totalCopies;
                    _editingBook.Borrowed = borrowed;
                    _editingBook.AvailableCopies = availableCopies;
                    _editingBook.DamagedLost = damagedLost;
                    _editingBook.Available = chkAvailable.Checked;
                    _editingBook.Quantity = totalCopies;
                    DataStore.UpdateBook(_editingBook);
                    MessageBox.Show("Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error saving book: " + ex.Message;
            }
        }
    }
}

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using bookrent.Models;

namespace bookrent.Forms
{
    internal class AddRentalForm : Form
    {
        private ComboBox cboMember = null!;
        private TextBox txtNewBorrower = null!;
        private TextBox txtContact = null!;
        private ComboBox cboBook = null!;
        private DateTimePicker dtRent = null!;
        private DateTimePicker dtDue = null!;
        private NumericUpDown numAmount = null!;
        private ComboBox cboPayment = null!;
        private Label lblError = null!;

        public AddRentalForm()
        {
            DataStore.Reload();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Add Rental";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(650, 650);
            BackColor = Color.FromArgb(252, 249, 240);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(10, 25, 63) };
            header.Controls.Add(new Label { Text = "➕ Add Book Rental", ForeColor = Color.FromArgb(212,175,55), Font = new Font("Georgia", 14, FontStyle.Bold), AutoSize = true, Location = new Point(18, 17) });
            Controls.Add(header);

            int y = 85;
            Controls.Add(Label("Existing Borrower", 35, y));
            cboMember = Combo(190, y); Controls.Add(cboMember); y += 42;

            Controls.Add(Label("New Borrower", 35, y));
            txtNewBorrower = TextBox(190, y, "Type name here if borrower is new"); Controls.Add(txtNewBorrower); y += 42;

            Controls.Add(Label("Contact No.", 35, y));
            txtContact = TextBox(190, y, "Optional"); Controls.Add(txtContact); y += 42;

            Controls.Add(Label("Book", 35, y));
            cboBook = Combo(190, y); cboBook.SelectedIndexChanged += (_, _) => SetAmountFromSelectedBook(); Controls.Add(cboBook); y += 42;

            Controls.Add(Label("Rent Date", 35, y));
            dtRent = Date(190, y); dtRent.ValueChanged += (_, _) => dtDue.Value = dtRent.Value.Date.AddDays(7); Controls.Add(dtRent); y += 42;

            Controls.Add(Label("Due Date", 35, y));
            dtDue = Date(190, y); dtDue.Value = DateTime.Today.AddDays(7); Controls.Add(dtDue); y += 42;

            Controls.Add(Label("Amount", 35, y));
            numAmount = new NumericUpDown { Location = new Point(190, y), Size = new Size(340, 30), DecimalPlaces = 2, Minimum = 0, Maximum = 100000, Value = 50 }; Controls.Add(numAmount); y += 42;

            Controls.Add(Label("Payment", 35, y));
            cboPayment = Combo(190, y); cboPayment.Items.AddRange(new object[] { "Cash", "GCash", "Card" }); cboPayment.SelectedIndex = 0; Controls.Add(cboPayment); y += 42;

            lblError = new Label { Location = new Point(35, y), Size = new Size(560, 50), ForeColor = Color.FromArgb(200, 60, 60) }; Controls.Add(lblError);

            var btnSave = Button("Save Rental", 190, 560, Color.FromArgb(40, 170, 110));
            btnSave.Click += (_, _) => SaveRental();
            var btnCancel = Button("Cancel", 350, 560, Color.FromArgb(110, 110, 125));
            btnCancel.Click += (_, _) => Close();
            Controls.AddRange(new Control[] { btnSave, btnCancel });

            var members = DataStore.Members.ToList();
            members.Insert(0, new MemberRecord { MemberId = 0, FirstName = "-- New Borrower --" });
            cboMember.DisplayMember = "FullName";
            cboMember.ValueMember = "MemberId";
            cboMember.DataSource = members;
            cboMember.SelectedIndex = 0;

            cboBook.DisplayMember = "Title";
            cboBook.ValueMember = "Id";
            cboBook.DataSource = DataStore.Books.Where(b => b.AvailableCopies > 0).ToList();
            SetAmountFromSelectedBook();
        }

        private void SetAmountFromSelectedBook()
        {
            if (cboBook.SelectedItem is Book b)
                numAmount.Value = Math.Min(numAmount.Maximum, Math.Max(numAmount.Minimum, b.RentalPrice));
        }

        private static Label Label(string text, int x, int y) => new Label { Text = text, Location = new Point(x, y + 4), Size = new Size(140, 24), ForeColor = Color.FromArgb(10, 25, 63), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        private static ComboBox Combo(int x, int y) => new ComboBox { Location = new Point(x, y), Size = new Size(340, 30), DropDownStyle = ComboBoxStyle.DropDownList };
        private static TextBox TextBox(int x, int y, string placeholder) => new TextBox { Location = new Point(x, y), Size = new Size(340, 30), PlaceholderText = placeholder };
        private static DateTimePicker Date(int x, int y) => new DateTimePicker { Location = new Point(x, y), Size = new Size(340, 30), Format = DateTimePickerFormat.Short };
        private static Button Button(string text, int x, int y, Color color) { var b = new Button { Text = text, Location = new Point(x, y), Size = new Size(130, 34), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold) }; b.FlatAppearance.BorderSize = 0; return b; }

        private void SaveRental()
        {
            lblError.Text = "";
            if (cboBook.SelectedItem == null) { lblError.Text = "Please select an available book."; return; }
            if (dtDue.Value.Date < dtRent.Value.Date) { lblError.Text = "Due date cannot be earlier than rent date."; return; }

            try
            {
                int memberId = 0;
                string newName = txtNewBorrower.Text.Trim();

                if (!string.IsNullOrWhiteSpace(newName))
                    memberId = DataStore.AddMember(newName, txtContact.Text.Trim());
                else if (cboMember.SelectedValue is int selectedId && selectedId > 0)
                    memberId = selectedId;

                if (memberId <= 0) { lblError.Text = "Select an existing borrower or type a new borrower name."; return; }

                DataStore.AddRental(memberId, (int)cboBook.SelectedValue, dtRent.Value, dtDue.Value, numAmount.Value, cboPayment.Text);
                MessageBox.Show("Rental added successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { lblError.Text = ex.Message; }
        }
    }
}

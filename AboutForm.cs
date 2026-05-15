using System;
using System.Drawing;
using System.Windows.Forms;

namespace bookrent.Forms
{
    public class AboutForm : Form
    {
        private readonly Color Navy = Color.FromArgb(10, 25, 63);
        private readonly Color Gold = Color.FromArgb(212, 175, 55);
        private readonly Color Cream = Color.FromArgb(252, 249, 240);
        private readonly Color SoftGray = Color.FromArgb(90, 100, 120);

        public AboutForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            Text = "About BookRent";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Cream;
            ClientSize = new Size(720, 420);
            Font = new Font("Segoe UI", 9F);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(mainLayout);

            // ===== Header =====
            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Navy
            };
            mainLayout.Controls.Add(header, 0, 0);

            var lblTitle = new Label
            {
                Text = "BookRent",
                ForeColor = Gold,
                Font = new Font("Georgia", 24F, FontStyle.Bold | FontStyle.Italic),
                AutoSize = true,
                Location = new Point(28, 18)
            };
            header.Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "Book Rental Information System",
                ForeColor = Color.FromArgb(210, 220, 235),
                Font = new Font("Segoe UI", 11F),
                AutoSize = true,
                Location = new Point(31, 60)
            };
            header.Controls.Add(lblSubtitle);

            var lblVersion = new Label
            {
                Text = "Version 1.0",
                ForeColor = Color.FromArgb(180, 190, 215),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                AutoSize = true,
                Location = new Point(31, 84)
            };
            header.Controls.Add(lblVersion);

            // ===== Center Area =====
            var centerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Cream
            };
            mainLayout.Controls.Add(centerPanel, 0, 1);

            var card = BuildContentCard();
            centerPanel.Controls.Add(card);

            // 🔥 Perfect centering
            centerPanel.Resize += (s, e) =>
            {
                card.Left = (centerPanel.ClientSize.Width - card.Width) / 2;
                card.Top = (centerPanel.ClientSize.Height - card.Height) / 2;
            };
        }

        private Panel BuildContentCard()
        {
            var card = new Panel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(24)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1
            };

            var lblHeader = new Label
            {
                Text = "About This",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Navy,
                AutoSize = true
            };

            var line = new Panel
            {
                Height = 3,
                Width = 120,
                BackColor = Gold,
                Margin = new Padding(0, 10, 0, 16)
            };

            var lblDescription = new Label
            {
                Text =
                    "BookRent is a library rental and inventory management system designed " +
                    "to help staff organize books, monitor borrowers, and manage rental records efficiently.\n\n" +
                    "It provides a Version 1.0 interface for maintaining inventory, handling rentals, " +
                    "and improving day-to-day operations.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = SoftGray,
                AutoSize = true,
                MaximumSize = new Size(560, 0) // wrap text properly
            };

            layout.Controls.Add(lblHeader);
            layout.Controls.Add(line);
            layout.Controls.Add(lblDescription);

            card.Controls.Add(layout);

            return card;
        }
    }
}
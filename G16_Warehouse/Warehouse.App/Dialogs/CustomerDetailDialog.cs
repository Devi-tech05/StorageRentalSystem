using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WarehouseCRM;

namespace Warehouse.App.Dialogs
{
    public class CustomerDetailDialog : Form
    {
        private Customer customer;

        public CustomerDetailDialog(Customer customer)
        {
            this.customer = customer;
            InitializeDialog();
            BuildUI();
        }

        private void InitializeDialog()
        {
            this.Text = "Customer Details";
            this.Size = new Size(400, 380);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void BuildUI()
        {
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 8)
            };

            int y = 12;

            // ── Avatar Row ──
            var lblAvatar = new Label
            {
                Size = new Size(48, 48),
                Location = new Point(16, y),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(26, 93, 184),
                Text = customer.GetInitials()
            };
            lblAvatar.Paint += (s, e) =>
            {
                var path = new GraphicsPath();
                path.AddEllipse(0, 0, lblAvatar.Width - 1, lblAvatar.Height - 1);
                lblAvatar.Region = new Region(path);
            };

            var lblName = new Label
            {
                Text = customer.Name,
                Location = new Point(74, y + 4),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30)
            };

            var lblSub = new Label
            {
                Text = $"Customer #{customer.Id} — {customer.Type}",
                Location = new Point(74, y + 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            mainPanel.Controls.AddRange(new Control[] { lblAvatar, lblName, lblSub });

            // Separator
            y += 62;
            var sep = new Label { Location = new Point(16, y), Size = new Size(350, 1), BackColor = Color.FromArgb(208, 208, 208) };
            mainPanel.Controls.Add(sep);
            y += 12;

            // ── Details GroupBox ──
            var grp = new GroupBox
            {
                Text = "Details",
                Location = new Point(16, y),
                Size = new Size(350, 200),
                Font = new Font("Segoe UI", 8.5F)
            };

            int dy = 24;
            string[,] fields = {
                { "Phone", customer.Phone },
                { "Email", customer.Email },
                { customer.Type == CustomerType.Physical ? "Personal ID" : "Tax ID", customer.PersonalId },
                { "Created", customer.Created.ToString("yyyy-MM-dd HH:mm") },
                { "Status", customer.Status.ToString() }
            };

            for (int i = 0; i < fields.GetLength(0); i++)
            {
                var lblKey = new Label
                {
                    Text = fields[i, 0],
                    Location = new Point(14, dy),
                    Size = new Size(120, 22),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(100, 100, 100),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                var lblVal = new Label
                {
                    Text = fields[i, 1],
                    Location = new Point(140, dy),
                    Size = new Size(200, 22),
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = fields[i, 0] == "Email" ? Color.FromArgb(26, 93, 184) :
                                fields[i, 0] == "Status" && fields[i, 1] == "Active" ? Color.FromArgb(46, 125, 15) :
                                fields[i, 0] == "Status" && fields[i, 1] == "Deleted" ? Color.FromArgb(183, 28, 28) :
                                Color.FromArgb(30, 30, 30),
                    TextAlign = ContentAlignment.MiddleLeft
                };

                if (fields[i, 0] == "Status")
                    lblVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                grp.Controls.Add(lblKey);
                grp.Controls.Add(lblVal);
                dy += 30;
            }

            mainPanel.Controls.Add(grp);

            // ── Buttons ──
            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 48 };

            var btnEdit = new Button
            {
                Text = "✏️  Edit",
                Size = new Size(80, 32),
                Location = new Point(296, 8),
                DialogResult = DialogResult.Yes,
                BackColor = Color.FromArgb(26, 93, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnEdit.FlatAppearance.BorderSize = 0;

            var btnClose = new Button
            {
                Text = "Close",
                Size = new Size(80, 32),
                Location = new Point(210, 8),
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F)
            };
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(170, 170, 170);

            btnPanel.Controls.AddRange(new Control[] { btnEdit, btnClose });

            this.Controls.Add(mainPanel);
            this.Controls.Add(btnPanel);
            this.CancelButton = btnClose;
        }
    }
}

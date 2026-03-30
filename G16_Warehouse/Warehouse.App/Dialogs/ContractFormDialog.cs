using Warehouse.DTO.Contracts;

namespace Warehouse.App.Dialogs
{
    // ═══════════════════════════════════════════════════
    // DIALOG: Contract
    // ═══════════════════════════════════════════════════
    public class ContractFormDialog : Form
    {
        private TextBox txtCustomerId = null!, txtEmployeeId = null!;
        private ComboBox cmbStatus = null!;
        private DataGridView dgDetails = null!;

        public int CustomerIdValue => int.TryParse(txtCustomerId.Text, out var v) ? v : 0;
        public int EmployeeIdValue => int.TryParse(txtEmployeeId.Text, out var v) ? v : 0;
        public byte StatusValue => (byte)(cmbStatus.SelectedIndex + 1);

        public List<ContractDetailRow> Details { get; private set; } = new();

        public ContractFormDialog(ContractDto? existing)
        {
            bool isEdit = existing != null;
            this.Text = isEdit ? "Edit Contract" : "Add Contract";
            this.Size = new Size(620, 520);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.FromArgb(240, 240, 240);

            int y = 12;

            // ── Contract Info ──
            var grpContract = new GroupBox { Text = "Contract Info", Location = new Point(12, y), Size = new Size(580, 105) };

            grpContract.Controls.Add(new Label { Text = "Customer ID", Location = new Point(12, 22), AutoSize = true });
            txtCustomerId = new TextBox { Location = new Point(12, 42), Size = new Size(170, 24), Text = existing?.CustomerId.ToString() ?? "" };
            grpContract.Controls.Add(txtCustomerId);

            grpContract.Controls.Add(new Label { Text = "Employee ID", Location = new Point(200, 22), AutoSize = true });
            txtEmployeeId = new TextBox { Location = new Point(200, 42), Size = new Size(170, 24), Text = existing?.EmployeeId.ToString() ?? "" };
            grpContract.Controls.Add(txtEmployeeId);

            grpContract.Controls.Add(new Label { Text = "Status", Location = new Point(388, 22), AutoSize = true });
            cmbStatus = new ComboBox { Location = new Point(388, 42), Size = new Size(180, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new object[] { "Pending", "Active", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = existing != null ? existing.ContractStatus - 1 : 0;
            grpContract.Controls.Add(cmbStatus);

            this.Controls.Add(grpContract);
            y += 115;

            // ── Contract Details (Storage + Product) ──
            var grpDetails = new GroupBox { Text = "Contract Details (Storage & Products)", Location = new Point(12, y), Size = new Size(580, 300) };

            dgDetails = new DataGridView
            {
                Location = new Point(12, 22),
                Size = new Size(556, 230),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9F),
                BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 240, 240),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                }
            };
            dgDetails.Columns.Add("StorageId", "Storage ID");
            dgDetails.Columns.Add("Price", "Price");
            dgDetails.Columns.Add("ProductId", "Product ID");
            dgDetails.Columns.Add("Quantity", "Quantity");

            grpDetails.Controls.Add(dgDetails);

            // Buttons for detail rows
            var btnAddRow = new Button { Text = "+ Add Row", Location = new Point(12, 260), Size = new Size(90, 28), FlatStyle = FlatStyle.Flat };
            btnAddRow.Click += (s, e) => dgDetails.Rows.Add("", "", "", "");

            var btnRemoveRow = new Button { Text = "- Remove", Location = new Point(110, 260), Size = new Size(90, 28), FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(183, 28, 28) };
            btnRemoveRow.Click += (s, e) =>
            {
                if (dgDetails.SelectedRows.Count > 0)
                    dgDetails.Rows.RemoveAt(dgDetails.SelectedRows[0].Index);
            };

            grpDetails.Controls.Add(btnAddRow);
            grpDetails.Controls.Add(btnRemoveRow);
            this.Controls.Add(grpDetails);
            y += 310;

            // ── Save / Cancel ──
            var btnSave = new Button
            {
                Text = isEdit ? "Update" : "Save",
                Size = new Size(80, 30),
                Location = new Point(512, y),
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(26, 93, 184),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => CollectDetails();

            var btnCancel = new Button { Text = "Cancel", Size = new Size(80, 30), Location = new Point(424, y), DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            // Default row
            if (!isEdit) dgDetails.Rows.Add("", "", "", "");
        }

        private void CollectDetails()
        {
            Details.Clear();
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;
                Details.Add(new ContractDetailRow
                {
                    StorageId = int.TryParse(row.Cells["StorageId"].Value?.ToString(), out var s) ? s : 0,
                    Price = decimal.TryParse(row.Cells["Price"].Value?.ToString(), out var p) ? p : 0,
                    ProductId = int.TryParse(row.Cells["ProductId"].Value?.ToString(), out var pr) ? pr : 0,
                    Quantity = int.TryParse(row.Cells["Quantity"].Value?.ToString(), out var q) ? q : 0
                });
            }
        }
    }

    // ── Helper class ──
    public class ContractDetailRow
    {
        public int StorageId { get; set; }
        public decimal Price { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
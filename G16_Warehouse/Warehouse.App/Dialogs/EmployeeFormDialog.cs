using Warehouse.DTO.Users;

namespace Warehouse.App.Dialogs
{
    public class EmployeeFormDialog : Form
    {
        private TextBox txtPersonalId = null!, txtFirstName = null!, txtLastName = null!;
        private TextBox txtPhone = null!, txtEmail = null!;

        public string PersonalIdValue => txtPersonalId.Text;
        public string FirstNameValue => txtFirstName.Text;
        public string LastNameValue => txtLastName.Text;
        public string PhoneValue => txtPhone.Text;
        public string EmailValue => txtEmail.Text;

        public EmployeeFormDialog(EmployeeDto? existing)
        {
            bool isEdit = existing != null;
            this.Text = isEdit ? "Edit Employee" : "Add Employee";
            this.Size = new Size(420, 360);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.FromArgb(240, 240, 240);

            int y = 12;

            var grpPersonal = new GroupBox { Text = "Personal Information", Location = new Point(12, y), Size = new Size(380, 120) };
            grpPersonal.Controls.Add(new Label { Text = "First Name", Location = new Point(12, 22), AutoSize = true });
            txtFirstName = new TextBox { Location = new Point(12, 40), Size = new Size(170, 24), Text = existing?.FirstName ?? "" };
            grpPersonal.Controls.Add(txtFirstName);
            grpPersonal.Controls.Add(new Label { Text = "Last Name", Location = new Point(196, 22), AutoSize = true });
            txtLastName = new TextBox { Location = new Point(196, 40), Size = new Size(172, 24), Text = existing?.LastName ?? "" };
            grpPersonal.Controls.Add(txtLastName);
            grpPersonal.Controls.Add(new Label { Text = "Personal ID (11 digits)", Location = new Point(12, 70), AutoSize = true });
            txtPersonalId = new TextBox { Location = new Point(12, 88), Size = new Size(356, 24), MaxLength = 11, Text = existing?.PersonalId ?? "" };
            grpPersonal.Controls.Add(txtPersonalId);
            this.Controls.Add(grpPersonal);
            y += 130;

            var grpContact = new GroupBox { Text = "Contact", Location = new Point(12, y), Size = new Size(380, 85) };
            grpContact.Controls.Add(new Label { Text = "Phone", Location = new Point(12, 22), AutoSize = true });
            txtPhone = new TextBox { Location = new Point(12, 40), Size = new Size(170, 24), Text = existing?.Phone ?? "" };
            grpContact.Controls.Add(txtPhone);
            grpContact.Controls.Add(new Label { Text = "Email", Location = new Point(196, 22), AutoSize = true });
            txtEmail = new TextBox { Location = new Point(196, 40), Size = new Size(172, 24), Text = existing?.Email ?? "" };
            grpContact.Controls.Add(txtEmail);
            this.Controls.Add(grpContact);
            y += 95;

            var btnSave = new Button { Text = isEdit ? "Update" : "Save", Size = new Size(80, 30), Location = new Point(312, y), DialogResult = DialogResult.OK, BackColor = Color.FromArgb(26, 93, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "Cancel", Size = new Size(80, 30), Location = new Point(224, y), DialogResult = DialogResult.Cancel };
            this.Controls.Add(btnSave); this.Controls.Add(btnCancel);
            this.AcceptButton = btnSave; this.CancelButton = btnCancel;
        }
    }
}


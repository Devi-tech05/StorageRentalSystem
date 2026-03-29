namespace Warehouse.App;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
#if DEBUG
        txtUsername.Text = "admin";
        txtPassword.Text = "123";
#endif
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        if (txtUsername.Text == "admin" && txtPassword.Text == "123")
        {
            DialogResult = DialogResult.OK;
            return;
        }
        MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {

    }
}
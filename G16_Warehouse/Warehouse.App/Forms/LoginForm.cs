using Warehouse.App.Dialogs;
using Warehouse.DTO.Users;
using Warehouse.Service;
using Warehouse.Service.Abstracts;
using Warehouse.Service.Factory;

namespace Warehouse.App;

public partial class LoginForm : Form
{
    private readonly AppServices _services;
    public UserDto? LoggedInUser { get; private set; } = null;

    public LoginForm(AppServices serviceFactory)
    {
        InitializeComponent();
#if DEBUG
        txtUsername.Text = "admin";
        txtPassword.Text = "admin123";
#endif
        _services = serviceFactory;


    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        UserDto? user = _services.Authorization.Login(txtUsername.Text, txtPassword.Text);

        if (user != null)
        {
            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            return;
        }

        MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void LoginForm_Load(object sender, EventArgs e)
    {

    }

    private void RegisterBtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var dlg = new RegisterDialog(_services);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
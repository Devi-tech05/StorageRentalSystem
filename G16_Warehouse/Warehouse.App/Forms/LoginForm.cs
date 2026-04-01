using Warehouse.DTO.Users;
using Warehouse.Service.Abstracts;
using Warehouse.Service.Services.Factory;

namespace Warehouse.App;

public partial class LoginForm : Form
{
    private readonly IServiceFactory _serviceFactory;
    public UserDto? LoggedInUser { get; private set; } = null;

    public LoginForm(IServiceFactory serviceFactory)
    {
        InitializeComponent();
#if DEBUG
        txtUsername.Text = "admin";
        txtPassword.Text = "admin123";
#endif
        _serviceFactory = serviceFactory;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        UserDto? user = _serviceFactory.GetOrCreate<IAuthorizationService>().Login(txtUsername.Text, txtPassword.Text);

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
}
using Warehouse.DTO.Users;
using Warehouse.Service.Services.Abstracts;

namespace Warehouse.App;

public partial class LoginForm : Form
{
    private readonly IAuthorizationService _authorizationService;
    public UserDto? LoggedInUser { get; private set; } = null;

    public LoginForm(IAuthorizationService authorizationService)
    {
        InitializeComponent();
#if DEBUG
        txtUsername.Text = "admin";
        txtPassword.Text = "admin123";
#endif
        _authorizationService = authorizationService;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        UserDto? user = _authorizationService.Login(txtUsername.Text, txtPassword.Text);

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
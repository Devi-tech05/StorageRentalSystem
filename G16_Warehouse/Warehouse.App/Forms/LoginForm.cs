using Warehouse.DTO.Users;
using Warehouse.Service.Services.Abstracts;

namespace Warehouse.App;

public partial class LoginForm : Form
{
    private readonly IAuthorisationService _authorisationService;
    public UserDto? LoggedInUser { get; private set; } = null;

    public LoginForm(IAuthorisationService authorisationService)
    {
        InitializeComponent();
#if DEBUG
        txtUsername.Text = "admin";
        txtPassword.Text = "admin123";
#endif
        _authorisationService = authorisationService;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        UserDto? user = _authorisationService.Login(txtUsername.Text, txtPassword.Text);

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
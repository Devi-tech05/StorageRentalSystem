using Warehouse.DTO.Users;

namespace Warehouse.App
{
    public partial class MainForm : Form
    {
        private readonly UserDto _currentUser;

        public MainForm(UserDto currentUser)
        {
            InitializeComponent();
            logoutToolStripMenuItem.Image = SystemIcons.Shield.ToBitmap();
            editToolStripMenuItem.Image = SystemIcons.Question.ToBitmap();
            _currentUser = currentUser;

            toolStripStatusLabel1.Text = $"Logged in: {currentUser.Username}";
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestForm testForm = new();
            testForm.MdiParent = this;
            testForm.Show();
        }
    }
}

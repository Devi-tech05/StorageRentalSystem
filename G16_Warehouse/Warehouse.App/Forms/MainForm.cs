using Warehouse.DTO.Users;
using Warehouse.Repository.UnitOfWork;
using WarehouseCRM;

namespace Warehouse.App
{
    public partial class MainForm : Form
    {
        private readonly UserDto _currentUser;
        private readonly IUnitOfWork _unitOfWork;

        public MainForm(UserDto currentUser, IUnitOfWork unitOfWork)
        {
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
            InitializeComponent();
            logoutToolStripMenuItem.Image = SystemIcons.Shield.ToBitmap();
            editToolStripMenuItem.Image = SystemIcons.Question.ToBitmap();

            toolStripStatusLabel1.Text = $"Logged in: {currentUser.Username}";
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void customizeToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

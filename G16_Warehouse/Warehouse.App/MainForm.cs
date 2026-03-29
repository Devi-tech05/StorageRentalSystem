namespace Warehouse.App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            logoutToolStripMenuItem.Image = SystemIcons.Shield.ToBitmap();
            editToolStripMenuItem.Image = SystemIcons.Question.ToBitmap();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestForm testForm = new();
            testForm.MdiParent = this;
            testForm.Show();
        }
    }
}

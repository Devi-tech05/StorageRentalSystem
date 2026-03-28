namespace Warehouse.App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestForm testForm = new();
            testForm.MdiParent = this;
            testForm.Show();
        }
    }
}

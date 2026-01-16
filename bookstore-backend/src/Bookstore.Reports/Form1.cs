namespace Bookstore.Reports
{
    public partial class Relatorio : Form
    {
        public Relatorio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var frm = new frmReport())
            {
                frm.ShowDialog();
            }
        }
    }
}

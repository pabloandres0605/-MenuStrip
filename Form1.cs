namespace MenuStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            miNuevo.ShortcutKeys = Keys.Control | Keys.N;
        }

        private void miNuevo_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
        }

        private void miSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void miAjuste_CheckedChanged(object sender, EventArgs e)
        {
            txtEditor.WordWrap = miAjuste.Checked;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void txtEditor_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
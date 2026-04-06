namespace Actividad2_
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void datosPersonalesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void saludoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Saludo s = new Saludo();
            s.Show();
            this.Hide();
        }

        private void datosPersonalesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Informacionpersonal f = new Informacionpersonal();
            f.Show();
            this.Hide();
        }

        private void operacionesBasicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Operacionesbasicas op = new Operacionesbasicas();
            op.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

namespace TelasIntegradasBancoDeDados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmArtistas exibeArtistas = new frmArtistas();
            this.Hide();
            exibeArtistas.ShowDialog();
        }

        private void btn_telaMusicas_Click(object sender, EventArgs e)
        {
            frmMusicas exibeMusicas = new frmMusicas();
            this.Hide();
            exibeMusicas.ShowDialog();
        }

        private void btn_telaAlbuns_Click(object sender, EventArgs e)
        {
            frmAlbuns exibeAlbuns = new frmAlbuns();
            this.Hide();
            exibeAlbuns.ShowDialog();
        }
    }
}

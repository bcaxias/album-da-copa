using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Album_da_Copa
{
    public partial class UserControl1 : UserControl
    {
        public string[] Registro { get; private set; }

        public event EventHandler OnFavoritar;
        public event EventHandler OnCheck;
        public event EventHandler OnVisualizar;
        public event EventHandler OnExcluir;

        public UserControl1()
        {
            InitializeComponent();
        }


        public void CarregarDados(string[] registro)
        {
            Registro = registro;

            lblNomeFigurinha.Text = registro[1];
            lblStatus.Text = registro[5];
            lblStatusDesejo.Text = registro[6];
            lblSelecao.Text = registro[4];
            lblTipo.Text = registro[3];

            if (File.Exists(registro[2]))
            {
                pcbImagem.Image = Image.FromFile(registro[2]);
                pcbImagem.SizeMode = PictureBoxSizeMode.Zoom;
            }

            AtualizarCoracao();
            AtualizarCheck();
        }




        void AtualizarCoracao()
        {
            if (Registro[6].Trim().ToLower() == "desejo")
            {
                btnCoracao.BackColor = Color.Red;
                btnCoracao.ForeColor = Color.White;
            }
            else
            {
                btnCoracao.BackColor = SystemColors.Control;
                btnCoracao.ForeColor = Color.Black;
            }
        }



        void AtualizarCheck()
        {
            if (Registro[5].Trim().ToLower() == "obtido")
            {
                btnCheck.BackColor = Color.Green;
                btnCheck.ForeColor = Color.White;
            }
            else
            {
                btnCheck.BackColor = SystemColors.Control;
                btnCheck.ForeColor = Color.Black;
            }
        }



        public void AtualizarStatus(string novoStatus)
        {
            Registro[5] = novoStatus;
            lblStatus.Text = novoStatus;
            AtualizarCheck();
        }



        public void AtualizarDesejo(string novoDesejo)
        {
            Registro[6] = novoDesejo;
            lblStatusDesejo.Text = novoDesejo;
            AtualizarCoracao();
        }



        public void LiberarImagem()
        {
            if (pcbImagem.Image != null)
            {
                pcbImagem.Image.Dispose();
                pcbImagem.Image = null;
            }
        }



        private void btnCoracao_Click(object sender, EventArgs e) => OnFavoritar?.Invoke(this, e);
        private void btnCheck_Click(object sender, EventArgs e) => OnCheck?.Invoke(this, e);
        private void btnOlho_Click(object sender, EventArgs e) => OnVisualizar?.Invoke(this, e);
        private void btnLixeira_Click(object sender, EventArgs e) => OnExcluir?.Invoke(this, e);
    }
}
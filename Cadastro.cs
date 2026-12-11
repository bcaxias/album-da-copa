using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Drawing2D;

namespace Album_da_Copa
{
    public partial class Cadastro : Form
    {
        private string caminhoImagem = "";
        private string[] _registro = null;

        public Cadastro()
        {
            InitializeComponent();
            menuStrip1.BackColor = Color.FromArgb(20, 20, 20);
            menuStrip1.ForeColor = Color.White;
            panel1.BackColor = Color.FromArgb(20, 20, 20);
        }




        public Cadastro(string[] registro) : this()
        {
            _registro = registro;
            CarregarDadosParaEdicao();
        }




        void CarregarDadosParaEdicao()
        {
            txtNomeFigurinha.Text = _registro[1];
            caminhoImagem = _registro[2];
            cbSelecao.Text = _registro[4];

            if (File.Exists(_registro[2]))
            {
                pcbFigurinha.Image = Image.FromFile(_registro[2]);
                pcbFigurinha.SizeMode = PictureBoxSizeMode.StretchImage;
            }

            if (_registro[3].Trim().ToLower() == "comum")
                rbComum.Checked = true;
            else
                rbEspecial.Checked = true;

            if (_registro[5].Trim().ToLower() == "obtido")
                rbObtido.Checked = true;
            else
                rbNaoObtido.Checked = true;

            if (_registro[6].Trim().ToLower() == "desejo")
                rbDesejo.Checked = true;
            else
                rbNaoDesejo.Checked = true;

            this.Text = "Editar Figurinha";
            btnSalvar.Text = "Salvar Alterações";
            txtNomeFigurinha.Enabled = false;
        }




        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog janela = new OpenFileDialog();
            janela.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            if (janela.ShowDialog() == DialogResult.OK)
            {
                caminhoImagem = janela.FileName;
                pcbFigurinha.Image = Image.FromFile(janela.FileName);
                pcbFigurinha.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }




        private void btnRemover_Click_1(object sender, EventArgs e)
        {
            pcbFigurinha.Image = null;
            caminhoImagem = "";
        }




        bool ArquivoExiste(string Caminho)
        {
            return File.Exists(Caminho);
        }




        void GravarArquivo(string Caminho, string Conteudo)
        {
            string pasta = Path.GetDirectoryName(Caminho);
            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            File.WriteAllText(Caminho, Conteudo);
        }




        string GetDirArquivo(string TipoCadastro, string NomeArquivo)
        {
            string raiz = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(raiz, TipoCadastro, NomeArquivo + ".txt");
        }




        string VerificarTipo()
        {
            return rbComum.Checked ? rbComum.Text : rbEspecial.Text;
        }




        string StatusObtencao()
        {
            return rbObtido.Checked ? rbObtido.Text : rbNaoObtido.Text;
        }



        string StatusDesejo()
        {
            return rbDesejo.Checked ? rbDesejo.Text : rbNaoDesejo.Text;
        }



        string GetCadastro()
        {
            return
                "NOME=" + txtNomeFigurinha.Text + Environment.NewLine +
                "IMAGEM=" + caminhoImagem + Environment.NewLine +
                "TIPO=" + VerificarTipo() + Environment.NewLine +
                "SELECAO=" + cbSelecao.Text + Environment.NewLine +
                "STATUS=" + StatusObtencao() + Environment.NewLine +
                "DESEJO=" + StatusDesejo();
        }




        void Salvar()
        {
            if (string.IsNullOrEmpty(txtNomeFigurinha.Text))
            {
                MessageBox.Show("A figurinha precisa ter um nome!");
                return;
            }

            if (pcbFigurinha.Image == null)
            {
                MessageBox.Show("A figurinha precisa ter uma imagem!");
                return;
            }

            if (!rbComum.Checked && !rbEspecial.Checked)
            {
                MessageBox.Show("Selecione se a figurinha é Comum ou Especial!");
                return;
            }

            if (!rbObtido.Checked && !rbNaoObtido.Checked)
            {
                MessageBox.Show("Selecione o status de obtenção da figurinha!");
                return;
            }

            if (!rbDesejo.Checked && !rbNaoDesejo.Checked)
            {
                MessageBox.Show("Selecione o status de desejo da figurinha!");
                return;
            }

            if (cbSelecao.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione a seleção do jogador!");
                return;
            }

            try
            {
                string diretorio;

                if (_registro != null)
                {
                    diretorio = _registro[0];
                }
                else
                {
                    diretorio = GetDirArquivo("Figurinhas", txtNomeFigurinha.Text);

                    if (ArquivoExiste(diretorio))
                    {
                        MessageBox.Show("Já existe uma figurinha com esse nome!");
                        return;
                    }
                }

                GravarArquivo(diretorio, GetCadastro());
                MessageBox.Show("Salvo com sucesso!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao salvar: " + ex.Message);
            }
        }





        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
    }
}
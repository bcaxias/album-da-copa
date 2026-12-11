using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Album_da_Copa
{
    public partial class Lista_de_Figurinhas : Form
    {
        string[] _arquivos;
        List<string[]> _lista = new List<string[]>();
        string _filtroStatus = "";
        UserControl1 _cardSelecionado;

        public Lista_de_Figurinhas()
        {
            InitializeComponent();
            CarregarCadastros(txtFiltrar.Text);

            menuStrip1.BackColor = Color.FromArgb(20, 20, 20);
            menuStrip1.ForeColor = Color.White;
            panel2.BackColor = Color.FromArgb(20, 20, 20);
        }




        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }





        void CarregarArquivos()
        {
            string caminho = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Figurinhas");

            if (!Directory.Exists(caminho))
            {
                _arquivos = null;
                return;
            }

            try
            {
                _arquivos = Directory.GetFiles(caminho, "*.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar arquivos: " + ex.Message);
            }
        }






        void CarregarConteudo()
        {
            if (_arquivos == null || _arquivos.Length == 0)
                return;

            string[] conteudoDoArquivo;
            _lista.Clear();

            try
            {
                for (int i = 0; i < _arquivos.Length; i++)
                {
                    conteudoDoArquivo = File.ReadAllLines(_arquivos[i]);

                    string[] registro = new string[7];
                    registro[0] = _arquivos[i];
                    registro[1] = conteudoDoArquivo[0].Replace("NOME=", "");
                    registro[2] = conteudoDoArquivo[1].Replace("IMAGEM=", "");
                    registro[3] = conteudoDoArquivo[2].Replace("TIPO=", "");
                    registro[4] = conteudoDoArquivo[3].Replace("SELECAO=", "");
                    registro[5] = conteudoDoArquivo[4].Replace("STATUS=", "");
                    registro[6] = conteudoDoArquivo[5].Replace("DESEJO=", "");

                    _lista.Add(registro);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao carregar os conteúdos: " + ex.Message);
            }
        }






        void FiltrarLista(string filtro)
        {
            if (!string.IsNullOrEmpty(filtro))
            {
                List<string[]> listaFiltrada = new List<string[]>();

                for (int i = 0; i < _lista.Count; i++)
                {
                    if (_lista[i][1].ToLower().Contains(filtro.ToLower()))
                        listaFiltrada.Add(_lista[i]);
                }

                _lista.Clear();
                _lista = listaFiltrada;
            }

            if (_filtroStatus == "obtido")
            {
                List<string[]> listaFiltrada = new List<string[]>();

                for (int i = 0; i < _lista.Count; i++)
                {
                    if (_lista[i][5].Trim().ToLower() == "obtido")
                        listaFiltrada.Add(_lista[i]);
                }

                _lista.Clear();
                _lista = listaFiltrada;
            }

            if (_filtroStatus == "desejado")
            {
                List<string[]> listaFiltrada = new List<string[]>();

                for (int i = 0; i < _lista.Count; i++)
                {
                    if (_lista[i][6].Trim().ToLower() == "desejo")
                        listaFiltrada.Add(_lista[i]);
                }

                _lista.Clear();
                _lista = listaFiltrada;
            }
        }






        void CarregarPainel()
        {
            pnPainel.SuspendLayout();
            pnPainel.Controls.Clear();

            int posY = 0;

            for (int i = 0; i < _lista.Count; i++)
            {
                string[] item = _lista[i];

                UserControl1 card = new UserControl1();
                card.CarregarDados(item);
                card.Width = pnPainel.Width - 25;
                card.Location = new System.Drawing.Point(0, posY);

                card.OnExcluir += ExcluirFigurinha;
                card.OnFavoritar += AlternarDesejo;
                card.OnCheck += AlternarStatus;
                card.OnVisualizar += VisualizarFigurinha;

                pnPainel.Controls.Add(card);
                posY += card.Height + 5;
            }

            pnPainel.AutoScroll = true;
            pnPainel.ResumeLayout();
        }





        void CarregarCadastros(string filtro)
        {
            CarregarArquivos();
            CarregarConteudo();
            FiltrarLista(filtro);
            CarregarPainel();
        }





        void ExcluirFigurinha(object sender, EventArgs e)
        {
            _cardSelecionado = (UserControl1)sender;

            DialogResult resposta = MessageBox.Show(
                "Deseja excluir a figurinha " + _cardSelecionado.Registro[1] + "?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                string caminho = _cardSelecionado.Registro[0];
                _cardSelecionado.LiberarImagem();
                pnPainel.Controls.Remove(_cardSelecionado);
                _cardSelecionado.Dispose();
                pnPainel.Refresh();
                File.Delete(caminho);
                if (!File.Exists(caminho))
                {
                    _arquivos = null;
                    _lista.Clear();
                    CarregarCadastros(txtFiltrar.Text);
                }
            }
        }





        void AlternarDesejo(object sender, EventArgs e)
        {
            _cardSelecionado = (UserControl1)sender;

            string novoDesejo = _cardSelecionado.Registro[6].Trim().ToLower() == "desejo"
                ? "Não desejo"
                : "Desejo";

            string[] conteudo = {
                "NOME="    + _cardSelecionado.Registro[1],
                "IMAGEM="  + _cardSelecionado.Registro[2],
                "TIPO="    + _cardSelecionado.Registro[3],
                "SELECAO=" + _cardSelecionado.Registro[4],
                "STATUS="  + _cardSelecionado.Registro[5],
                "DESEJO="  + novoDesejo
            };

            try
            {
                File.WriteAllLines(_cardSelecionado.Registro[0], conteudo);
                _cardSelecionado.AtualizarDesejo(novoDesejo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao atualizar desejo: " + ex.Message);
            }
        }





        void AlternarStatus(object sender, EventArgs e)
        {
            _cardSelecionado = (UserControl1)sender;

            string novoStatus = _cardSelecionado.Registro[5].Trim().ToLower() == "obtido"
                ? "Não Obtido"
                : "Obtido";

            string[] conteudo = {
                "NOME="    + _cardSelecionado.Registro[1],
                "IMAGEM="  + _cardSelecionado.Registro[2],
                "TIPO="    + _cardSelecionado.Registro[3],
                "SELECAO=" + _cardSelecionado.Registro[4],
                "STATUS="  + novoStatus,
                "DESEJO="  + _cardSelecionado.Registro[6]
            };

            try
            {
                File.WriteAllLines(_cardSelecionado.Registro[0], conteudo);
                _cardSelecionado.AtualizarStatus(novoStatus);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao atualizar status: " + ex.Message);
            }
        }





        void VisualizarFigurinha(object sender, EventArgs e)
        {
            _cardSelecionado = (UserControl1)sender;
            Cadastro frm = new Cadastro(_cardSelecionado.Registro);
            frm.ShowDialog();
            CarregarCadastros(txtFiltrar.Text);
        }





        private void btnObtido_Click(object sender, EventArgs e)
        {
            if (_filtroStatus == "obtido")
            {
                _filtroStatus = "";
                btnObtido.BackColor = SystemColors.Control;
                btnObtido.ForeColor = Color.Black;
            }
            else
            {
                _filtroStatus = "obtido";
                btnObtido.BackColor = Color.Green;
                btnObtido.ForeColor = Color.White;
                btnDesejado.BackColor = SystemColors.Control;
                btnDesejado.ForeColor = Color.Black;
            }

            CarregarCadastros(txtFiltrar.Text);
        }




        private void btnDesejado_Click(object sender, EventArgs e)
        {
            if (_filtroStatus == "desejado")
            {
                _filtroStatus = "";
                btnDesejado.BackColor = SystemColors.Control;
                btnDesejado.ForeColor = Color.Black;
            }
            else
            {
                _filtroStatus = "desejado";
                btnDesejado.BackColor = Color.Red;
                btnDesejado.ForeColor = Color.White;
                btnObtido.BackColor = SystemColors.Control;
                btnObtido.ForeColor = Color.Black;
            }

            CarregarCadastros(txtFiltrar.Text);
        }




        private void txtFiltrar_TextChanged(object sender, EventArgs e)
        {
            CarregarCadastros(txtFiltrar.Text);
        }
    }
}
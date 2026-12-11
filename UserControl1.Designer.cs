namespace Album_da_Copa
{
    partial class UserControl1
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNomeFigurinha = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblSelecao = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnLixeira = new System.Windows.Forms.Button();
            this.btnOlho = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnCoracao = new System.Windows.Forms.Button();
            this.lblStatusTitulo = new System.Windows.Forms.Label();
            this.lblSelecaoTitulo = new System.Windows.Forms.Label();
            this.lblTipoTitulo = new System.Windows.Forms.Label();
            this.lblStatusDesejoTitulo = new System.Windows.Forms.Label();
            this.lblStatusDesejo = new System.Windows.Forms.Label();
            this.pcbImagem = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagem)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNomeFigurinha
            // 
            this.lblNomeFigurinha.AutoSize = true;
            this.lblNomeFigurinha.Location = new System.Drawing.Point(127, 18);
            this.lblNomeFigurinha.Name = "lblNomeFigurinha";
            this.lblNomeFigurinha.Size = new System.Drawing.Size(121, 16);
            this.lblNomeFigurinha.TabIndex = 10;
            this.lblNomeFigurinha.Text = "Nome da Figurinha";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(319, 100);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(46, 16);
            this.lblTipo.TabIndex = 12;
            this.lblTipo.Text = "RARO";
            // 
            // lblSelecao
            // 
            this.lblSelecao.AutoSize = true;
            this.lblSelecao.Location = new System.Drawing.Point(319, 61);
            this.lblSelecao.Name = "lblSelecao";
            this.lblSelecao.Size = new System.Drawing.Size(54, 16);
            this.lblSelecao.TabIndex = 13;
            this.lblSelecao.Text = "BRASIL";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(127, 61);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(58, 16);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "OBTIDO";
            // 
            // btnLixeira
            // 
            this.btnLixeira.Location = new System.Drawing.Point(539, 96);
            this.btnLixeira.Name = "btnLixeira";
            this.btnLixeira.Size = new System.Drawing.Size(65, 23);
            this.btnLixeira.TabIndex = 18;
            this.btnLixeira.Text = "🗑";
            this.btnLixeira.UseVisualStyleBackColor = true;
            this.btnLixeira.Click += new System.EventHandler(this.btnLixeira_Click);
            // 
            // btnOlho
            // 
            this.btnOlho.Location = new System.Drawing.Point(539, 67);
            this.btnOlho.Name = "btnOlho";
            this.btnOlho.Size = new System.Drawing.Size(65, 23);
            this.btnOlho.TabIndex = 17;
            this.btnOlho.Text = "👁";
            this.btnOlho.UseVisualStyleBackColor = true;
            this.btnOlho.Click += new System.EventHandler(this.btnOlho_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Location = new System.Drawing.Point(539, 11);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(65, 23);
            this.btnCheck.TabIndex = 16;
            this.btnCheck.Text = "🆗";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // btnCoracao
            // 
            this.btnCoracao.Location = new System.Drawing.Point(539, 38);
            this.btnCoracao.Name = "btnCoracao";
            this.btnCoracao.Size = new System.Drawing.Size(65, 23);
            this.btnCoracao.TabIndex = 15;
            this.btnCoracao.Text = "❤";
            this.btnCoracao.UseVisualStyleBackColor = true;
            this.btnCoracao.Click += new System.EventHandler(this.btnCoracao_Click);
            // 
            // lblStatusTitulo
            // 
            this.lblStatusTitulo.AutoSize = true;
            this.lblStatusTitulo.Location = new System.Drawing.Point(127, 45);
            this.lblStatusTitulo.Name = "lblStatusTitulo";
            this.lblStatusTitulo.Size = new System.Drawing.Size(125, 16);
            this.lblStatusTitulo.TabIndex = 19;
            this.lblStatusTitulo.Text = "Status de Obtencao";
            // 
            // lblSelecaoTitulo
            // 
            this.lblSelecaoTitulo.AutoSize = true;
            this.lblSelecaoTitulo.Location = new System.Drawing.Point(319, 45);
            this.lblSelecaoTitulo.Name = "lblSelecaoTitulo";
            this.lblSelecaoTitulo.Size = new System.Drawing.Size(58, 16);
            this.lblSelecaoTitulo.TabIndex = 20;
            this.lblSelecaoTitulo.Text = "Seleção";
            // 
            // lblTipoTitulo
            // 
            this.lblTipoTitulo.AutoSize = true;
            this.lblTipoTitulo.Location = new System.Drawing.Point(319, 84);
            this.lblTipoTitulo.Name = "lblTipoTitulo";
            this.lblTipoTitulo.Size = new System.Drawing.Size(112, 16);
            this.lblTipoTitulo.TabIndex = 21;
            this.lblTipoTitulo.Text = "Tipo de Figurinha";
            // 
            // lblStatusDesejoTitulo
            // 
            this.lblStatusDesejoTitulo.AutoSize = true;
            this.lblStatusDesejoTitulo.Location = new System.Drawing.Point(127, 84);
            this.lblStatusDesejoTitulo.Name = "lblStatusDesejoTitulo";
            this.lblStatusDesejoTitulo.Size = new System.Drawing.Size(110, 16);
            this.lblStatusDesejoTitulo.TabIndex = 22;
            this.lblStatusDesejoTitulo.Text = "Status de Desejo";
            // 
            // lblStatusDesejo
            // 
            this.lblStatusDesejo.AutoSize = true;
            this.lblStatusDesejo.Location = new System.Drawing.Point(127, 100);
            this.lblStatusDesejo.Name = "lblStatusDesejo";
            this.lblStatusDesejo.Size = new System.Drawing.Size(80, 16);
            this.lblStatusDesejo.TabIndex = 23;
            this.lblStatusDesejo.Text = "DESEJADO";
            // 
            // pcbImagem
            // 
            this.pcbImagem.Image = global::Album_da_Copa.Properties.Resources.Neymar;
            this.pcbImagem.Location = new System.Drawing.Point(3, 3);
            this.pcbImagem.Name = "pcbImagem";
            this.pcbImagem.Size = new System.Drawing.Size(118, 122);
            this.pcbImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbImagem.TabIndex = 1;
            this.pcbImagem.TabStop = false;
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblStatusDesejo);
            this.Controls.Add(this.lblStatusDesejoTitulo);
            this.Controls.Add(this.lblTipoTitulo);
            this.Controls.Add(this.lblSelecaoTitulo);
            this.Controls.Add(this.lblStatusTitulo);
            this.Controls.Add(this.btnLixeira);
            this.Controls.Add(this.btnOlho);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnCoracao);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblSelecao);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblNomeFigurinha);
            this.Controls.Add(this.pcbImagem);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(610, 128);
            ((System.ComponentModel.ISupportInitialize)(this.pcbImagem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pcbImagem;
        private System.Windows.Forms.Label lblNomeFigurinha;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblSelecao;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnLixeira;
        private System.Windows.Forms.Button btnOlho;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnCoracao;
        private System.Windows.Forms.Label lblStatusTitulo;
        private System.Windows.Forms.Label lblSelecaoTitulo;
        private System.Windows.Forms.Label lblTipoTitulo;
        private System.Windows.Forms.Label lblStatusDesejoTitulo;
        private System.Windows.Forms.Label lblStatusDesejo;
    }
}

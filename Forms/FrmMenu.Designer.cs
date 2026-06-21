namespace LojaInformatica.Forms
{
    partial class FrmMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            btnProdutos = new Button();
            btnClientes = new Button();
            btnVendas = new Button();
            btnGarantias = new Button();
            btnDevolucoes = new Button();
            btnReparacoes = new Button();
            btnRelatorios = new Button();
            btnAlertaStock = new Button();
            btnSair = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.HotTrack;
            lblTitulo.Location = new Point(302, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(293, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Loja de Informática";
            // 
            // btnProdutos
            // 
            btnProdutos.BackColor = SystemColors.GradientActiveCaption;
            btnProdutos.Location = new Point(29, 118);
            btnProdutos.Name = "btnProdutos";
            btnProdutos.Size = new Size(220, 50);
            btnProdutos.TabIndex = 1;
            btnProdutos.Text = "Produtos";
            btnProdutos.UseVisualStyleBackColor = false;
            btnProdutos.Click += btnProdutos_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = SystemColors.GradientActiveCaption;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Location = new Point(326, 118);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(200, 45);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVendas
            // 
            btnVendas.BackColor = SystemColors.GradientActiveCaption;
            btnVendas.FlatStyle = FlatStyle.Flat;
            btnVendas.Location = new Point(29, 206);
            btnVendas.Name = "btnVendas";
            btnVendas.Size = new Size(220, 45);
            btnVendas.TabIndex = 3;
            btnVendas.Text = "Vendas";
            btnVendas.UseVisualStyleBackColor = false;
            btnVendas.Click += btnVendas_Click;
            // 
            // btnGarantias
            // 
            btnGarantias.BackColor = SystemColors.GradientActiveCaption;
            btnGarantias.FlatStyle = FlatStyle.Flat;
            btnGarantias.Location = new Point(326, 206);
            btnGarantias.Name = "btnGarantias";
            btnGarantias.Size = new Size(200, 45);
            btnGarantias.TabIndex = 4;
            btnGarantias.Text = "Garantias";
            btnGarantias.UseVisualStyleBackColor = false;
            btnGarantias.Click += btnGarantias_Click;
            // 
            // btnDevolucoes
            // 
            btnDevolucoes.BackColor = SystemColors.GradientActiveCaption;
            btnDevolucoes.FlatStyle = FlatStyle.Flat;
            btnDevolucoes.Location = new Point(623, 206);
            btnDevolucoes.Name = "btnDevolucoes";
            btnDevolucoes.Size = new Size(200, 45);
            btnDevolucoes.TabIndex = 5;
            btnDevolucoes.Text = "Devoluções";
            btnDevolucoes.UseVisualStyleBackColor = false;
            btnDevolucoes.Click += btnDevolucoes_Click;
            // 
            // btnReparacoes
            // 
            btnReparacoes.BackColor = SystemColors.GradientActiveCaption;
            btnReparacoes.FlatStyle = FlatStyle.Flat;
            btnReparacoes.Location = new Point(623, 118);
            btnReparacoes.Name = "btnReparacoes";
            btnReparacoes.Size = new Size(200, 45);
            btnReparacoes.TabIndex = 6;
            btnReparacoes.Text = "Reparações";
            btnReparacoes.UseVisualStyleBackColor = false;
            btnReparacoes.Click += btnReparacoes_Click;
            // 
            // btnRelatorios
            // 
            btnRelatorios.BackColor = SystemColors.ScrollBar;
            btnRelatorios.FlatStyle = FlatStyle.Flat;
            btnRelatorios.Location = new Point(169, 318);
            btnRelatorios.Name = "btnRelatorios";
            btnRelatorios.Size = new Size(200, 45);
            btnRelatorios.TabIndex = 7;
            btnRelatorios.Text = "Relatórios";
            btnRelatorios.UseVisualStyleBackColor = false;
            btnRelatorios.Click += btnRelatorios_Click;
            // 
            // btnAlertaStock
            // 
            btnAlertaStock.BackColor = SystemColors.Info;
            btnAlertaStock.FlatStyle = FlatStyle.Flat;
            btnAlertaStock.Location = new Point(503, 318);
            btnAlertaStock.Name = "btnAlertaStock";
            btnAlertaStock.Size = new Size(200, 45);
            btnAlertaStock.TabIndex = 8;
            btnAlertaStock.Text = "Alerta Stock";
            btnAlertaStock.UseVisualStyleBackColor = false;
            btnAlertaStock.Click += btnAlertaStock_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.Brown;
            btnSair.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(363, 426);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(150, 40);
            btnSair.TabIndex = 9;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 504);
            Controls.Add(btnSair);
            Controls.Add(btnAlertaStock);
            Controls.Add(btnRelatorios);
            Controls.Add(btnReparacoes);
            Controls.Add(btnDevolucoes);
            Controls.Add(btnGarantias);
            Controls.Add(btnVendas);
            Controls.Add(btnClientes);
            Controls.Add(btnProdutos);
            Controls.Add(lblTitulo);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMenu";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Button btnProdutos;
        private Button btnClientes;
        private Button btnVendas;
        private Button btnGarantias;
        private Button btnDevolucoes;
        private Button btnReparacoes;
        private Button btnRelatorios;
        private Button btnAlertaStock;
        private Button btnSair;
    }
}
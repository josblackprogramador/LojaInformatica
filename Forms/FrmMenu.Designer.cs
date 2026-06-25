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
            btnProdutos = new Button();
            btnClientes = new Button();
            btnVendas = new Button();
            btnGarantias = new Button();
            btnDevolucoes = new Button();
            btnReparacoes = new Button();
            btnRelatorios = new Button();
            btnAlertaStock = new Button();
            btnSair = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            lblTitulo = new Label();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnProdutos
            // 
            btnProdutos.BackColor = SystemColors.GradientActiveCaption;
            btnProdutos.Location = new Point(0, 79);
            btnProdutos.Name = "btnProdutos";
            btnProdutos.Size = new Size(298, 53);
            btnProdutos.TabIndex = 1;
            btnProdutos.Text = "Produtos";
            btnProdutos.UseVisualStyleBackColor = false;
            btnProdutos.Click += btnProdutos_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = SystemColors.GradientActiveCaption;
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Location = new Point(6, 138);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(285, 52);
            btnClientes.TabIndex = 2;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVendas
            // 
            btnVendas.BackColor = SystemColors.GradientActiveCaption;
            btnVendas.FlatStyle = FlatStyle.Flat;
            btnVendas.Location = new Point(0, 18);
            btnVendas.Name = "btnVendas";
            btnVendas.Size = new Size(291, 55);
            btnVendas.TabIndex = 3;
            btnVendas.Text = "Vendas";
            btnVendas.UseVisualStyleBackColor = false;
            btnVendas.Click += btnVendas_Click;
            // 
            // btnGarantias
            // 
            btnGarantias.BackColor = SystemColors.GradientActiveCaption;
            btnGarantias.FlatStyle = FlatStyle.Flat;
            btnGarantias.Location = new Point(6, 196);
            btnGarantias.Name = "btnGarantias";
            btnGarantias.Size = new Size(285, 47);
            btnGarantias.TabIndex = 4;
            btnGarantias.Text = "Garantias";
            btnGarantias.UseVisualStyleBackColor = false;
            btnGarantias.Click += btnGarantias_Click;
            // 
            // btnDevolucoes
            // 
            btnDevolucoes.BackColor = SystemColors.GradientActiveCaption;
            btnDevolucoes.FlatStyle = FlatStyle.Flat;
            btnDevolucoes.Location = new Point(6, 305);
            btnDevolucoes.Name = "btnDevolucoes";
            btnDevolucoes.Size = new Size(285, 45);
            btnDevolucoes.TabIndex = 5;
            btnDevolucoes.Text = "Devoluções";
            btnDevolucoes.UseVisualStyleBackColor = false;
            btnDevolucoes.Click += btnDevolucoes_Click;
            // 
            // btnReparacoes
            // 
            btnReparacoes.BackColor = SystemColors.GradientActiveCaption;
            btnReparacoes.FlatStyle = FlatStyle.Flat;
            btnReparacoes.Location = new Point(6, 249);
            btnReparacoes.Name = "btnReparacoes";
            btnReparacoes.Size = new Size(285, 50);
            btnReparacoes.TabIndex = 6;
            btnReparacoes.Text = "Reparações";
            btnReparacoes.UseVisualStyleBackColor = false;
            btnReparacoes.Click += btnReparacoes_Click;
            // 
            // btnRelatorios
            // 
            btnRelatorios.BackColor = SystemColors.ScrollBar;
            btnRelatorios.FlatStyle = FlatStyle.Flat;
            btnRelatorios.Location = new Point(6, 407);
            btnRelatorios.Name = "btnRelatorios";
            btnRelatorios.Size = new Size(285, 45);
            btnRelatorios.TabIndex = 7;
            btnRelatorios.Text = "Relatórios";
            btnRelatorios.UseVisualStyleBackColor = false;
            btnRelatorios.Click += btnRelatorios_Click;
            // 
            // btnAlertaStock
            // 
            btnAlertaStock.BackColor = SystemColors.Info;
            btnAlertaStock.FlatStyle = FlatStyle.Flat;
            btnAlertaStock.Location = new Point(6, 356);
            btnAlertaStock.Name = "btnAlertaStock";
            btnAlertaStock.Size = new Size(285, 45);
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
            btnSair.Location = new Point(6, 458);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(292, 40);
            btnSair.TabIndex = 9;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(224, 224, 224);
            groupBox1.Controls.Add(btnVendas);
            groupBox1.Controls.Add(btnSair);
            groupBox1.Controls.Add(btnProdutos);
            groupBox1.Controls.Add(btnRelatorios);
            groupBox1.Controls.Add(btnAlertaStock);
            groupBox1.Controls.Add(btnClientes);
            groupBox1.Controls.Add(btnGarantias);
            groupBox1.Controls.Add(btnDevolucoes);
            groupBox1.Controls.Add(btnReparacoes);
            groupBox1.Location = new Point(12, 92);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(291, 504);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(224, 224, 224);
            groupBox2.Controls.Add(lblTitulo);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(856, 92);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Stencil", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.HotTrack;
            lblTitulo.Location = new Point(301, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(289, 29);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Loja de Informática";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.FromArgb(255, 224, 192);
            groupBox3.Location = new Point(316, 123);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(552, 467);
            groupBox3.TabIndex = 12;
            groupBox3.TabStop = false;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 602);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMenu";
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnProdutos;
        private Button btnClientes;
        private Button btnVendas;
        private Button btnGarantias;
        private Button btnDevolucoes;
        private Button btnReparacoes;
        private Button btnRelatorios;
        private Button btnAlertaStock;
        private Button btnSair;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblTitulo;
        private GroupBox groupBox3;
    }
}
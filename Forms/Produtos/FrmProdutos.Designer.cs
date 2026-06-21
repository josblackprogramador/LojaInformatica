namespace LojaInformatica.Forms.Produtos
{
    partial class FrmProdutos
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
            pnlCampos = new Panel();
            lblAlerta = new Label();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnGravar = new Button();
            btnNovo = new Button();
            cmbFornecedor = new ComboBox();
            label9 = new Label();
            cmbCategoria = new ComboBox();
            label8 = new Label();
            cmbTipo = new ComboBox();
            label7 = new Label();
            txtNivelMinimo = new TextBox();
            label6 = new Label();
            txtQtdStock = new TextBox();
            label5 = new Label();
            txtPreco = new TextBox();
            label4 = new Label();
            txtDescricao = new TextBox();
            label3 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            txtCodigo = new TextBox();
            label1 = new Label();
            pnlDireito = new Panel();
            dgvProdutos = new DataGridView();
            btnLimpar = new Button();
            btnPesquisar = new Button();
            txtPesquisa = new TextBox();
            pnlCampos.SuspendLayout();
            pnlDireito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // pnlCampos
            // 
            pnlCampos.BorderStyle = BorderStyle.FixedSingle;
            pnlCampos.Controls.Add(lblAlerta);
            pnlCampos.Controls.Add(btnEliminar);
            pnlCampos.Controls.Add(btnEditar);
            pnlCampos.Controls.Add(btnGravar);
            pnlCampos.Controls.Add(btnNovo);
            pnlCampos.Controls.Add(cmbFornecedor);
            pnlCampos.Controls.Add(label9);
            pnlCampos.Controls.Add(cmbCategoria);
            pnlCampos.Controls.Add(label8);
            pnlCampos.Controls.Add(cmbTipo);
            pnlCampos.Controls.Add(label7);
            pnlCampos.Controls.Add(txtNivelMinimo);
            pnlCampos.Controls.Add(label6);
            pnlCampos.Controls.Add(txtQtdStock);
            pnlCampos.Controls.Add(label5);
            pnlCampos.Controls.Add(txtPreco);
            pnlCampos.Controls.Add(label4);
            pnlCampos.Controls.Add(txtDescricao);
            pnlCampos.Controls.Add(label3);
            pnlCampos.Controls.Add(txtNome);
            pnlCampos.Controls.Add(label2);
            pnlCampos.Controls.Add(txtCodigo);
            pnlCampos.Controls.Add(label1);
            pnlCampos.Location = new Point(3, 2);
            pnlCampos.Name = "pnlCampos";
            pnlCampos.Size = new Size(406, 481);
            pnlCampos.TabIndex = 0;
            // 
            // lblAlerta
            // 
            lblAlerta.AutoSize = true;
            lblAlerta.Location = new Point(310, 71);
            lblAlerta.Name = "lblAlerta";
            lblAlerta.Size = new Size(0, 25);
            lblAlerta.TabIndex = 22;
            lblAlerta.Visible = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Location = new Point(289, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(112, 34);
            btnEliminar.TabIndex = 21;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.Highlight;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Location = new Point(121, 432);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(112, 34);
            btnEditar.TabIndex = 20;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnGravar
            // 
            btnGravar.BackColor = SystemColors.Highlight;
            btnGravar.FlatStyle = FlatStyle.Flat;
            btnGravar.ForeColor = SystemColors.ControlText;
            btnGravar.Location = new Point(239, 432);
            btnGravar.Name = "btnGravar";
            btnGravar.Size = new Size(112, 34);
            btnGravar.TabIndex = 19;
            btnGravar.Text = "Gravar";
            btnGravar.UseVisualStyleBackColor = false;
            btnGravar.Click += btnGravar_Click;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = SystemColors.Highlight;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.Location = new Point(3, 432);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(112, 34);
            btnNovo.TabIndex = 18;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // cmbFornecedor
            // 
            cmbFornecedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFornecedor.FormattingEnabled = true;
            cmbFornecedor.Location = new Point(107, 378);
            cmbFornecedor.Name = "cmbFornecedor";
            cmbFornecedor.Size = new Size(182, 33);
            cmbFornecedor.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(-1, 381);
            label9.Name = "label9";
            label9.Size = new Size(102, 25);
            label9.TabIndex = 16;
            label9.Text = "Fornecedor";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(92, 339);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(182, 33);
            cmbCategoria.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(-2, 339);
            label8.Name = "label8";
            label8.Size = new Size(88, 25);
            label8.TabIndex = 14;
            label8.Text = "Categoria";
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(56, 287);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(182, 33);
            cmbTipo.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 290);
            label7.Name = "label7";
            label7.Size = new Size(47, 25);
            label7.TabIndex = 12;
            label7.Text = "Tipo";
            // 
            // txtNivelMinimo
            // 
            txtNivelMinimo.Location = new Point(126, 235);
            txtNivelMinimo.Name = "txtNivelMinimo";
            txtNivelMinimo.Size = new Size(118, 31);
            txtNivelMinimo.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(-1, 241);
            label6.Name = "label6";
            label6.Size = new Size(121, 25);
            label6.TabIndex = 10;
            label6.Text = "Stock Mínimo";
            // 
            // txtQtdStock
            // 
            txtQtdStock.Location = new Point(60, 138);
            txtQtdStock.Name = "txtQtdStock";
            txtQtdStock.Size = new Size(139, 31);
            txtQtdStock.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(-1, 144);
            label5.Name = "label5";
            label5.Size = new Size(55, 25);
            label5.TabIndex = 8;
            label5.Text = "Stock";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(93, 189);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(144, 31);
            txtPreco.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(-2, 189);
            label4.Name = "label4";
            label4.Size = new Size(89, 25);
            label4.TabIndex = 6;
            label4.Text = "Preço (Kz)";
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(98, 87);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(144, 44);
            txtDescricao.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(-1, 90);
            label3.Name = "label3";
            label3.Size = new Size(88, 25);
            label3.TabIndex = 4;
            label3.Text = "Descrição";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(60, 50);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(139, 31);
            txtNome.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-1, 50);
            label2.Name = "label2";
            label2.Size = new Size(61, 25);
            label2.TabIndex = 2;
            label2.Text = "Nome";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(76, 9);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(139, 31);
            txtCodigo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(-1, 8);
            label1.Name = "label1";
            label1.Size = new Size(71, 25);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // pnlDireito
            // 
            pnlDireito.Controls.Add(dgvProdutos);
            pnlDireito.Controls.Add(btnLimpar);
            pnlDireito.Controls.Add(btnPesquisar);
            pnlDireito.Controls.Add(txtPesquisa);
            pnlDireito.Location = new Point(415, 6);
            pnlDireito.Name = "pnlDireito";
            pnlDireito.Size = new Size(512, 467);
            pnlDireito.TabIndex = 1;
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToOrderColumns = true;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(3, 47);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.RowHeadersWidth = 62;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(509, 413);
            dgvProdutos.TabIndex = 3;
            dgvProdutos.CellContentClick += dgvProdutos_CellContentClick;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(389, 6);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(112, 31);
            btnLimpar.TabIndex = 2;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnPesquisar
            // 
            btnPesquisar.Location = new Point(259, 6);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(102, 34);
            btnPesquisar.TabIndex = 1;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.UseVisualStyleBackColor = true;
            btnPesquisar.Click += btnPesquisar_Click;
            // 
            // txtPesquisa
            // 
            txtPesquisa.Location = new Point(15, 7);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.PlaceholderText = "Pesquisar";
            txtPesquisa.Size = new Size(220, 31);
            txtPesquisa.TabIndex = 0;
            // 
            // FrmProdutos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 478);
            Controls.Add(pnlDireito);
            Controls.Add(pnlCampos);
            Name = "FrmProdutos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += FrmProdutos_Load;
            pnlCampos.ResumeLayout(false);
            pnlCampos.PerformLayout();
            pnlDireito.ResumeLayout(false);
            pnlDireito.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCampos;
        private TextBox txtCodigo;
        private Label label1;
        private Label label2;
        private TextBox txtDescricao;
        private Label label3;
        private TextBox txtNome;
        private TextBox txtPreco;
        private Label label4;
        private TextBox txtNivelMinimo;
        private Label label6;
        private TextBox txtQtdStock;
        private Label label5;
        private Label label7;
        private Label label9;
        private ComboBox cmbCategoria;
        private Label label8;
        private ComboBox cmbTipo;
        private ComboBox cmbFornecedor;
        private Button btnNovo;
        private Button btnGravar;
        private Button btnEditar;
        private Button btnEliminar;
        private Panel pnlDireito;
        private Label lblAlerta;
        private TextBox txtPesquisa;
        private Button btnPesquisar;
        private Button btnLimpar;
        private DataGridView dgvProdutos;
    }
}
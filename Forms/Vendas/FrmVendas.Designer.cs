namespace LojaInformatica.Forms.Vendas
{
    partial class FrmVendas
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
            pnlVenda = new Panel();
            label5 = new Label();
            btnVerRecibo = new Button();
            btnNova = new Button();
            btnFinalizarVenda = new Button();
            lblTotal = new Label();
            dgvItens = new DataGridView();
            btnAdicionarItem = new Button();
            txtQuantidade = new TextBox();
            label3 = new Label();
            txtCodigoProduto = new TextBox();
            label2 = new Label();
            cmbCliente = new ComboBox();
            label1 = new Label();
            pnlDireito = new Panel();
            dgvVendas = new DataGridView();
            Nº = new DataGridViewTextBoxColumn();
            Cliente = new DataGridViewTextBoxColumn();
            Data = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            label4 = new Label();
            Produto = new DataGridViewTextBoxColumn();
            Qtd = new DataGridViewTextBoxColumn();
            Preço = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            pnlVenda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItens).BeginInit();
            pnlDireito.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVendas).BeginInit();
            SuspendLayout();
            // 
            // pnlVenda
            // 
            pnlVenda.Controls.Add(label5);
            pnlVenda.Controls.Add(btnVerRecibo);
            pnlVenda.Controls.Add(btnNova);
            pnlVenda.Controls.Add(btnFinalizarVenda);
            pnlVenda.Controls.Add(lblTotal);
            pnlVenda.Controls.Add(dgvItens);
            pnlVenda.Controls.Add(btnAdicionarItem);
            pnlVenda.Controls.Add(txtQuantidade);
            pnlVenda.Controls.Add(label3);
            pnlVenda.Controls.Add(txtCodigoProduto);
            pnlVenda.Controls.Add(label2);
            pnlVenda.Controls.Add(cmbCliente);
            pnlVenda.Controls.Add(label1);
            pnlVenda.Location = new Point(12, 12);
            pnlVenda.Name = "pnlVenda";
            pnlVenda.Size = new Size(549, 657);
            pnlVenda.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Highlight;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(176, 19);
            label5.Name = "label5";
            label5.Size = new Size(136, 32);
            label5.TabIndex = 13;
            label5.Text = "NovaVenda";
            // 
            // btnVerRecibo
            // 
            btnVerRecibo.BackColor = SystemColors.Highlight;
            btnVerRecibo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVerRecibo.Location = new Point(364, 570);
            btnVerRecibo.Name = "btnVerRecibo";
            btnVerRecibo.Size = new Size(149, 41);
            btnVerRecibo.TabIndex = 12;
            btnVerRecibo.Text = "Recibo";
            btnVerRecibo.UseVisualStyleBackColor = false;
            btnVerRecibo.Click += btnVerRecibo_Click;
            // 
            // btnNova
            // 
            btnNova.BackColor = SystemColors.Highlight;
            btnNova.FlatStyle = FlatStyle.Flat;
            btnNova.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNova.Location = new Point(203, 570);
            btnNova.Name = "btnNova";
            btnNova.Size = new Size(143, 41);
            btnNova.TabIndex = 11;
            btnNova.Text = "Nova";
            btnNova.UseVisualStyleBackColor = false;
            btnNova.Click += btnNova_Click;
            // 
            // btnFinalizarVenda
            // 
            btnFinalizarVenda.BackColor = Color.GreenYellow;
            btnFinalizarVenda.FlatStyle = FlatStyle.Flat;
            btnFinalizarVenda.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFinalizarVenda.Location = new Point(17, 570);
            btnFinalizarVenda.Name = "btnFinalizarVenda";
            btnFinalizarVenda.Size = new Size(164, 41);
            btnFinalizarVenda.TabIndex = 10;
            btnFinalizarVenda.Text = "Finalizar Venda";
            btnFinalizarVenda.UseVisualStyleBackColor = false;
            btnFinalizarVenda.Click += btnFinalizarVenda_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(27, 528);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(58, 25);
            lblTotal.TabIndex = 9;
            lblTotal.Text = "Total: ";
            // 
            // dgvItens
            // 
            dgvItens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItens.BackgroundColor = SystemColors.Window;
            dgvItens.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItens.Columns.AddRange(new DataGridViewColumn[] { Produto, Qtd, Preço, Subtotal });
            dgvItens.Location = new Point(17, 287);
            dgvItens.Name = "dgvItens";
            dgvItens.RowHeadersWidth = 62;
            dgvItens.Size = new Size(496, 225);
            dgvItens.TabIndex = 8;
            dgvItens.CellContentClick += dgvItens_CellContentClick;
            // 
            // btnAdicionarItem
            // 
            btnAdicionarItem.BackColor = SystemColors.Highlight;
            btnAdicionarItem.FlatStyle = FlatStyle.Flat;
            btnAdicionarItem.Location = new Point(23, 229);
            btnAdicionarItem.Name = "btnAdicionarItem";
            btnAdicionarItem.Size = new Size(112, 34);
            btnAdicionarItem.TabIndex = 7;
            btnAdicionarItem.Text = " Adicionar";
            btnAdicionarItem.UseVisualStyleBackColor = false;
            btnAdicionarItem.Click += btnAdicionarItem_Click;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(187, 173);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(150, 31);
            txtQuantidade.TabIndex = 6;
            txtQuantidade.Text = "1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(203, 139);
            label3.Name = "label3";
            label3.Size = new Size(109, 25);
            label3.TabIndex = 5;
            label3.Text = "Quantidade:";
            // 
            // txtCodigoProduto
            // 
            txtCodigoProduto.CharacterCasing = CharacterCasing.Upper;
            txtCodigoProduto.Location = new Point(17, 173);
            txtCodigoProduto.Name = "txtCodigoProduto";
            txtCodigoProduto.PlaceholderText = "Ex: PC-001";
            txtCodigoProduto.Size = new Size(150, 31);
            txtCodigoProduto.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 139);
            label2.Name = "label2";
            label2.Size = new Size(123, 25);
            label2.TabIndex = 3;
            label2.Text = "Cód. Produto:";
            // 
            // cmbCliente
            // 
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(17, 94);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(320, 33);
            cmbCliente.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 66);
            label1.Name = "label1";
            label1.Size = new Size(69, 25);
            label1.TabIndex = 1;
            label1.Text = "Cliente:";
            // 
            // pnlDireito
            // 
            pnlDireito.BorderStyle = BorderStyle.FixedSingle;
            pnlDireito.Controls.Add(dgvVendas);
            pnlDireito.Controls.Add(label4);
            pnlDireito.Location = new Point(581, 12);
            pnlDireito.Name = "pnlDireito";
            pnlDireito.Size = new Size(498, 657);
            pnlDireito.TabIndex = 1;
            // 
            // dgvVendas
            // 
            dgvVendas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVendas.BackgroundColor = SystemColors.HighlightText;
            dgvVendas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVendas.Columns.AddRange(new DataGridViewColumn[] { Nº, Cliente, Data, Total });
            dgvVendas.Location = new Point(15, 93);
            dgvVendas.Name = "dgvVendas";
            dgvVendas.RowHeadersWidth = 62;
            dgvVendas.Size = new Size(478, 225);
            dgvVendas.TabIndex = 1;
            // 
            // Nº
            // 
            Nº.HeaderText = "Nº";
            Nº.MinimumWidth = 8;
            Nº.Name = "Nº";
            // 
            // Cliente
            // 
            Cliente.HeaderText = "Cliente";
            Cliente.MinimumWidth = 8;
            Cliente.Name = "Cliente";
            // 
            // Data
            // 
            Data.HeaderText = "Data";
            Data.MinimumWidth = 8;
            Data.Name = "Data";
            // 
            // Total
            // 
            Total.HeaderText = "Total";
            Total.MinimumWidth = 8;
            Total.Name = "Total";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Highlight;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(130, 18);
            label4.Name = "label4";
            label4.Size = new Size(225, 32);
            label4.TabIndex = 0;
            label4.Text = "Histórico de Vendas";
            // 
            // Produto
            // 
            Produto.HeaderText = "Produto";
            Produto.MinimumWidth = 8;
            Produto.Name = "Produto";
            // 
            // Qtd
            // 
            Qtd.HeaderText = "Qtd";
            Qtd.MinimumWidth = 8;
            Qtd.Name = "Qtd";
            // 
            // Preço
            // 
            Preço.HeaderText = "Preço";
            Preço.MinimumWidth = 8;
            Preço.Name = "Preço";
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 8;
            Subtotal.Name = "Subtotal";
            // 
            // FrmVendas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1091, 673);
            Controls.Add(pnlDireito);
            Controls.Add(pnlVenda);
            Name = "FrmVendas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Processamento de Vendas";
            pnlVenda.ResumeLayout(false);
            pnlVenda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItens).EndInit();
            pnlDireito.ResumeLayout(false);
            pnlDireito.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVendas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlVenda;
        private Label label1;
        private TextBox txtCodigoProduto;
        private Label label2;
        private ComboBox cmbCliente;
        private Button btnAdicionarItem;
        private TextBox txtQuantidade;
        private Label label3;
        private DataGridView dgvItens;
        private Button btnVerRecibo;
        private Button btnNova;
        private Button btnFinalizarVenda;
        private Label lblTotal;
        private Panel pnlDireito;
        private DataGridView dgvVendas;
        private Label label4;
        private Label label5;
        private DataGridViewTextBoxColumn Nº;
        private DataGridViewTextBoxColumn Cliente;
        private DataGridViewTextBoxColumn Data;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Produto;
        private DataGridViewTextBoxColumn Qtd;
        private DataGridViewTextBoxColumn Preço;
        private DataGridViewTextBoxColumn Subtotal;
    }
}
namespace LojaInformatica.Forms.Devolucoes
{
    partial class FrmDevolucoes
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtIdVenda = new TextBox();
            txtMotivo = new TextBox();
            txtEstadoProduto = new TextBox();
            btnRegistar = new Button();
            dgvDevolucoes = new DataGridView();
            Venda = new DataGridViewTextBoxColumn();
            Cliente = new DataGridViewTextBoxColumn();
            Motivo = new DataGridViewTextBoxColumn();
            Data = new DataGridViewTextBoxColumn();
            Prazo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvDevolucoes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(35, 42);
            label1.Name = "label1";
            label1.Size = new Size(120, 32);
            label1.TabIndex = 0;
            label1.Text = "Nº Venda:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(35, 144);
            label2.Name = "label2";
            label2.Size = new Size(95, 32);
            label2.TabIndex = 1;
            label2.Text = "Motivo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(38, 241);
            label3.Name = "label3";
            label3.Size = new Size(181, 32);
            label3.TabIndex = 2;
            label3.Text = "Estado Produto:";
            // 
            // txtIdVenda
            // 
            txtIdVenda.Location = new Point(38, 88);
            txtIdVenda.Name = "txtIdVenda";
            txtIdVenda.Size = new Size(198, 31);
            txtIdVenda.TabIndex = 3;
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(38, 188);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(198, 31);
            txtMotivo.TabIndex = 4;
            // 
            // txtEstadoProduto
            // 
            txtEstadoProduto.Location = new Point(38, 293);
            txtEstadoProduto.Name = "txtEstadoProduto";
            txtEstadoProduto.Size = new Size(198, 31);
            txtEstadoProduto.TabIndex = 5;
            // 
            // btnRegistar
            // 
            btnRegistar.BackColor = SystemColors.Highlight;
            btnRegistar.FlatStyle = FlatStyle.Flat;
            btnRegistar.Location = new Point(35, 420);
            btnRegistar.Name = "btnRegistar";
            btnRegistar.Size = new Size(201, 34);
            btnRegistar.TabIndex = 6;
            btnRegistar.Text = "Registar Devolução";
            btnRegistar.UseVisualStyleBackColor = false;
            btnRegistar.Click += btnRegistar_Click;
            // 
            // dgvDevolucoes
            // 
            dgvDevolucoes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevolucoes.BackgroundColor = SystemColors.HighlightText;
            dgvDevolucoes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevolucoes.Columns.AddRange(new DataGridViewColumn[] { Venda, Cliente, Motivo, Data, Prazo });
            dgvDevolucoes.Location = new Point(298, 42);
            dgvDevolucoes.Name = "dgvDevolucoes";
            dgvDevolucoes.RowHeadersWidth = 62;
            dgvDevolucoes.Size = new Size(768, 376);
            dgvDevolucoes.TabIndex = 7;
            // 
            // Venda
            // 
            Venda.HeaderText = "Venda";
            Venda.MinimumWidth = 8;
            Venda.Name = "Venda";
            // 
            // Cliente
            // 
            Cliente.HeaderText = "Cliente";
            Cliente.MinimumWidth = 8;
            Cliente.Name = "Cliente";
            // 
            // Motivo
            // 
            Motivo.HeaderText = "Motivo";
            Motivo.MinimumWidth = 8;
            Motivo.Name = "Motivo";
            // 
            // Data
            // 
            Data.HeaderText = "Data";
            Data.MinimumWidth = 8;
            Data.Name = "Data";
            // 
            // Prazo
            // 
            Prazo.HeaderText = "Prazo";
            Prazo.MinimumWidth = 8;
            Prazo.Name = "Prazo";
            // 
            // FrmDevolucoes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 617);
            Controls.Add(dgvDevolucoes);
            Controls.Add(btnRegistar);
            Controls.Add(txtEstadoProduto);
            Controls.Add(txtMotivo);
            Controls.Add(txtIdVenda);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmDevolucoes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Devoluções";
            ((System.ComponentModel.ISupportInitialize)dgvDevolucoes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtIdVenda;
        private TextBox txtMotivo;
        private TextBox txtEstadoProduto;
        private Button btnRegistar;
        private DataGridView dgvDevolucoes;
        private DataGridViewTextBoxColumn Venda;
        private DataGridViewTextBoxColumn Cliente;
        private DataGridViewTextBoxColumn Motivo;
        private DataGridViewTextBoxColumn Data;
        private DataGridViewTextBoxColumn Prazo;
    }
}
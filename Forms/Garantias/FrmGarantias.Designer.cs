namespace LojaInformatica.Forms.Garantias
{
    partial class FrmGarantias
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
            dgvGarantias = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Produto = new DataGridViewTextBoxColumn();
            Início = new DataGridViewTextBoxColumn();
            Fim = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            Dias_restantes = new DataGridViewTextBoxColumn();
            btnVerificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGarantias).BeginInit();
            SuspendLayout();
            // 
            // dgvGarantias
            // 
            dgvGarantias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGarantias.BackgroundColor = SystemColors.HighlightText;
            dgvGarantias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGarantias.Columns.AddRange(new DataGridViewColumn[] { ID, Produto, Início, Fim, Estado, Dias_restantes });
            dgvGarantias.Location = new Point(12, 12);
            dgvGarantias.Name = "dgvGarantias";
            dgvGarantias.RowHeadersWidth = 62;
            dgvGarantias.Size = new Size(1053, 371);
            dgvGarantias.TabIndex = 0;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            // 
            // Produto
            // 
            Produto.HeaderText = "Produto";
            Produto.MinimumWidth = 8;
            Produto.Name = "Produto";
            // 
            // Início
            // 
            Início.HeaderText = "Início";
            Início.MinimumWidth = 8;
            Início.Name = "Início";
            // 
            // Fim
            // 
            Fim.HeaderText = "Fim";
            Fim.MinimumWidth = 8;
            Fim.Name = "Fim";
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.MinimumWidth = 8;
            Estado.Name = "Estado";
            // 
            // Dias_restantes
            // 
            Dias_restantes.HeaderText = "Dias_restantes";
            Dias_restantes.MinimumWidth = 8;
            Dias_restantes.Name = "Dias_restantes";
            // 
            // btnVerificar
            // 
            btnVerificar.BackColor = Color.Chartreuse;
            btnVerificar.FlatStyle = FlatStyle.Flat;
            btnVerificar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVerificar.Location = new Point(12, 389);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(1053, 49);
            btnVerificar.TabIndex = 1;
            btnVerificar.Text = "Verificar Estados";
            btnVerificar.UseVisualStyleBackColor = false;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // FrmGarantias
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1077, 450);
            Controls.Add(btnVerificar);
            Controls.Add(dgvGarantias);
            Name = "FrmGarantias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Garantias Activas";
            ((System.ComponentModel.ISupportInitialize)dgvGarantias).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvGarantias;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Produto;
        private DataGridViewTextBoxColumn Início;
        private DataGridViewTextBoxColumn Fim;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn Dias_restantes;
        private Button btnVerificar;
    }
}
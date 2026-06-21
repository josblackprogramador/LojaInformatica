namespace LojaInformatica.Forms.Clientes
{
    partial class FrmClientes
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
            label4 = new Label();
            txtNome = new TextBox();
            txtContacto = new TextBox();
            txtEmail = new TextBox();
            txtNif = new TextBox();
            btnNovo = new Button();
            btnGravar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            dgvClientes = new DataGridView();
            Nome = new DataGridViewTextBoxColumn();
            Contacto = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            NIF = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 39);
            label1.Name = "label1";
            label1.Size = new Size(74, 25);
            label1.TabIndex = 0;
            label1.Text = "Nome *";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 95);
            label2.Name = "label2";
            label2.Size = new Size(84, 25);
            label2.TabIndex = 1;
            label2.Text = "Contacto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 145);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 2;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 201);
            label4.Name = "label4";
            label4.Size = new Size(39, 25);
            label4.TabIndex = 3;
            label4.Text = "NIF";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(176, 37);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(220, 31);
            txtNome.TabIndex = 4;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(176, 89);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(220, 31);
            txtContacto.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(176, 145);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(220, 31);
            txtEmail.TabIndex = 6;
            // 
            // txtNif
            // 
            txtNif.Location = new Point(176, 201);
            txtNif.Name = "txtNif";
            txtNif.Size = new Size(220, 31);
            txtNif.TabIndex = 7;
            // 
            // btnNovo
            // 
            btnNovo.BackColor = SystemColors.Highlight;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.ForeColor = SystemColors.ActiveCaptionText;
            btnNovo.Location = new Point(35, 340);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new Size(112, 34);
            btnNovo.TabIndex = 8;
            btnNovo.Text = "Novo";
            btnNovo.UseVisualStyleBackColor = false;
            btnNovo.Click += btnNovo_Click;
            // 
            // btnGravar
            // 
            btnGravar.BackColor = SystemColors.Highlight;
            btnGravar.FlatStyle = FlatStyle.Flat;
            btnGravar.Location = new Point(35, 405);
            btnGravar.Name = "btnGravar";
            btnGravar.Size = new Size(112, 34);
            btnGravar.TabIndex = 9;
            btnGravar.Text = "Gravar";
            btnGravar.UseVisualStyleBackColor = false;
            btnGravar.Click += btnGravar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = SystemColors.Highlight;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Location = new Point(200, 340);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(112, 34);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(200, 405);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(115, 38);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { Nome, Contacto, Email, NIF });
            dgvClientes.Location = new Point(416, 37);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 62;
            dgvClientes.Size = new Size(659, 455);
            dgvClientes.TabIndex = 12;
            dgvClientes.CellClick += DgvClientes_CellClick;
            // 
            // Nome
            // 
            Nome.HeaderText = "Nome";
            Nome.MinimumWidth = 8;
            Nome.Name = "Nome";
            Nome.Width = 150;
            // 
            // Contacto
            // 
            Contacto.HeaderText = "Contacto";
            Contacto.MinimumWidth = 8;
            Contacto.Name = "Contacto";
            Contacto.Width = 150;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 8;
            Email.Name = "Email";
            Email.Width = 150;
            // 
            // NIF
            // 
            NIF.HeaderText = "NIF";
            NIF.MinimumWidth = 8;
            NIF.Name = "NIF";
            NIF.Width = 150;
            // 
            // FrmClientes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1104, 504);
            Controls.Add(dgvClientes);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnGravar);
            Controls.Add(btnNovo);
            Controls.Add(txtNif);
            Controls.Add(txtEmail);
            Controls.Add(txtContacto);
            Controls.Add(txtNome);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestão de Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNome;
        private TextBox txtContacto;
        private TextBox txtEmail;
        private TextBox txtNif;
        private Button btnNovo;
        private Button btnGravar;
        private Button btnEditar;
        private Button btnEliminar;
        private DataGridView dgvClientes;
        private DataGridViewTextBoxColumn Nome;
        private DataGridViewTextBoxColumn Contacto;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn NIF;
    }
}
namespace LojaInformatica.Forms
{
    partial class Frm_Login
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
            txtNome = new TextBox();
            txtSenha = new TextBox();
            btnEntrar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(264, 36);
            label1.Name = "label1";
            label1.Size = new Size(167, 26);
            label1.TabIndex = 0;
            label1.Text = "Tela de Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Stencil", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(32, 138);
            label2.Name = "label2";
            label2.Size = new Size(71, 26);
            label2.TabIndex = 1;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Stencil", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 240);
            label3.Name = "label3";
            label3.Size = new Size(83, 26);
            label3.TabIndex = 2;
            label3.Text = "Senha";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(126, 126);
            txtNome.Multiline = true;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(550, 38);
            txtNome.TabIndex = 3;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(131, 228);
            txtSenha.Multiline = true;
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(550, 38);
            txtSenha.TabIndex = 4;
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Stencil", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(279, 318);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(230, 60);
            btnEntrar.TabIndex = 5;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // Frm_Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(733, 429);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(txtNome);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Frm_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtNome;
        private TextBox txtSenha;
        private Button btnEntrar;
    }
}
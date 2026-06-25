using LojaInformatica.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LojaInformatica.Forms
{
    public partial class Frm_Login : Form
    {
        public Frm_Login()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dao = new UsuarioDAO();
                var usuario = dao.Autenticar(nome, senha);

                if (usuario != null)
                {
                    MessageBox.Show($"Seja Bem-vindo, {usuario.Nome}!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var frmMenu = new FrmMenu();
                    this.Hide();  
                    frmMenu.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Nome ou senha incorrectos.", "Erro de Autenticação",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSenha.Clear();
                    txtSenha.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao autenticar: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

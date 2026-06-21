using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LojaInformatica.DAL;
using LojaInformatica.Models;

namespace LojaInformatica.Forms.Clientes
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteDAO _clienteDAO = new ClienteDAO();
        private List<Cliente> _clientes;
        private Cliente _clienteSeleccionado;
        private bool _modoEdicao = false;

        public FrmClientes()
        {
            InitializeComponent();
            dgvClientes.AutoGenerateColumns = true;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CarregarClientes();
        }

        private void CarregarClientes()
        {
            _clientes = _clienteDAO.ListarTodos();
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = FormatarParaGrid(_clientes);
        }

        private List<object> FormatarParaGrid(List<Cliente> lista)
        {
            var resultado = new List<object>();
            foreach (var c in lista)
                resultado.Add(new
                {
                    Nome = c.Nome,
                    Contacto = c.Contacto,
                    Email = c.Email,
                    NIF = c.Nif
                });
            return resultado;
        }

        // ---- Botão Novo ----
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            _modoEdicao = false;
            _clienteSeleccionado = null;
            txtNome.Focus();
        }

        // ---- Botão Gravar ----
        private void btnGravar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("O nome é obrigatório.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cliente = new Cliente
                {
                    Nome = txtNome.Text.Trim(),
                    Contacto = txtContacto.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Nif = txtNif.Text.Trim()
                };

                if (_modoEdicao)
                {
                    cliente.IdCliente = _clienteSeleccionado.IdCliente;
                    _clienteDAO.Actualizar(cliente);
                    MessageBox.Show("Cliente actualizado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _clienteDAO.Inserir(cliente);
                    MessageBox.Show("Cliente registado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao gravar: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Botão Editar ----
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione um cliente na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PreencherCampos(_clienteSeleccionado);
            _modoEdicao = true;
        }

        // ---- Botão Eliminar ----
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MessageBox.Show("Seleccione um cliente na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Eliminar o cliente '{_clienteSeleccionado.Nome}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _clienteDAO.Eliminar(_clienteSeleccionado.IdCliente);
                    MessageBox.Show("Cliente eliminado.", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarClientes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não é possível eliminar: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---- Grid: clique numa linha ----
        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _clientes.Count) return;
            _clienteSeleccionado = _clientes[e.RowIndex];
        }

        // ---- Auxiliares ----
        private void PreencherCampos(Cliente c)
        {
            txtNome.Text = c.Nome;
            txtContacto.Text = c.Contacto;
            txtEmail.Text = c.Email;
            txtNif.Text = c.Nif;
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtContacto.Clear();
            txtEmail.Clear();
            txtNif.Clear();
            _clienteSeleccionado = null;
            _modoEdicao = false;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LojaInformatica.DAL;
using LojaInformatica.Models;
using LojaInformatica.Exceptions;

namespace LojaInformatica.Forms.Vendas
{
    public partial class FrmVendas : Form
    {
        private readonly VendaDAO _vendaDAO = new VendaDAO();
        private readonly ClienteDAO _clienteDAO = new ClienteDAO();
        private readonly ProdutoDAO _produtoDAO = new ProdutoDAO();

        private Venda _vendaActual;
        private string _ultimoRecibo = "";
        private const int ID_GESTOR = 1; // gestor logado (simplificado)

        public FrmVendas()
        {
            InitializeComponent();
            dgvItens.AutoGenerateColumns = true;
            dgvVendas.AutoGenerateColumns = true;

            CarregarClientes();
            CarregarVendas();
            NovaVenda();
        }

        private void CarregarClientes()
        {
            var clientes = _clienteDAO.ListarTodos();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "IdCliente";
        }

        private void NovaVenda()
        {
            _vendaActual = new Venda();
            dgvItens.DataSource = null;
            lblTotal.Text = "Total: 0,00 Kz";
            btnVerRecibo.Enabled = false;
        }

        // ---- Adicionar item à venda ----
        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedItem == null)
            {
                MessageBox.Show("Seleccione um cliente.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtCodigoProduto.Text) ||
                !int.TryParse(txtQuantidade.Text, out int qtd) || qtd <= 0)
            {
                MessageBox.Show("Código do produto e quantidade válida são obrigatórios.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var produto = _produtoDAO.BuscarPorCodigo(txtCodigoProduto.Text.Trim().ToUpper());

                // Verifica stock — lança StockInsuficienteException se necessário
                if (qtd > produto.QuantidadeStock)
                    throw new StockInsuficienteException(produto.QuantidadeStock, qtd);

                if (_vendaActual.Cliente == null)
                    _vendaActual.Cliente = (Cliente)cmbCliente.SelectedItem;

                _vendaActual.AdicionarItem(new ItemVenda(produto, qtd));

                // Actualiza grid de itens
                var tabela = new List<object>();
                foreach (var item in _vendaActual.Itens)
                    tabela.Add(new
                    {
                        Produto = item.Produto.Nome,
                        Qtd = item.Quantidade,
                        Preço = item.PrecoUnitario.ToString("C"),
                        Subtotal = item.Subtotal.ToString("C")
                    });
                dgvItens.DataSource = null;
                dgvItens.DataSource = tabela;

                lblTotal.Text = $"Total: {_vendaActual.TotalVenda:C}";
                txtCodigoProduto.Clear();
                txtQuantidade.Text = "1";
                txtCodigoProduto.Focus();
            }
            catch (ProdutoNaoEncontradoException ex)
            {
                MessageBox.Show(ex.Message, "Produto não encontrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (StockInsuficienteException ex)
            {
                MessageBox.Show(ex.Message, "Stock Insuficiente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---- Finalizar venda ----
        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            if (_vendaActual.Itens.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Confirmar venda de {_vendaActual.TotalVenda:C}?",
                "Confirmar Venda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _vendaActual.Cliente = (Cliente)cmbCliente.SelectedItem;
                int idVenda = _vendaDAO.RegistarVenda(_vendaActual, ID_GESTOR);
                _vendaActual.IdVenda = idVenda;

                _ultimoRecibo = _vendaActual.EmitirRecibo();

                MessageBox.Show($"Venda Nº {idVenda} registada com sucesso!\n" +
                    "Garantias geradas automaticamente.",
                    "Venda Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnVerRecibo.Enabled = true;
                NovaVenda();
                btnVerRecibo.Enabled = true; // manter activo para ver o último recibo
                CarregarVendas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao finalizar: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerRecibo_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_ultimoRecibo))
                MessageBox.Show(_ultimoRecibo, "Recibo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNova_Click(object sender, EventArgs e)
        {
            NovaVenda();
        }

        private void CarregarVendas()
        {
            var lista = _vendaDAO.ListarTodas();
            var tabela = new List<object>();
            foreach (var v in lista)
                tabela.Add(new
                {
                    Nº = v.IdVenda,
                    Cliente = v.Cliente?.Nome,
                    Data = v.DataVenda.ToString("dd/MM/yyyy HH:mm"),
                    Total = v.TotalVenda.ToString("C")
                });
            dgvVendas.DataSource = null;
            dgvVendas.DataSource = tabela;
        }

        private void dgvItens_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
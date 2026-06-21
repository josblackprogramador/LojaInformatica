using LojaInformatica.DAL;
using LojaInformatica.Enums;
using LojaInformatica.Exceptions;
using LojaInformatica.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LojaInformatica.Forms.Produtos
{
    public partial class FrmProdutos : Form
    {
        private readonly ProdutoDAO _produtoDAO = new ProdutoDAO();
        private readonly CategoriaDAO _categoriaDAO = new CategoriaDAO();
        private readonly FornecedorDAO _fornecedorDAO = new FornecedorDAO();

        private List<Produto> _produtos;
        private List<Categoria> _categorias;
        private List<Fornecedor> _fornecedores;
        private Produto _produtoSeleccionado;
        private bool _modoEdicao = false;

        public FrmProdutos()
        {
            InitializeComponent();
            dgvProdutos.AutoGenerateColumns = true;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CarregarDados();
        }

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void CarregarDados()
        {
            _categorias = _categoriaDAO.ListarTodas();
            _fornecedores = _fornecedorDAO.ListarTodos();

            cmbCategoria.DataSource = _categorias;
            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "IdCategoria";

            cmbFornecedor.DataSource = _fornecedores;
            cmbFornecedor.DisplayMember = "Nome";
            cmbFornecedor.ValueMember = "IdFornecedor";

            cmbTipo.DataSource = Enum.GetValues(typeof(TipoProduto));

            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
            _produtos = _produtoDAO.ListarTodos();
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = FormatarParaGrid(_produtos);
            VerificarAlertas();
        }

        private List<object> FormatarParaGrid(List<Produto> lista)
        {
            var resultado = new List<object>();
            foreach (var p in lista)
                resultado.Add(new
                {
                    Código = p.Codigo,
                    Nome = p.Nome,
                    Tipo = p.Tipo.ToString(),
                    Preço = p.Preco.ToString("C"),
                    Stock = p.QuantidadeStock,
                    Mínimo = p.NivelMinimoStock,
                    Categoria = p.Categoria?.Nome,
                    Fornecedor = p.Fornecedor?.Nome,
                    Alerta = p.VerificarStockMinimo() ? "⚠️ SIM" : "OK"
                });
            return resultado;
        }

        private void VerificarAlertas()
        {
            var emAlerta = _produtoDAO.ListarEmAlerta();
            if (emAlerta.Count > 0)
            {
                lblAlerta.Text = $"⚠️ {emAlerta.Count} produto(s) com stock mínimo atingido!";
                lblAlerta.Visible = true;
            }
            else
            {
                lblAlerta.Visible = false;
            }
        }

        // ---- Botão Novo ----
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            _modoEdicao = false;
            _produtoSeleccionado = null;
            txtCodigo.Focus();
        }

        // ---- Botão Gravar ----
        private void btnGravar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            try
            {
                var produto = new Produto
                {
                    Codigo = txtCodigo.Text.Trim().ToUpper(),
                    Nome = txtNome.Text.Trim(),
                    Descricao = txtDescricao.Text.Trim(),
                    Preco = decimal.Parse(txtPreco.Text),
                    QuantidadeStock = int.Parse(txtQtdStock.Text),
                    NivelMinimoStock = int.Parse(txtNivelMinimo.Text),
                    Tipo = (TipoProduto)cmbTipo.SelectedItem,
                    Categoria = (Categoria)cmbCategoria.SelectedItem,
                    Fornecedor = (Fornecedor)cmbFornecedor.SelectedItem
                };

                if (_modoEdicao)
                {
                    produto.IdProduto = _produtoSeleccionado.IdProduto;
                    _produtoDAO.Actualizar(produto);
                    MessageBox.Show("Produto actualizado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _produtoDAO.Inserir(produto);
                    MessageBox.Show("Produto registado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarProdutos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Verifique os campos numéricos (Preço, Stock).",
                    "Erro de Formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (_produtoSeleccionado == null)
            {
                MessageBox.Show("Seleccione um produto na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PreencherCampos(_produtoSeleccionado);
            _modoEdicao = true;
        }

        // ---- Botão Eliminar ----
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_produtoSeleccionado == null)
            {
                MessageBox.Show("Seleccione um produto na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Eliminar o produto '{_produtoSeleccionado.Nome}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _produtoDAO.Eliminar(_produtoSeleccionado.IdProduto);
                    MessageBox.Show("Produto eliminado.", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarProdutos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Não é possível eliminar: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---- Botão Pesquisar ----
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string termo = txtPesquisa.Text.Trim();
            if (string.IsNullOrEmpty(termo)) { CarregarProdutos(); return; }

            try
            {
                var p = _produtoDAO.BuscarPorCodigo(termo.ToUpper());
                PreencherCampos(p);
                _produtoSeleccionado = p;
            }
            catch (ProdutoNaoEncontradoException ex)
            {
                MessageBox.Show(ex.Message, "Não encontrado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---- Botão Limpar ----
        private void btnLimpar_Click(object sender, EventArgs e) => LimparCampos();

        // ---- Grid: clique numa linha ----
        private void DgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _produtos.Count) return;
            _produtoSeleccionado = _produtos[e.RowIndex];
        }

        // ---- Grid: duplo clique ----
        private void DgvProdutos_DoubleClick(object sender, EventArgs e)
        {
            if (_produtoSeleccionado != null)
            {
                PreencherCampos(_produtoSeleccionado);
                _modoEdicao = true;
            }
        }

        // ---- Auxiliares ----
        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtCodigo.Text) ||
                string.IsNullOrEmpty(txtNome.Text) ||
                string.IsNullOrEmpty(txtPreco.Text) ||
                string.IsNullOrEmpty(txtQtdStock.Text))
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.",
                    "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtPreco.Text, out _) ||
                !int.TryParse(txtQtdStock.Text, out _) ||
                !int.TryParse(txtNivelMinimo.Text, out _))
            {
                MessageBox.Show("Preço e stock devem ser valores numéricos.",
                    "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void PreencherCampos(Produto p)
        {
            txtCodigo.Text = p.Codigo;
            txtNome.Text = p.Nome;
            txtDescricao.Text = p.Descricao;
            txtPreco.Text = p.Preco.ToString("F2");
            txtQtdStock.Text = p.QuantidadeStock.ToString();
            txtNivelMinimo.Text = p.NivelMinimoStock.ToString();
            cmbTipo.SelectedItem = p.Tipo;

            foreach (Categoria c in cmbCategoria.Items)
                if (c.IdCategoria == p.Categoria?.IdCategoria)
                { cmbCategoria.SelectedItem = c; break; }

            foreach (Fornecedor f in cmbFornecedor.Items)
                if (f.IdFornecedor == p.Fornecedor?.IdFornecedor)
                { cmbFornecedor.SelectedItem = f; break; }
        }

        private void LimparCampos()
        {
            txtCodigo.Clear(); txtNome.Clear(); txtDescricao.Clear();
            txtPreco.Clear(); txtQtdStock.Clear(); txtNivelMinimo.Clear();
            txtPesquisa.Clear();
            _produtoSeleccionado = null;
            _modoEdicao = false;
        }

        private void dgvProdutos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
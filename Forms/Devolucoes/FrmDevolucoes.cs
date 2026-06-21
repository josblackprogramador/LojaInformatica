using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LojaInformatica.DAL;
using LojaInformatica.Models;
using LojaInformatica.Exceptions;

namespace LojaInformatica.Forms.Devolucoes
{
    public partial class FrmDevolucoes : Form
    {
        private readonly DevolucaoDAO _devolucaoDAO = new DevolucaoDAO();
        private readonly VendaDAO _vendaDAO = new VendaDAO();

        public FrmDevolucoes()
        {
            InitializeComponent();
            dgvDevolucoes.AutoGenerateColumns = true;
            CarregarDevolucoes();
        }

        private void CarregarDevolucoes()
        {
            var lista = _devolucaoDAO.ListarTodas();
            var tabela = new List<object>();

            foreach (var d in lista)
                tabela.Add(new
                {
                    Venda = d.Venda?.IdVenda,
                    Cliente = d.Venda?.Cliente?.Nome,
                    Motivo = d.Motivo,
                    Data = d.DataDevolucao.ToString("dd/MM/yyyy"),
                    Estado = d.EstadoProduto,
                    Prazo = d.DentroDoPrazo ? "Dentro" : "Fora"
                });

            dgvDevolucoes.DataSource = null;
            dgvDevolucoes.DataSource = tabela;
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtIdVenda.Text, out int idVenda))
            {
                MessageBox.Show("ID de venda inválido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtMotivo.Text))
            {
                MessageBox.Show("Indique o motivo da devolução.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Busca a venda na lista de todas as vendas
                var vendas = _vendaDAO.ListarTodas();
                Venda venda = null;
                foreach (var v in vendas)
                    if (v.IdVenda == idVenda) { venda = v; break; }

                if (venda == null)
                {
                    MessageBox.Show("Venda não encontrada.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var devolucao = new Devolucao(venda, txtMotivo.Text, txtEstadoProduto.Text);

                // Lança DevolucaoForaDoPrazoException se passou dos 30 dias
                devolucao.ProcessarDevolucao();

                _devolucaoDAO.Registar(devolucao);

                MessageBox.Show("Devolução registada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                CarregarDevolucoes();
            }
            catch (DevolucaoForaDoPrazoException ex)
            {
                MessageBox.Show(ex.Message, "Fora do Prazo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtIdVenda.Clear();
            txtMotivo.Clear();
            txtEstadoProduto.Text = "BOM";
        }
    }
}
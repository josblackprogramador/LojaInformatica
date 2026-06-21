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
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Produtos.FrmProdutos().ShowDialog();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Garantias.FrmGarantias().ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Clientes.FrmClientes().ShowDialog();
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Vendas.FrmVendas().ShowDialog();
        }

        private void btnGarantias_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Garantias.FrmGarantias().ShowDialog();
        }

        private void btnDevolucoes_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Devolucoes.FrmDevolucoes().ShowDialog();
        }

        private void btnReparacoes_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Reparacoes.FrmReparacoes().ShowDialog();
        }

        private void btnRelatorios_Click(object sender, EventArgs e)
        {
            new LojaInformatica.Forms.Relatorios.FrmRelatorios().ShowDialog();
        }

        private void btnAlertaStock_Click(object sender, EventArgs e)
        {
            var dao = new LojaInformatica.DAL.ProdutoDAO();
            var lista = dao.ListarEmAlerta();

            if (lista.Count == 0)
            {
                MessageBox.Show("Nenhum produto abaixo do stock mínimo.",
                    "Stock OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string msg = $"⚠️ {lista.Count} produto(s) em alerta de stock:\n\n";
            foreach (var p in lista)
                msg += $"• {p.Nome} — Stock: {p.QuantidadeStock} (mín: {p.NivelMinimoStock})\n";

            MessageBox.Show(msg, "Alerta de Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem a certeza que pretende sair?", "Sair",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}

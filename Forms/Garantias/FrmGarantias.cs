using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LojaInformatica.DAL;
using LojaInformatica.Models;

namespace LojaInformatica.Forms.Garantias
{
    public partial class FrmGarantias : Form
    {
        private readonly GarantiaDAO _garantiaDAO = new GarantiaDAO();

        public FrmGarantias()
        {
            InitializeComponent();
            dgvGarantias.AutoGenerateColumns = true;
            CarregarGarantias();
        }

        private void CarregarGarantias()
        {
            var lista = _garantiaDAO.ListarActivas();
            var tabela = new List<object>();

            foreach (var g in lista)
                tabela.Add(new
                {
                    ID = g.IdGarantia,
                    Produto = g.ItemVenda?.Produto?.Nome,
                    Início = g.DataInicio.ToString("dd/MM/yyyy"),
                    Fim = g.DataFim.ToString("dd/MM/yyyy"),
                    Estado = g.Estado.ToString(),
                    DiasRestantes = g.DiasRestantes()
                });

            dgvGarantias.DataSource = null;
            dgvGarantias.DataSource = tabela;
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            CarregarGarantias();
            MessageBox.Show("Lista de garantias actualizada.", "Garantias",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
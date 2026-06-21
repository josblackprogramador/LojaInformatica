using LojaInformatica.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Devolucao : IDevolvivel
    {
        private const int PRAZO_DEVOLUCAO_DIAS = 30;

        public int IdDevolucao { get; set; }
        public Venda Venda { get; set; }
        public string Motivo { get; set; }
        public DateTime DataDevolucao { get; set; }
        public string EstadoProduto { get; set; }
        public bool DentroDoPrazo { get; set; }

        public Devolucao() { DataDevolucao = DateTime.Now; }

        public Devolucao(Venda venda, string motivo, string estadoProduto)
        {
            Venda = venda;
            Motivo = motivo;
            EstadoProduto = estadoProduto;
            DataDevolucao = DateTime.Now;
            DentroDoPrazo = VerificarPrazoDevolucao();
        }

        // IDevolvivel
        public bool VerificarPrazoDevolucao()
        {
            int diasDecorridos = (DataDevolucao.Date - Venda.DataVenda.Date).Days;
            return diasDecorridos <= PRAZO_DEVOLUCAO_DIAS;
        }

        // IDevolvivel — lança excepção se fora do prazo
        public void ProcessarDevolucao()
        {
            DentroDoPrazo = VerificarPrazoDevolucao();
            if (!DentroDoPrazo)
                throw new DevolucaoForaDoPrazoException(Venda.DataVenda, DataDevolucao);
        }
    }
}
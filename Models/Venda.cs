using LojaInformatica.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    // Venda implementa IDevolvivel — pode ser devolvida dentro do prazo
    public class Venda : IDevolvivel
    {
        // Prazo máximo de devolução: 30 dias
        private const int PRAZO_DEVOLUCAO_DIAS = 30;

        public int IdVenda { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime DataVenda { get; set; }
        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
        public decimal TotalVenda { get; set; }

        public Venda() { DataVenda = DateTime.Now; }

        public Venda(Cliente cliente)
        {
            Cliente = cliente;
            DataVenda = DateTime.Now;
        }

        // Adiciona item e recalcula total
        public void AdicionarItem(ItemVenda item)
        {
            Itens.Add(item);
            TotalVenda = CalcularTotal();
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (var item in Itens)
                total += item.Subtotal;
            return total;
        }

        // IDevolvivel — verifica se ainda está dentro dos 30 dias
        public bool VerificarPrazoDevolucao()
        {
            return (DateTime.Today - DataVenda.Date).Days <= PRAZO_DEVOLUCAO_DIAS;
        }

        // IDevolvivel — lança excepção se fora do prazo
        public void ProcessarDevolucao()
        {
            if (!VerificarPrazoDevolucao())
                throw new DevolucaoForaDoPrazoException(DataVenda, DateTime.Today);
        }

        // Gera garantia para todos os itens da venda
        public List<Garantia> GerarGarantias()
        {
            var garantias = new List<Garantia>();
            foreach (var item in Itens)
                garantias.Add(new Garantia(item));
            return garantias;
        }

        public string EmitirRecibo()
        {
            var sb = new StringBuilder();
            sb.AppendLine("===========================================");
            sb.AppendLine("       LOJA DE INFORMÁTICA - RECIBO        ");
            sb.AppendLine("===========================================");
            sb.AppendLine($"Venda Nº  : {IdVenda}");
            sb.AppendLine($"Cliente   : {Cliente?.Nome}");
            sb.AppendLine($"Data      : {DataVenda:dd/MM/yyyy HH:mm}");
            sb.AppendLine("-------------------------------------------");
            foreach (var item in Itens)
                sb.AppendLine(item.GetDetalhes());
            sb.AppendLine("-------------------------------------------");
            sb.AppendLine($"TOTAL     : {TotalVenda:C}");
            sb.AppendLine("===========================================");
            sb.AppendLine("Obrigado pela sua preferência!");
            return sb.ToString();
        }
    }
}
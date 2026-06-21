using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class ItemVenda
    {
        public int IdItem { get; set; }
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }

        // Subtotal calculado automaticamente
        public decimal Subtotal => Quantidade * PrecoUnitario;

        public ItemVenda() { }

        public ItemVenda(Produto produto, int quantidade)
        {
            Produto = produto;
            Quantidade = quantidade;
            PrecoUnitario = produto.Preco;
        }

        public string GetDetalhes() =>
            $"{Produto.Nome} x{Quantidade} @ {PrecoUnitario:C} = {Subtotal:C}";
    }
}

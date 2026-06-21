using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Exceptions
{
   
    public class GarantiaExpiradaException : Exception
    {
        public GarantiaExpiradaException()
            : base("A garantia do produto está expirada.") { }

        public GarantiaExpiradaException(string mensagem)
            : base(mensagem) { }

        public GarantiaExpiradaException(string mensagem, Exception inner)
            : base(mensagem, inner) { }
    }

   
    public class StockInsuficienteException : Exception
    {
        public int StockDisponivel { get; }
        public int QuantidadeSolicitada { get; }

        public StockInsuficienteException()
            : base("Stock insuficiente para realizar a operação.") { }

        public StockInsuficienteException(int disponivel, int solicitado)
            : base($"Stock insuficiente. Disponível: {disponivel}, Solicitado: {solicitado}.")
        {
            StockDisponivel = disponivel;
            QuantidadeSolicitada = solicitado;
        }
    }

   
    public class DevolucaoForaDoPrazoException : Exception
    {
        public DateTime DataVenda { get; }
        public DateTime DataDevolucao { get; }

        public DevolucaoForaDoPrazoException()
            : base("A devolução está fora do prazo permitido.") { }

        public DevolucaoForaDoPrazoException(DateTime dataVenda, DateTime dataDevolucao)
            : base($"Prazo de devolução expirado. Venda: {dataVenda:dd/MM/yyyy}, Devolução: {dataDevolucao:dd/MM/yyyy}.")
        {
            DataVenda = dataVenda;
            DataDevolucao = dataDevolucao;
        }
    }

  
    public class ProdutoNaoEncontradoException : Exception
    {
        public string Codigo { get; }

        public ProdutoNaoEncontradoException()
            : base("Produto não encontrado no sistema.") { }

        public ProdutoNaoEncontradoException(string codigo)
            : base($"Produto com código '{codigo}' não encontrado.")
        {
            Codigo = codigo;
        }
    }
}
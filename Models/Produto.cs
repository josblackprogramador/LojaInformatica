using LojaInformatica.Enums;
using LojaInformatica.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal Preco { get; set; }
        public int QuantidadeStock { get; set; }
        public int NivelMinimoStock { get; set; }
        public TipoProduto Tipo { get; set; }
        public Categoria Categoria { get; set; }
        public Fornecedor Fornecedor { get; set; }

        public Produto() { }

        public Produto(int id, string codigo, string nome, string descricao,
                       decimal preco, int qtdStock, int nivelMinimo,
                       TipoProduto tipo, Categoria categoria, Fornecedor fornecedor)
        {
            IdProduto = id;
            Codigo = codigo;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            QuantidadeStock = qtdStock;
            NivelMinimoStock = nivelMinimo;
            Tipo = tipo;
            Categoria = categoria;
            Fornecedor = fornecedor;
        }

        // Verifica se o stock está abaixo do nível mínimo
        public bool VerificarStockMinimo() => QuantidadeStock <= NivelMinimoStock;

        // Reduz o stock após uma venda — lança excepção se insuficiente
        public void ActualizarStock(int quantidade)
        {
            if (quantidade > QuantidadeStock)
                throw new StockInsuficienteException(QuantidadeStock, quantidade);

            QuantidadeStock -= quantidade;
        }

        public string GetDetalhes() =>
            $"[{Codigo}] {Nome} | {Tipo} | Preço: {Preco:C} | Stock: {QuantidadeStock}";

        public override string ToString() => $"[{Codigo}] {Nome}";
    }
}
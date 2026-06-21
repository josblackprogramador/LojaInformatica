using LojaInformatica.Enums;
using LojaInformatica.Exceptions;
using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class ProdutoDAO
    {
        // Lista todos os produtos com categoria e fornecedor
        public List<Produto> ListarTodos()
        {
            var lista = new List<Produto>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT p.*, c.nome AS nome_categoria, c.descricao AS desc_categoria,
                       f.nome AS nome_fornecedor, f.contacto, f.email, f.endereco
                FROM produto p
                JOIN categoria c  ON p.id_categoria  = c.id_categoria
                JOIN fornecedor f ON p.id_fornecedor  = f.id_fornecedor
                ORDER BY p.nome";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearProduto(reader));

            return lista;
        }

        // Busca produto pelo código
        public Produto BuscarPorCodigo(string codigo)
        {
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT p.*, c.nome AS nome_categoria, c.descricao AS desc_categoria,
                       f.nome AS nome_fornecedor, f.contacto, f.email, f.endereco
                FROM produto p
                JOIN categoria c  ON p.id_categoria  = c.id_categoria
                JOIN fornecedor f ON p.id_fornecedor  = f.id_fornecedor
                WHERE p.codigo = @codigo";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", codigo);
            using var reader = cmd.ExecuteReader();

            if (reader.Read()) return MapearProduto(reader);

            throw new ProdutoNaoEncontradoException(codigo);
        }

        // Lista produtos com stock abaixo do nível mínimo
        public List<Produto> ListarEmAlerta()
        {
            var lista = new List<Produto>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT p.*, c.nome AS nome_categoria, c.descricao AS desc_categoria,
                       f.nome AS nome_fornecedor, f.contacto, f.email, f.endereco
                FROM produto p
                JOIN categoria c  ON p.id_categoria  = c.id_categoria
                JOIN fornecedor f ON p.id_fornecedor  = f.id_fornecedor
                WHERE p.quantidade_stock <= p.nivel_minimo_stock";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearProduto(reader));

            return lista;
        }

        // Insere novo produto
        public void Inserir(Produto p)
        {
            using var conn = Conexao.ObterConexao();
            string sql = @"
                INSERT INTO produto
                    (codigo, nome, descricao, preco, quantidade_stock,
                     nivel_minimo_stock, tipo, id_categoria, id_fornecedor)
                VALUES
                    (@codigo, @nome, @descricao, @preco, @qtd,
                     @nivel, @tipo, @cat, @forn)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@codigo", p.Codigo);
            cmd.Parameters.AddWithValue("@nome", p.Nome);
            cmd.Parameters.AddWithValue("@descricao", p.Descricao);
            cmd.Parameters.AddWithValue("@preco", p.Preco);
            cmd.Parameters.AddWithValue("@qtd", p.QuantidadeStock);
            cmd.Parameters.AddWithValue("@nivel", p.NivelMinimoStock);
            cmd.Parameters.AddWithValue("@tipo", p.Tipo.ToString());
            cmd.Parameters.AddWithValue("@cat", p.Categoria.IdCategoria);
            cmd.Parameters.AddWithValue("@forn", p.Fornecedor.IdFornecedor);
            cmd.ExecuteNonQuery();
        }

        // Actualiza produto existente
        public void Actualizar(Produto p)
        {
            using var conn = Conexao.ObterConexao();
            string sql = @"
                UPDATE produto
                SET nome=@nome, descricao=@descricao, preco=@preco,
                    quantidade_stock=@qtd, nivel_minimo_stock=@nivel,
                    tipo=@tipo, id_categoria=@cat, id_fornecedor=@forn
                WHERE id_produto=@id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", p.Nome);
            cmd.Parameters.AddWithValue("@descricao", p.Descricao);
            cmd.Parameters.AddWithValue("@preco", p.Preco);
            cmd.Parameters.AddWithValue("@qtd", p.QuantidadeStock);
            cmd.Parameters.AddWithValue("@nivel", p.NivelMinimoStock);
            cmd.Parameters.AddWithValue("@tipo", p.Tipo.ToString());
            cmd.Parameters.AddWithValue("@cat", p.Categoria.IdCategoria);
            cmd.Parameters.AddWithValue("@forn", p.Fornecedor.IdFornecedor);
            cmd.Parameters.AddWithValue("@id", p.IdProduto);
            cmd.ExecuteNonQuery();
        }

        // Elimina produto pelo ID
        public void Eliminar(int idProduto)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "DELETE FROM produto WHERE id_produto = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idProduto);
            cmd.ExecuteNonQuery();
        }

        // Mapeia um registo do reader para um objecto Produto
        private Produto MapearProduto(MySqlDataReader r) => new Produto
        {
            IdProduto = r.GetInt32("id_produto"),
            Codigo = r.GetString("codigo"),
            Nome = r.GetString("nome"),
            Descricao = r.IsDBNull(r.GetOrdinal("descricao")) ? "" : r.GetString("descricao"),
            Preco = r.GetDecimal("preco"),
            QuantidadeStock = r.GetInt32("quantidade_stock"),
            NivelMinimoStock = r.GetInt32("nivel_minimo_stock"),
            Tipo = Enum.Parse<TipoProduto>(r.GetString("tipo")),
            Categoria = new Categoria
            {
                IdCategoria = r.GetInt32("id_categoria"),
                Nome = r.GetString("nome_categoria"),
                Descricao = r.IsDBNull(r.GetOrdinal("desc_categoria")) ? "" : r.GetString("desc_categoria")
            },
            Fornecedor = new Fornecedor
            {
                IdFornecedor = r.GetInt32("id_fornecedor"),
                Nome = r.GetString("nome_fornecedor"),
                Contacto = r.IsDBNull(r.GetOrdinal("contacto")) ? "" : r.GetString("contacto"),
                Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
                Endereco = r.IsDBNull(r.GetOrdinal("endereco")) ? "" : r.GetString("endereco")
            }
        };
    }
}

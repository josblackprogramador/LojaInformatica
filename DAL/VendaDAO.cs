using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class VendaDAO
    {
        // Regista uma venda completa (venda + itens) em transacção
        public int RegistarVenda(Venda venda, int idGestor)
        {
            using var conn = Conexao.ObterConexao();
            using var transaction = conn.BeginTransaction();

            try
            {
                // 1. Inserir cabeçalho da venda
                string sqlVenda = @"
                    INSERT INTO venda (id_cliente, id_gestor, data_venda, total_venda)
                    VALUES (@cliente, @gestor, @data, @total);
                    SELECT LAST_INSERT_ID();";

                int idVenda;
                using (var cmd = new MySqlCommand(sqlVenda, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@cliente", venda.Cliente.IdCliente);
                    cmd.Parameters.AddWithValue("@gestor", idGestor);
                    cmd.Parameters.AddWithValue("@data", venda.DataVenda);
                    cmd.Parameters.AddWithValue("@total", venda.TotalVenda);
                    idVenda = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // 2. Inserir cada item da venda
                string sqlItem = @"
                    INSERT INTO item_venda (id_venda, id_produto, quantidade, preco_unitario)
                    VALUES (@venda, @produto, @qtd, @preco)";

                foreach (var item in venda.Itens)
                {
                    using var cmdItem = new MySqlCommand(sqlItem, conn, transaction);
                    cmdItem.Parameters.AddWithValue("@venda", idVenda);
                    cmdItem.Parameters.AddWithValue("@produto", item.Produto.IdProduto);
                    cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                    cmdItem.ExecuteNonQuery();
                    // Nota: os triggers MySQL tratam o stock e a garantia automaticamente
                }

                transaction.Commit();
                return idVenda;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // Lista todas as vendas com cliente
        public List<Venda> ListarTodas()
        {
            var lista = new List<Venda>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT v.id_venda, v.data_venda, v.total_venda,
                       c.id_cliente, c.nome, c.contacto, c.email, c.nif
                FROM venda v
                JOIN cliente c ON v.id_cliente = c.id_cliente
                ORDER BY v.data_venda DESC";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Venda
                {
                    IdVenda = reader.GetInt32("id_venda"),
                    DataVenda = reader.GetDateTime("data_venda"),
                    TotalVenda = reader.GetDecimal("total_venda"),
                    Cliente = new Cliente
                    {
                        IdCliente = reader.GetInt32("id_cliente"),
                        Nome = reader.GetString("nome"),
                        Contacto = reader.IsDBNull(reader.GetOrdinal("contacto")) ? "" : reader.GetString("contacto"),
                        Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                        Nif = reader.IsDBNull(reader.GetOrdinal("nif")) ? "" : reader.GetString("nif")
                    }
                });
            }
            return lista;
        }

        // Busca itens de uma venda específica
        public List<ItemVenda> BuscarItensDaVenda(int idVenda)
        {
            var lista = new List<ItemVenda>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT iv.id_item, iv.quantidade, iv.preco_unitario,
                       p.id_produto, p.codigo, p.nome
                FROM item_venda iv
                JOIN produto p ON iv.id_produto = p.id_produto
                WHERE iv.id_venda = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idVenda);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new ItemVenda
                {
                    IdItem = reader.GetInt32("id_item"),
                    Quantidade = reader.GetInt32("quantidade"),
                    PrecoUnitario = reader.GetDecimal("preco_unitario"),
                    Produto = new Produto
                    {
                        IdProduto = reader.GetInt32("id_produto"),
                        Codigo = reader.GetString("codigo"),
                        Nome = reader.GetString("nome")
                    }
                });
            }
            return lista;
        }
    }
}
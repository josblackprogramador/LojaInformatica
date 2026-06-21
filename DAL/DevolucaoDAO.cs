using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class DevolucaoDAO
    {
        public void Registar(Devolucao d)
        {
            using var conn = Conexao.ObterConexao();
            string sql = @"
                INSERT INTO devolucao
                    (id_venda, motivo, data_devolucao, estado_produto, dentro_prazo)
                VALUES
                    (@venda, @motivo, @data, @estado, @prazo)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@venda", d.Venda.IdVenda);
            cmd.Parameters.AddWithValue("@motivo", d.Motivo);
            cmd.Parameters.AddWithValue("@data", d.DataDevolucao);
            cmd.Parameters.AddWithValue("@estado", d.EstadoProduto);
            cmd.Parameters.AddWithValue("@prazo", d.DentroDoPrazo ? 1 : 0);
            cmd.ExecuteNonQuery();
        }

        public List<Devolucao> ListarTodas()
        {
            var lista = new List<Devolucao>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT d.id_devolucao, d.motivo, d.data_devolucao,
                       d.estado_produto, d.dentro_prazo,
                       v.id_venda, v.data_venda, v.total_venda,
                       c.nome AS nome_cliente
                FROM devolucao d
                JOIN venda   v ON d.id_venda   = v.id_venda
                JOIN cliente c ON v.id_cliente = c.id_cliente
                ORDER BY d.data_devolucao DESC";

            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Devolucao
                {
                    IdDevolucao = r.GetInt32("id_devolucao"),
                    Motivo = r.GetString("motivo"),
                    DataDevolucao = r.GetDateTime("data_devolucao"),
                    EstadoProduto = r.GetString("estado_produto"),
                    DentroDoPrazo = r.GetInt32("dentro_prazo") == 1,
                    Venda = new Venda
                    {
                        IdVenda = r.GetInt32("id_venda"),
                        DataVenda = r.GetDateTime("data_venda"),
                        TotalVenda = r.GetDecimal("total_venda"),
                        Cliente = new Cliente { Nome = r.GetString("nome_cliente") }
                    }
                });
            }
            return lista;
        }
    }
}
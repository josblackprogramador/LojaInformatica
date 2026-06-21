using LojaInformatica.Enums;
using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class ReparacaoDAO
    {
        public void Registar(Reparacao rep)
        {
            using var conn = Conexao.ObterConexao();
            string sql = @"
                INSERT INTO reparacao
                    (id_produto, id_cliente, diagnostico, orcamento, estado, data_entrada)
                VALUES
                    (@prod, @cli, @diag, @orc, @estado, @entrada)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@prod", rep.Produto.IdProduto);
            cmd.Parameters.AddWithValue("@cli", rep.Cliente.IdCliente);
            cmd.Parameters.AddWithValue("@diag", rep.Diagnostico);
            cmd.Parameters.AddWithValue("@orc", rep.Orcamento);
            cmd.Parameters.AddWithValue("@estado", rep.Estado.ToString());
            cmd.Parameters.AddWithValue("@entrada", rep.DataEntrada);
            cmd.ExecuteNonQuery();
        }

        public void ActualizarEstado(int idReparacao, EstadoReparacao estado)
        {
            using var conn = Conexao.ObterConexao();
            string sql = estado == EstadoReparacao.CONCLUIDA
                ? "UPDATE reparacao SET estado=@e, data_conclusao=NOW() WHERE id_reparacao=@id"
                : "UPDATE reparacao SET estado=@e WHERE id_reparacao=@id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@e", estado.ToString());
            cmd.Parameters.AddWithValue("@id", idReparacao);
            cmd.ExecuteNonQuery();
        }

        public List<Reparacao> ListarEmCurso()
        {
            var lista = new List<Reparacao>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT r.id_reparacao, r.diagnostico, r.orcamento,
                       r.estado, r.data_entrada,
                       p.id_produto, p.nome AS nome_produto,
                       c.id_cliente, c.nome AS nome_cliente
                FROM reparacao r
                JOIN produto p ON r.id_produto = p.id_produto
                JOIN cliente c ON r.id_cliente = c.id_cliente
                WHERE r.estado IN ('PENDENTE','EM_CURSO')
                ORDER BY r.data_entrada";

            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Reparacao
                {
                    IdReparacao = r.GetInt32("id_reparacao"),
                    Diagnostico = r.IsDBNull(r.GetOrdinal("diagnostico")) ? "" : r.GetString("diagnostico"),
                    Orcamento = r.GetDecimal("orcamento"),
                    Estado = Enum.Parse<EstadoReparacao>(r.GetString("estado")),
                    DataEntrada = r.GetDateTime("data_entrada"),
                    Produto = new Produto { IdProduto = r.GetInt32("id_produto"), Nome = r.GetString("nome_produto") },
                    Cliente = new Cliente { IdCliente = r.GetInt32("id_cliente"), Nome = r.GetString("nome_cliente") }
                });
            }
            return lista;
        }
    }
}
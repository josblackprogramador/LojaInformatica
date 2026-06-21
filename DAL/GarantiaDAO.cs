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
    public class GarantiaDAO
    {
        public List<Garantia> ListarActivas()
        {
            var lista = new List<Garantia>();
            using var conn = Conexao.ObterConexao();
            string sql = @"
                SELECT g.id_garantia, g.data_inicio, g.data_fim, g.estado,
                       iv.id_item, iv.quantidade, iv.preco_unitario,
                       p.nome AS nome_produto
                FROM garantia g
                JOIN item_venda iv ON g.id_item     = iv.id_item
                JOIN produto    p  ON iv.id_produto = p.id_produto
                WHERE g.estado = 'ACTIVA'
                ORDER BY g.data_fim";

            using var cmd = new MySqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                lista.Add(new Garantia
                {
                    IdGarantia = r.GetInt32("id_garantia"),
                    DataInicio = r.GetDateTime("data_inicio"),
                    DataFim = r.GetDateTime("data_fim"),
                    Estado = Enum.Parse<EstadoGarantia>(r.GetString("estado")),
                    ItemVenda = new ItemVenda
                    {
                        IdItem = r.GetInt32("id_item"),
                        Quantidade = r.GetInt32("quantidade"),
                        PrecoUnitario = r.GetDecimal("preco_unitario"),
                        Produto = new Produto { Nome = r.GetString("nome_produto") }
                    }
                });
            }
            return lista;
        }

        public void ActualizarEstado(int idGarantia, EstadoGarantia estado)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "UPDATE garantia SET estado=@e WHERE id_garantia=@id", conn);
            cmd.Parameters.AddWithValue("@e", estado.ToString());
            cmd.Parameters.AddWithValue("@id", idGarantia);
            cmd.ExecuteNonQuery();
        }
    }
}
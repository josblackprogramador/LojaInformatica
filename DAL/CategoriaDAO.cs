using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class CategoriaDAO
    {
        public List<Categoria> ListarTodas()
        {
            var lista = new List<Categoria>();
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "SELECT * FROM categoria ORDER BY nome", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Categoria
                {
                    IdCategoria = r.GetInt32("id_categoria"),
                    Nome = r.GetString("nome"),
                    Descricao = r.IsDBNull(r.GetOrdinal("descricao")) ? "" : r.GetString("descricao")
                });
            return lista;
        }

        public void Inserir(Categoria c)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "INSERT INTO categoria (nome, descricao) VALUES (@n,@d)", conn);
            cmd.Parameters.AddWithValue("@n", c.Nome);
            cmd.Parameters.AddWithValue("@d", c.Descricao);
            cmd.ExecuteNonQuery();
        }
    }
}
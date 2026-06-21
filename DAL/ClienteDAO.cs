using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class ClienteDAO
    {
        public List<Cliente> ListarTodos()
        {
            var lista = new List<Cliente>();
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "SELECT * FROM cliente ORDER BY nome", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Cliente
                {
                    IdCliente = r.GetInt32("id_cliente"),
                    Nome = r.GetString("nome"),
                    Contacto = r.IsDBNull(r.GetOrdinal("contacto")) ? "" : r.GetString("contacto"),
                    Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
                    Nif = r.IsDBNull(r.GetOrdinal("nif")) ? "" : r.GetString("nif")
                });
            return lista;
        }

        public void Inserir(Cliente c)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "INSERT INTO cliente (nome, contacto, email, nif) VALUES (@n,@c,@e,@nif)", conn);
            cmd.Parameters.AddWithValue("@n", c.Nome);
            cmd.Parameters.AddWithValue("@c", c.Contacto);
            cmd.Parameters.AddWithValue("@e", c.Email);
            cmd.Parameters.AddWithValue("@nif", c.Nif);
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Cliente c)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "UPDATE cliente SET nome=@n, contacto=@c, email=@e, nif=@nif WHERE id_cliente=@id", conn);
            cmd.Parameters.AddWithValue("@n", c.Nome);
            cmd.Parameters.AddWithValue("@c", c.Contacto);
            cmd.Parameters.AddWithValue("@e", c.Email);
            cmd.Parameters.AddWithValue("@nif", c.Nif);
            cmd.Parameters.AddWithValue("@id", c.IdCliente);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "DELETE FROM cliente WHERE id_cliente=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
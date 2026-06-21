using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class FornecedorDAO
    {
        public List<Fornecedor> ListarTodos()
        {
            var lista = new List<Fornecedor>();
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "SELECT * FROM fornecedor ORDER BY nome", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                lista.Add(new Fornecedor
                {
                    IdFornecedor = r.GetInt32("id_fornecedor"),
                    Nome = r.GetString("nome"),
                    Contacto = r.IsDBNull(r.GetOrdinal("contacto")) ? "" : r.GetString("contacto"),
                    Email = r.IsDBNull(r.GetOrdinal("email")) ? "" : r.GetString("email"),
                    Endereco = r.IsDBNull(r.GetOrdinal("endereco")) ? "" : r.GetString("endereco")
                });
            return lista;
        }

        public void Inserir(Fornecedor f)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "INSERT INTO fornecedor (nome,contacto,email,endereco) VALUES (@n,@c,@e,@end)", conn);
            cmd.Parameters.AddWithValue("@n", f.Nome);
            cmd.Parameters.AddWithValue("@c", f.Contacto);
            cmd.Parameters.AddWithValue("@e", f.Email);
            cmd.Parameters.AddWithValue("@end", f.Endereco);
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Fornecedor f)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "UPDATE fornecedor SET nome=@n,contacto=@c,email=@e,endereco=@end WHERE id_fornecedor=@id", conn);
            cmd.Parameters.AddWithValue("@n", f.Nome);
            cmd.Parameters.AddWithValue("@c", f.Contacto);
            cmd.Parameters.AddWithValue("@e", f.Email);
            cmd.Parameters.AddWithValue("@end", f.Endereco);
            cmd.Parameters.AddWithValue("@id", f.IdFornecedor);
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = Conexao.ObterConexao();
            using var cmd = new MySqlCommand(
                "DELETE FROM fornecedor WHERE id_fornecedor=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
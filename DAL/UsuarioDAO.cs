using LojaInformatica.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    public class UsuarioDAO
    {
     
        public Usuario Autenticar(string nome, string senha)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "SELECT * FROM usuario WHERE nome = @nome AND senha = @senha";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", nome);
            cmd.Parameters.AddWithValue("@senha", senha);
            using var reader = cmd.ExecuteReader();

            if (reader.Read()) return MapearUsuario(reader);

            return null;
        }

        // Lista todos os utilizadores
        public List<Usuario> ListarTodos()
        {
            var lista = new List<Usuario>();
            using var conn = Conexao.ObterConexao();
            string sql = "SELECT * FROM usuario ORDER BY nome";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(MapearUsuario(reader));

            return lista;
        }

        
        public Usuario BuscarPorId(int id)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "SELECT * FROM usuario WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();

            if (reader.Read()) return MapearUsuario(reader);

            return null;
        }

        // Insere novo utilizador
        public void Inserir(Usuario u)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "INSERT INTO usuario (nome, senha) VALUES (@nome, @senha)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@senha", u.Senha);
            cmd.ExecuteNonQuery();
        }

        // Actualiza utilizador existente
        public void Actualizar(Usuario u)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "UPDATE usuario SET nome = @nome, senha = @senha WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@senha", u.Senha);
            cmd.Parameters.AddWithValue("@id", u.Id);
            cmd.ExecuteNonQuery();
        }

        // Elimina utilizador pelo ID
        public void Eliminar(int id)
        {
            using var conn = Conexao.ObterConexao();
            string sql = "DELETE FROM usuario WHERE id = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Mapeia um registo do reader para um objecto Usuario
        private Usuario MapearUsuario(MySqlDataReader r) => new Usuario
        {
            Id = r.GetInt32("id"),
            Nome = r.GetString("nome"),
            Senha = r.GetString("senha")
        };
    }
}
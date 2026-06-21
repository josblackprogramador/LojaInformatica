using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.DAL
{
    // Classe responsável pela ligação ao banco de dados MySQL
    public class Conexao
    {
      
     
        private const string SERVIDOR = "localhost";
        private const string BANCO = "loja_informatica";
        private const string UTILIZADOR = "root";
        private const string SENHA = "";       
        private const int PORTA = 3306;
    

        private static readonly string _connectionString =
            $"Server={SERVIDOR};Port={PORTA};Database={BANCO};" +
            $"User Id={UTILIZADOR};Password={SENHA};" +
            $"CharSet=utf8mb4;Convert Zero Datetime=True;";

        // Retorna uma nova conexão aberta ao MySQL
        public static MySqlConnection ObterConexao()
        {
            try
            {
                var conn = new MySqlConnection(_connectionString);
                conn.Open();
                return conn;
            }
            catch (MySqlException ex)
            {
                throw new Exception(
                    $"Erro ao conectar ao banco de dados:\n{ex.Message}", ex);
            }
        }

        // Testa se a ligação está disponível
        public static bool TestarConexao()
        {
            try
            {
                using var conn = ObterConexao();
                return conn.State == System.Data.ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}
using System.Data;

namespace GerenciadorFinanceiro.DataBase.References
{
    using MySql.Data.MySqlClient;
    using System.Data.SqlClient;

    public class Connection
    {
        private readonly string _connectionString;

            public readonly string _conexao = "Server=localhost;Port=3306;Database=sistemavg;Uid=root;Pwd=;";

            public MySqlConnection GetConnection()
            {
                return new MySqlConnection(_conexao);
            }
        }
    }
    

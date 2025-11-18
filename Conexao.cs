using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{
    
        public class Conexao
        {
            string connectionString =
        "Server=localhost;Database=libteste;Uid=root;Pwd=root;";

            public MySqlConnection Abrir()
            {
                var con = new MySqlConnection(connectionString);
                con.Open();
                return con;
            }
        }
    

}

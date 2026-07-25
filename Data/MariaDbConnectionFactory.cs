using Microsoft.Data.SqlClient; // <-- Cambiado para SQL Server
using Microsoft.Extensions.Configuration;
using System;

namespace LoginMvcMariaDb.Data
{
    public class MariaDbConnectionFactory
    {
        private readonly IConfiguration _configuration;

        public MariaDbConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Ahora retorna un SqlConnection en lugar de MySqlConnection
        public SqlConnection CreateConnection() 
        {
            var connectionString = _configuration.GetConnectionString("MariaDbConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("No existe la cadena de conexión en appsettings.json.");
            }

            return new SqlConnection(connectionString);
        }
    }
}
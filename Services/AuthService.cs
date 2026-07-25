/* Autor: Javier Garcia
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Javier Garcia 17-07-26*/

using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Threading.Tasks;

namespace LoginMvcMariaDb.Services
{
    public class AuthService : IAuthService
    {
        private readonly MariaDbConnectionFactory _connectionFactory;

        public AuthService(MariaDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<LoginResultado> ValidarLoginAsync(string usuarioEmail, string password)
        {
            var resultado = new LoginResultado();

            using (var connection = _connectionFactory.CreateConnection())
            {
                using (var command = new SqlCommand("SP_VALIDAR_LOGIN", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@P_USUARIO_EMAIL", usuarioEmail);
                    command.Parameters.AddWithValue("@P_PASSWORD", password);

                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            resultado.Exito = Convert.ToInt32(reader["EXITO"]) == 1;
                            resultado.Mensaje = reader["MENSAJE"].ToString() ?? string.Empty;

                            if (resultado.Exito)
                            {
                                resultado.IdUsuario = Convert.ToInt32(reader["ID_USUARIO"]);
                                resultado.Usuario = reader["USUARIO"].ToString();
                                resultado.Email = reader["EMAIL"].ToString();
                                resultado.Nombre = reader["NOMBRE"].ToString();
                                resultado.Rol = reader["ROL"].ToString();
                                resultado.IdChofer = reader["ID_CHOFER"] is DBNull ? null : Convert.ToInt32(reader["ID_CHOFER"]);
                                resultado.IdAlumno = reader["ID_ALUMNO"] is DBNull ? null : Convert.ToInt32(reader["ID_ALUMNO"]);
                            }
                        }
                    }
                }
            }

            return resultado;
        }
    }
}
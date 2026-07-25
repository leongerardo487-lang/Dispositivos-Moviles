/* Autor: Owen Rios
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Owen Rios 17-07-26*/

using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models.Chofer;
using LoginMvcMariaDb.ViewModels;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginMvcMariaDb.Services
{
    public class ChoferService : IChoferService
    {
        private readonly MariaDbConnectionFactory _connectionFactory;

        public ChoferService(MariaDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<ChoferResultado> RegistrarAsync(RegistroChoferViewModel model)
        {
            var resultado = new ChoferResultado();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("SP_REGISTRAR_CHOFER", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@P_USUARIO", model.Usuario);
            command.Parameters.AddWithValue("@P_EMAIL", model.Email);
            command.Parameters.AddWithValue("@P_PASSWORD", model.Password);
            command.Parameters.AddWithValue("@P_NOMBRE", model.Nombre);
            command.Parameters.AddWithValue("@P_NUMERO_LICENCIA", model.NumeroLicencia);
            command.Parameters.AddWithValue("@P_PLACA_UNIDAD", model.PlacaUnidad);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                resultado.Exito = Convert.ToInt32(reader["EXITO"]) == 1;
                resultado.Mensaje = reader["MENSAJE"].ToString() ?? string.Empty;
                resultado.IdChofer = reader["ID_CHOFER"] is DBNull ? null : Convert.ToInt32(reader["ID_CHOFER"]);
            }

            return resultado;
        }

        public async Task<SeguimientoResultado> IniciarSeguimientoAsync(SeguimientoChoferRequest request)
        {
            var resultado = new SeguimientoResultado();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("SP_SEGUIMIENTO_CHOFER", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@P_ID_CHOFER", request.IdConductor);
            command.Parameters.AddWithValue("@P_ID_RUTA_ASIGNADA", request.IdRutaAsignada);
            command.Parameters.AddWithValue("@P_LATITUD_INICIAL", request.LatitudInicial);
            command.Parameters.AddWithValue("@P_LONGITUD_INICIAL", request.LongitudInicial);
            command.Parameters.AddWithValue("@P_PERMISO_GPS", request.PermisoGpsActivo);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                resultado.EstatusRegistro = reader["ESTATUS_REGISTRO"].ToString() ?? "ERROR";
                resultado.Mensaje = reader["MENSAJE"].ToString() ?? string.Empty;
                resultado.HoraActivacion = reader["HORA_ACTIVACION"] as string;
                resultado.TransmitiendoEnVivo = reader["TRANSMITIENDO_EN_VIVO"] != DBNull.Value &&
                                                 Convert.ToBoolean(reader["TRANSMITIENDO_EN_VIVO"]);
            }

            return resultado;
        }
    }
}
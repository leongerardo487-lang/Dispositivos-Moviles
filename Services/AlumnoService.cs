/* Autor: Oscar Jimenez
   Empresa: Unimex
   Fecha: 17-07-26
   Marca Cambio: Oscar Jimenez 17-07-26*/

using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models.Alumno;
using LoginMvcMariaDb.ViewModels;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginMvcMariaDb.Services
{
    public class AlumnoService : IAlumnoService
    {
        private readonly MariaDbConnectionFactory _connectionFactory;

        public AlumnoService(MariaDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<AlumnoResultado> RegistrarAsync(RegistroAlumnoViewModel model)
        {
            var resultado = new AlumnoResultado();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("SP_REGISTRAR_ALUMNO", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@P_USUARIO", model.Usuario);
            command.Parameters.AddWithValue("@P_EMAIL", model.Email);
            command.Parameters.AddWithValue("@P_PASSWORD", model.Password);
            command.Parameters.AddWithValue("@P_NOMBRE", model.Nombre);
            command.Parameters.AddWithValue("@P_MATRICULA", model.Matricula);
            command.Parameters.AddWithValue("@P_NOMBRE_TUTOR", (object?)model.NombreTutor ?? DBNull.Value);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                resultado.Exito = Convert.ToInt32(reader["EXITO"]) == 1;
                resultado.Mensaje = reader["MENSAJE"].ToString() ?? string.Empty;
                resultado.IdAlumno = reader["ID_ALUMNO"] is DBNull ? null : Convert.ToInt32(reader["ID_ALUMNO"]);
            }

            return resultado;
        }

        public async Task<TiempoEsperaResultado> ConsultarTiempoEsperaAsync(int idAlumno)
        {
            var resultado = new TiempoEsperaResultado();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand("SP_TIEMPO_ESPERA_ALUMNO", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@P_ID_ALUMNO", idAlumno);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                resultado.AutenticacionValida = Convert.ToBoolean(reader["AUTENTICACION_VALIDA"]);
                resultado.Mensaje = reader["MENSAJE"].ToString() ?? string.Empty;
                resultado.NombreParadaHabitual = reader["NOMBRE_PARADA_HABITUAL"] as string;
                resultado.HorarioTeoricoProgramado = reader["HORARIO_TEORICO_PROGRAMADO"] as string;
                resultado.MinutosEsperaEstimado = reader["MINUTOS_ESPERA_ESTIMADO"] is DBNull
                    ? null : Convert.ToInt32(reader["MINUTOS_ESPERA_ESTIMADO"]);
                resultado.AutobusEnMovimiento = reader["AUTOBUS_EN_MOVIMIENTO"] != DBNull.Value &&
                                                 Convert.ToBoolean(reader["AUTOBUS_EN_MOVIMIENTO"]);
            }

            return resultado;
        }
        // En AlumnoService.cs, dentro de la clase:
public async Task<LlegadaDestinoResultado> ConsultarLlegadaDestinoAsync(int idUnidadTransporte)
{
    var resultado = new LlegadaDestinoResultado();

    using var connection = _connectionFactory.CreateConnection();
    using var command = new SqlCommand("SP_LLEGADA_DESTINO", connection)
    {
        CommandType = CommandType.StoredProcedure
    };
    command.Parameters.AddWithValue("@P_ID_UNIDAD_TRANSPORTE", idUnidadTransporte);

    await connection.OpenAsync();
    using var reader = await command.ExecuteReaderAsync();
    if (await reader.ReadAsync())
    {
        resultado.DestinoCampus = reader["DESTINO_CAMPUS"] as string;
        resultado.DistanciaRestanteKilometros = reader["DISTANCIA_RESTANTE_KILOMETROS"] is DBNull
            ? null : Convert.ToDecimal(reader["DISTANCIA_RESTANTE_KILOMETROS"]);
        resultado.HoraEstimadaArribo = reader["HORA_ESTIMADA_ARRIBO"] as string;
        resultado.EstadoPuntualidad = reader["ESTADO_PUNTUALIDAD"] as string;
        resultado.TraficoDetectado = reader["TRAFICO_DETECTADO"] as string;
    }

    return resultado;
}

public async Task<List<ParadaRutaDto>> ConsultarParadasRutaAsync(int idRuta)
{
    var lista = new List<ParadaRutaDto>();

    using var connection = _connectionFactory.CreateConnection();
    using var command = new SqlCommand("SP_PARADAS_RUTA", connection)
    {
        CommandType = CommandType.StoredProcedure
    };
    command.Parameters.AddWithValue("@P_ID_RUTA", idRuta);

    await connection.OpenAsync();
    using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        lista.Add(new ParadaRutaDto
        {
            IdParada = Convert.ToInt32(reader["ID_PARADA"]),
            NombreParada = reader["NOMBRE_PARADA"].ToString() ?? string.Empty,
            Orden = Convert.ToInt32(reader["ORDEN"]),
            Latitud = Convert.ToDecimal(reader["LATITUD"]),
            Longitud = Convert.ToDecimal(reader["LONGITUD"]),
            HorarioTeorico = reader["HORARIO_TEORICO"].ToString() ?? string.Empty
        });
    }

    return lista;
}
    }
}
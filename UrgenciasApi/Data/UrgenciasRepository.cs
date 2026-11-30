using System.Data;
using Microsoft.Data.SqlClient;
using UrgenciasApi.Models;

namespace UrgenciasApi.Data;

public class UrgenciasRepository
{
    private readonly IConfiguration _configuration;

    public UrgenciasRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private async Task<SpResultado> EjecutarSpAsync(string spName, string xml)
    {
        using var connection = new SqlConnection(
            _configuration.GetConnectionString("UrgenciasDB")
        );

        using var command = new SqlCommand(spName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        string xmlLimpio = LimpiarDeclaracionXml(xml);

        command.Parameters.Add(new SqlParameter("@_iDEBUG", SqlDbType.Int)
        {
            Value = 0
        });

        command.Parameters.Add(new SqlParameter("@_cDatos", SqlDbType.Xml)
        {
            Value = xmlLimpio
        });

        var iError = new SqlParameter("@_iError", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        var cError = new SqlParameter("@_cError", SqlDbType.VarChar, 1000)
        {
            Direction = ParameterDirection.Output
        };

        var cResultado = new SqlParameter("@_cResultado", SqlDbType.Xml)
        {
            Direction = ParameterDirection.Output
        };

        command.Parameters.Add(iError);
        command.Parameters.Add(cError);
        command.Parameters.Add(cResultado);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return new SpResultado
        {
            CodigoError = (int)iError.Value,
            MensajeError = cError.Value?.ToString(),
            ResultadoXml = cResultado.Value?.ToString()
        };
    }

    public Task<SpResultado> AsignarCasoAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_casos", xml);

    public Task<SpResultado> AnularCasoAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_anular", xml);

    public Task<SpResultado> AceptarDemoraAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_Aceptar_demora", xml);

    public Task<SpResultado> InformarInstitucionAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_informar_institucion", xml);

    public Task<SpResultado> RechazarDemoraAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_Rechazar_demora", xml);

    public Task<SpResultado> PingAsync(string xml) =>
        EjecutarSpAsync("dbo.PA_Servicio_IntegracionOSDE_ping", xml);

    private string LimpiarDeclaracionXml(string xml)
    {
        if (xml.TrimStart().StartsWith("<?xml"))
        {
            int indiceFinDeclaracion = xml.IndexOf("?>", StringComparison.Ordinal);
            if (indiceFinDeclaracion != -1)
            {
                return xml.Substring(indiceFinDeclaracion + 2).TrimStart();
            }
        }
        return xml;
    }
}

using Microsoft.AspNetCore.Mvc;
using UrgenciasApi.Data;

[ApiController]
[Route("casos")]
public class CasosController : ControllerBase
{
    private readonly UrgenciasRepository _repository;

    public CasosController(UrgenciasRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> AsignarCaso()
    {
        try
        {
            var xml = await LeerXmlAsync();
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] XML recibido ");

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.AsignarCasoAsync(xml);

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SP Código: {result.CodigoError}, Mensaje: {result.MensajeError}");

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            Console.WriteLine($"StackTrace: {ex.StackTrace}");
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("{numCaso}/anular")]
    public async Task<IActionResult> AnularCaso(string numCaso)
    {
        try
        {
            var xml = await LeerXmlAsync();

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] XML ANULAR recibido para caso {numCaso}");

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.AnularCasoAsync(xml);

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SP Código: {result.CodigoError}, Mensaje: {result.MensajeError}");

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("{numCaso}/aceptar-demora")]
    [Consumes("application/xml")]
    public async Task<IActionResult> AceptarDemora(string numCaso)
    {
        try
        {
            var xml = await LeerXmlAsync();

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] XML ACEPTAR DEMORA recibido para caso {numCaso}");

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.AceptarDemoraAsync(xml);

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SP Código: {result.CodigoError}, Mensaje: {result.MensajeError}");

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("{numCaso}/informar-institucion")]
    [Consumes("application/xml")]
    public async Task<IActionResult> InformarInstitucion(string numCaso)
    {
        try
        {
            var xml = await LeerXmlAsync();

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.InformarInstitucionAsync(xml);

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPost("{numCaso}/rechazar-demora")]
    [Consumes("application/xml")]
    public async Task<IActionResult> RechazarDemora(string numCaso)
    {
        try
        {
            var xml = await LeerXmlAsync();

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] XML RECHAZAR DEMORA recibido para caso {numCaso}");

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.RechazarDemoraAsync(xml);

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SP Código: {result.CodigoError}, Mensaje: {result.MensajeError}");

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }
    [HttpPost("/ping")]
    [Consumes("application/xml")]
    public async Task<IActionResult> Ping()
    {
        try
        {
            var xml = await LeerXmlAsync();

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] XML PING recibido");

            if (string.IsNullOrWhiteSpace(xml))
                return BadRequest("El XML está vacío");

            var result = await _repository.PingAsync(xml);

            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SP Código: {result.CodigoError}, Mensaje: {result.MensajeError}");

            if (result.CodigoError != 0)
                return StatusCode(500, result.MensajeError);

            return Ok(result.ResultadoXml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }
    private async Task<string> LeerXmlAsync()
    {
        using var reader = new StreamReader(Request.Body);
        return await reader.ReadToEndAsync();
    }


}
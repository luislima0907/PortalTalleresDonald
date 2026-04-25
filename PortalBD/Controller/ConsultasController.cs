using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalBD.Context;
using System.Data;

namespace PortalBD.Controller;

[ApiController]
[Route("api/[controller]")]
public class ConsultasController : ControllerBase
{
    private readonly DonaldV2DbContext _db;

    public ConsultasController(DonaldV2DbContext db)
    {
        _db = db;
    }

    // Helper que ejecuta un stored procedure y devuelve resultados dinámicos
    private async Task<List<Dictionary<string, object?>>> ExecuteStoredProcedureAsync(string procedureName, params (string Name, object? Value)[] parameters)
    {
        var results = new List<Dictionary<string, object?>>();
        var connection = _db.Database.GetDbConnection();
        var closeAfter = false;
        try
        {
            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                closeAfter = true;
            }

            using var command = connection.CreateCommand();
            command.CommandText = procedureName;
            command.CommandType = CommandType.StoredProcedure;

            foreach (var (Name, Value) in parameters)
            {
                var p = command.CreateParameter();
                p.ParameterName = Name;
                p.Value = Value ?? DBNull.Value;
                command.Parameters.Add(p);
            }

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var colName = reader.GetName(i);
                    var val = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i);
                    row[colName] = val;
                }
                results.Add(row);
            }
        }
        finally
        {
            if (closeAfter && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        return results;
    }

    [HttpGet("OrdenesAbiertasPorPlaca/{placa}")]
    public async Task<IActionResult> OrdenesAbiertasPorPlaca(string placa)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_OrdenesAbiertasPorPlaca", ("@Placa", placa));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("SucursalConMasVentasPorMes")]
    public async Task<IActionResult> SucursalConMasVentasPorMes([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_SucursalConMasVentasPorMes", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("MarcaMasAtendidaPorPeriodo")]
    public async Task<IActionResult> MarcaMasAtendidaPorPeriodo([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_MarcaMasAtendidaPorPeriodo", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("MaterialMasUtilizadoPorSucursalYPeriodo")]
    public async Task<IActionResult> MaterialMasUtilizadoPorSucursalYPeriodo([FromQuery] int codigoSucursal, [FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_MaterialMasUtilizadoPorSucursalYPeriodo", ("@CodigoSucursal", codigoSucursal), ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("EmpleadoMasTrabajadoPorPeriodo")]
    public async Task<IActionResult> EmpleadoMasTrabajadoPorPeriodo([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_EmpleadoMasTrabajadoPorPeriodo", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("CotizacionEmpleadoPeriodo")]
    public async Task<IActionResult> CotizacionEmpleadoPeriodo([FromQuery] int codigoProveedor, [FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_CotizacionEmpleadoPeriodo", ("@CodigoProveedor", codigoProveedor), ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("VentasPorPeriodo")]
    public async Task<IActionResult> VentasPorPeriodo([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_VentasPorPeriodo", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("VentasPorDepartamentoMunicipio")]
    public async Task<IActionResult> VentasPorDepartamentoMunicipio([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_VentasPorDepartamentoMunicipio", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("VentasPorMarcaYLinea")]
    public async Task<IActionResult> VentasPorMarcaYLinea([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_VentasPorMarcaYLinea", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("ProductoMasUtilizadoPorPeriodo")]
    public async Task<IActionResult> ProductoMasUtilizadoPorPeriodo([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
    {
        try
        {
            var data = await ExecuteStoredProcedureAsync("sp_ProductoMasUtilizadoPorPeriodo", ("@FechaInicio", fechaInicio.Date), ("@FechaFin", fechaFin.Date));
            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
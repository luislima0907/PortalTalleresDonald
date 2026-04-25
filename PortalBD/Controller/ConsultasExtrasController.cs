using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PortalBD.Context;

namespace PortalBD.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultasExtrasController : ControllerBase
    {
        private readonly DonaldV2DbContext _db;

        public ConsultasExtrasController(DonaldV2DbContext db)
        {
            _db = db;
        }

        // Helper genérico para ejecutar un stored procedure y devolver una lista de diccionarios (columna -> valor)
        private async Task<List<Dictionary<string, object?>>> EjecutarStoredProcedureAsync(string nombreSp, CancellationToken cancellationToken = default)
        {
            var results = new List<Dictionary<string, object?>>();

            var conn = _db.Database.GetDbConnection();
            try
            {
                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync(cancellationToken);

                using var cmd = conn.CreateCommand();
                cmd.CommandText = nombreSp;
                cmd.CommandType = CommandType.StoredProcedure;

                using var reader = await cmd.ExecuteReaderAsync(cancellationToken);

                while (await reader.ReadAsync(cancellationToken))
                {
                    var row = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var name = reader.GetName(i);
                        var value = await reader.IsDBNullAsync(i, cancellationToken) ? null : reader.GetValue(i);
                        row[name] = value;
                    }
                    results.Add(row);
                }
            }
            finally
            {
                try { if (conn.State == ConnectionState.Open) await conn.CloseAsync(); } catch { }
            }

            return results;
        }

        [HttpGet("top-vehiculos-ingresos")]
        public async Task<IActionResult> TopVehiculosIngresos(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_TopVehiculosIngresos", cancellationToken);
            return Ok(data);
        }

        [HttpGet("top-clientes-ingresos")]
        public async Task<IActionResult> TopClientesIngresos(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_TopClientesIngresos", cancellationToken);
            return Ok(data);
        }

        [HttpGet("citas-sin-orden")]
        public async Task<IActionResult> CitasSinOrdenTrabajo(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_CitasSinOrdenTrabajo", cancellationToken);
            return Ok(data);
        }

        [HttpGet("repuestos-alta-rotacion")]
        public async Task<IActionResult> RepuestosAltaRotacion(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_RepuestosAltaRotacion", cancellationToken);
            return Ok(data);
        }

        [HttpGet("clientes-ausentes")]
        public async Task<IActionResult> ClientesAusentes(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_ClientesAusentes", cancellationToken);
            return Ok(data);
        }

        [HttpGet("distribucion-clientes-tipo")]
        public async Task<IActionResult> DistribucionClientesPorTipo(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_DistribucionClientesPorTipo", cancellationToken);
            return Ok(data);
        }

        [HttpGet("citas-canceladas-por-sucursal")]
        public async Task<IActionResult> CitasCanceladasPorSucursal(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_CitasCanceladasPorSucursal", cancellationToken);
            return Ok(data);
        }

        [HttpGet("porcentaje-exito-citas")]
        public async Task<IActionResult> PorcentajeExitoCitas(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_PorcentajeExitoCitas", cancellationToken);
            return Ok(data);
        }

        [HttpGet("ventas-por-marca-repuesto")]
        public async Task<IActionResult> PrecioVentaTotalPorMarcaRepuesto(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_PrecioVentaTotalPorMarcaRepuesto", cancellationToken);
            return Ok(data);
        }

        [HttpGet("mapa-clientes-departamento")]
        public async Task<IActionResult> MapaClientesDepartamento(CancellationToken cancellationToken)
        {
            var data = await EjecutarStoredProcedureAsync("sp_MapaClientesDepartamento", cancellationToken);
            return Ok(data);
        }
    }
}


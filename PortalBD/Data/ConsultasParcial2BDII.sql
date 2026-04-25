-- a. Cree una consulta que muestre todas las órdenes abiertas colocando únicamente la placa de un carro.
CREATE OR ALTER PROCEDURE sp_OrdenesAbiertasPorPlaca
	@Placa VARCHAR(20)
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					o.NumeroOrden,
					o.FechaOrden,
					o.Estado,
					c.Placa
				FROM 
					OrdeDeTrabajo AS o
				INNER JOIN 
					Cita AS ci ON o.NumeroCita = ci.NumeroCita
				INNER JOIN 
					Automovil AS c ON ci.CodigoAutomovil = c.CodigoAutomovil
				WHERE 
					o.Estado = 'A'
					AND c.Placa = @Placa
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500000, 'Error al obtener las órdenes abiertas por placa insertada', 1
	END CATCH
	END

CREATE NONCLUSTERED INDEX [IX_Automovil_Placa] ON [dbo].[Automovil]
(
	[Placa] ASC
)
INCLUDE ([CodigoAutomovil], [CodigoMarca], [CodigoLinea])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_Automovil_MarcaLinea] ON [dbo].[Automovil]
(
	[CodigoMarca] ASC,
	[CodigoLinea] ASC
)
INCLUDE ([CodigoAutomovil], [Placa])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

EXEC sp_OrdenesAbiertasPorPlaca @Placa = 'TZF-0020'

GO

-- b. Cree un reporte que muestre para un período dado de tiempo cuál es la sucursal con más ventas por mes.
CREATE OR ALTER PROCEDURE sp_SucursalConMasVentasPorMes
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					v.CodigoSucursal,
					s.NombreSucursal,
					YEAR(v.FechaVenta) AS Anio,
					MONTH(v.FechaVenta) AS Mes,
					SUM(dv.Subtotal) AS TotalVentas
				FROM 
					Ventas AS v
				INNER JOIN 
					DetalleVenta AS dv ON v.IdVenta = dv.IdVenta
				INNER JOIN 
					Sucursal AS s ON v.CodigoSucursal = s.CodigoSucursal
				WHERE 
					FechaVenta BETWEEN @FechaInicio AND @FechaFin
				GROUP BY 
					v.CodigoSucursal, s.NombreSucursal, YEAR(FechaVenta), MONTH(FechaVenta)
				ORDER BY 
					TotalVentas DESC
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500001, 'Error al obtener la sucursal con más ventas por mes', 1
	END CATCH
	END
GO

CREATE NONCLUSTERED INDEX IX_DetalleVenta_IdVenta
ON [dbo].[DetalleVenta] ([IdVenta] ASC)
INCLUDE ([NumeroManoDeObra], [NumeroOrden], [NumeroDetalleMaterial], [Subtotal])
GO

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleVenta_Subtotal 
ON [dbo].[DetalleVenta] ([IdVenta], [Subtotal])
GO

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_Ventas_SucursalFecha 
ON [dbo].[Ventas] ([IdVenta], [CodigoSucursal], [FechaVenta])
GO

EXEC sp_SucursalConMasVentasPorMes @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- c. Cree un reporte que muestre para un período dado de tiempo cuál es la marca de carro que más se ha
-- atendido.
CREATE OR ALTER PROCEDURE sp_MarcaMasAtendidaPorPeriodo
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					m.Descripcion AS Marca,
					COUNT(*) AS CantidadAtenciones
				FROM 
					Cita AS c
				INNER JOIN 
					Automovil AS a ON c.CodigoAutomovil = a.CodigoAutomovil
				INNER JOIN 
					Marca AS m ON a.CodigoMarca = m.CodigoMarca
				WHERE 
					c.FechaCita BETWEEN @FechaInicio AND @FechaFin
				GROUP BY 
					m.Descripcion
				ORDER BY 
					CantidadAtenciones DESC
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500002, 'Error al obtener la marca de carro más atendida por período', 1
	END CATCH
	END

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_Cita_FechaCita 
ON [dbo].[Cita] ([FechaCita], [CodigoAutomovil])
GO

EXEC sp_MarcaMasAtendidaPorPeriodo @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- d. Para una sucursal, dentro de un período de tiempo cuál es el material más utilizado.
CREATE OR ALTER PROCEDURE sp_MaterialMasUtilizadoPorSucursalYPeriodo
	@CodigoSucursal INT,
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					s.NombreSucursal,
					m.Descripcion AS Material,
					SUM(dm.Unidades) AS TotalUnidades
				FROM 
					MovimientoMaterial AS mm
				INNER JOIN 
					DetalleMovimientoMaterial AS dm ON mm.NumeroMovimiento = dm.NumeroMovimiento
				INNER JOIN 
					Material AS m ON dm.CodigoMaterial = m.CodigoMaterial
				INNER JOIN
				    Sucursal AS s ON mm.CodigoSucursal = s.CodigoSucursal
				WHERE 
					mm.CodigoSucursal = @CodigoSucursal
					AND mm.FechaMovimiento BETWEEN @FechaInicio AND @FechaFin
				GROUP BY 
					s.NombreSucursal, m.Descripcion
				ORDER BY 
					TotalUnidades DESC
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500003, 'Error al obtener el material más utilizado por sucursal y período', 1
	END CATCH
	END

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_MovimientoMaterial_SucursalFecha 
ON dbo.MovimientoMaterial (NumeroMovimiento, CodigoSucursal, FechaMovimiento)
GO

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleMovimiento_NumeroMovimiento 
ON dbo.DetalleMovimientoMaterial (NumeroMovimiento, CodigoMaterial, Unidades);
GO

EXEC sp_MaterialMasUtilizadoPorSucursalYPeriodo @CodigoSucursal = 1, @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

	
GO

-- e. Construya un reporte que muestre por período de tiempo cuál es el empleado que más ha trabajado.
CREATE OR ALTER PROCEDURE sp_EmpleadoMasTrabajadoPorPeriodo
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					e.CodigoEmpleado,
					SUM(DATEDIFF(HOUR, dm.FechaInicio, dm.FechaFin)) AS HorasTrabajadas
				FROM 
					DetalleManoDeObra AS dm
				INNER JOIN 
					Empleado AS e ON dm.CodigoEmpleado = e.CodigoEmpleado
				WHERE 
					dm.FechaInicio >= @FechaInicio AND dm.FechaFin <= @FechaFin
				GROUP BY 
					e.CodigoEmpleado
				ORDER BY 
					HorasTrabajadas DESC
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500004, 'Error al obtener el empleado que más ha trabajado por período', 1
	END CATCH
	END

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleManoDeObra_Horas 
ON dbo.DetalleManoDeObra (CodigoEmpleado, FechaInicio, FechaFin)
GO

EXEC sp_EmpleadoMasTrabajadoPorPeriodo @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- f. Muestre el detalle de cotizaciones por período de tiempo, para un proveedor, se debe colocar el nombre
-- del proveedor
CREATE OR ALTER PROCEDURE sp_CotizacionEmpleadoPeriodo
	@CodigoProveedor INT,
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					c.NumeroCotizacion,
					c.FechaCotizacion,
					COALESCE(s.RazonSocial, CONCAT(s.PrimerNombre, ' ', s.SegundoNombre, ' ', s.PrimerApellido, ' ', s.SegundoApellido)) AS NombreProveedor,
					dc.CodigoMaterial,
					dc.Unidades,
					dc.PrecioCompra,
					pr.CodigoProveedor,
					pr.CodigoSocio
				FROM 
					Cotizacion AS c
				INNER JOIN 
					DetalleCotizacion AS dc ON c.NumeroCotizacion = dc.NumeroCotizacion
				INNER JOIN 
					Requisicion AS r ON c.NumeroRequision = r.NumeroRequision
				INNER JOIN 
					Proveedor AS pr ON c.CodigoProveedore = pr.CodigoProveedor
				INNER JOIN 
					SocioNegocio AS s ON pr.CodigoSocio = s.CodigoSocio
				WHERE 
					pr.CodigoProveedor = @CodigoProveedor
					AND c.FechaCotizacion BETWEEN @FechaInicio AND @FechaFin
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500005, 'Error al obtener el detalle de cotizaciones por período para un proveedor', 1
	END CATCH
	END

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_Cotizacion_ProveedorFecha
ON dbo.Cotizacion (CodigoProveedore, FechaCotizacion)

EXEC sp_CotizacionEmpleadoPeriodo @CodigoProveedor = 10, @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'
	
GO

-- g. Facturación. Crea un reporte de ventas por período de tiempo mostrando. Taller, Sucursal, tipo de cliente,
--mes, venta total.
CREATE OR ALTER PROCEDURE sp_VentasPorPeriodo
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    BEGIN TRANSACTION

        ;WITH VentasFiltradas AS (
            SELECT 
                IdVenta,
                CodigoSucursal,
                CodigoTaller,
                CodigoCliente,
                FechaVenta
            FROM Ventas
            WHERE FechaVenta BETWEEN @FechaInicio AND @FechaFin
        ),
        VentasAgregadas AS (
            SELECT 
                v.IdVenta,
                SUM(dv.Subtotal) AS TotalVenta
            FROM VentasFiltradas AS v
            INNER JOIN DetalleVenta AS dv 
                ON v.IdVenta = dv.IdVenta
            GROUP BY v.IdVenta
        )

        SELECT 
            t.NombreComercial AS Taller,
            s.NombreSucursal AS Sucursal,
            CASE 
                WHEN tsn.Descripcion = 'Persona' THEN 'Persona Particular'
                WHEN tsn.Descripcion = 'Empresa' THEN 'Empresa'
                ELSE 'ONG'
            END AS TipoCliente,
            YEAR(v.FechaVenta) AS Anio,
            MONTH(v.FechaVenta) AS Mes,
            SUM(va.TotalVenta) AS TotalVentas
        FROM VentasFiltradas AS v
        INNER JOIN VentasAgregadas AS va 
            ON v.IdVenta = va.IdVenta
        INNER JOIN Sucursal AS s 
            ON v.CodigoSucursal = s.CodigoSucursal
        INNER JOIN Taller AS t 
            ON v.CodigoTaller = t.CodigoTaller
        INNER JOIN Cliente AS c 
            ON v.CodigoCliente = c.CodigoCliente
        INNER JOIN SocioNegocio sn 
            ON c.CodigoSocio = sn.CodigoSocio
        INNER JOIN TipoSocioNegocio AS tsn 
            ON sn.CodigoTipoSocioNegocio = tsn.CodigoTipoSocioNegocio
        GROUP BY 
            t.NombreComercial, 
            s.NombreSucursal, 
            tsn.Descripcion, 
            YEAR(v.FechaVenta), 
            MONTH(v.FechaVenta)
        ORDER BY 
            TotalVentas DESC
    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    ;THROW 500006, 'Error al obtener el reporte de ventas por período', 1
END CATCH
END
GO

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleVenta_Subtotal
ON DetalleVenta (IdVenta, Subtotal, NumeroManoDeObra, NumeroOrden, NumeroDetalleMaterial)

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleMaterial_Material
ON DetalleMaterial (NumeroManoDeObra, NumeroOrden, NumeroDetalleMaterial, CodigoMaterial)

CREATE NONCLUSTERED INDEX IX_Ventas_Fecha
ON Ventas (FechaVenta)
INCLUDE (IdVenta, CodigoSucursal, CodigoTaller, CodigoCliente, SerieDocumento, NumeroDocumento, CodigoTipoDocumentoFiscal)

CREATE NONCLUSTERED INDEX IX_Cliente
ON Cliente (CodigoCliente)
INCLUDE (CodigoSocio)

CREATE NONCLUSTERED INDEX IX_SocioNegocio
ON SocioNegocio (CodigoSocio)
INCLUDE (CodigoTipoSocioNegocio)

EXEC sp_VentasPorPeriodo @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- h. Facturación. Para período dado de tiempo mostrar las ventas por departamento y municipio. 
CREATE OR ALTER PROCEDURE sp_VentasPorDepartamentoMunicipio
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    BEGIN TRANSACTION

        ;WITH VentasFiltradas AS (
            SELECT 
                v.IdVenta AS IdVenta,
                v.CodigoSucursal AS CodigoSucursal
            FROM Ventas AS v
            WHERE v.FechaVenta BETWEEN @FechaInicio AND @FechaFin
        ),
        VentasAgregadas AS (
            SELECT 
                v.IdVenta AS IdVenta,
                SUM(dv.Subtotal) AS TotalVenta
            FROM VentasFiltradas AS v
            INNER JOIN DetalleVenta AS dv 
                ON v.IdVenta = dv.IdVenta
            GROUP BY v.IdVenta
        )

        SELECT 
            d.Descripcion AS Departamento,
            m.Descripcion AS Municipio,
            SUM(va.TotalVenta) AS TotalVentas
        FROM VentasFiltradas AS v
        INNER JOIN VentasAgregadas AS va 
            ON v.IdVenta = va.IdVenta
        INNER JOIN Sucursal AS s 
            ON v.CodigoSucursal = s.CodigoSucursal
        INNER JOIN SucursalDireccion AS sd 
            ON s.CodigoSucursal = sd.CodigoSucursal
        INNER JOIN Municipio AS m 
            ON sd.CodigoMunicipio = m.CodigoMunicipio
        INNER JOIN Departamento AS d 
            ON m.DepartamentoCodigo = d.CodigoDepartamento
        GROUP BY 
            d.Descripcion, 
            m.Descripcion
        ORDER BY 
            TotalVentas DESC
    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    ;THROW 500008, 'Error al obtener el reporte de ventas por departamento y municipio', 1
END CATCH
END
GO	

EXEC sp_VentasPorDepartamentoMunicipio @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- i. Facturación. Muestre el tota de ventas por período de tiempo por marca y línea de automóvil.
CREATE OR ALTER PROCEDURE sp_VentasPorMarcaYLinea
    @FechaInicio DATE,
    @FechaFin DATE
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    BEGIN TRANSACTION

        ;WITH VentasFiltradas AS (
            SELECT 
                v.IdVenta AS IdVenta
            FROM Ventas AS v
            WHERE v.FechaVenta BETWEEN @FechaInicio AND @FechaFin
        ),
        VentasAgregadas AS (
            SELECT 
                v.IdVenta AS IdVenta,
                dv.NumeroManoDeObra AS NumeroManoDeObra,
                dv.NumeroOrden AS NumeroOrden,
                SUM(dv.Subtotal) AS TotalVenta
            FROM VentasFiltradas AS v
            INNER JOIN DetalleVenta AS dv 
                ON v.IdVenta = dv.IdVenta
            GROUP BY 
                v.IdVenta,
                dv.NumeroManoDeObra,
                dv.NumeroOrden
        )

        SELECT 
            m.Descripcion AS Marca,
            l.Descripcion AS Linea,
            SUM(va.TotalVenta) AS TotalVentas
        FROM VentasAgregadas AS va
        INNER JOIN DetalleManoDeObra AS dmo 
            ON va.NumeroManoDeObra = dmo.NumeroManoDeObra
           AND va.NumeroOrden = dmo.NumeroOrden
        INNER JOIN OrdeDeTrabajo AS o 
            ON dmo.NumeroOrden = o.NumeroOrden
        INNER JOIN Cita AS ci 
            ON o.NumeroCita = ci.NumeroCita
        INNER JOIN Automovil AS a 
            ON ci.CodigoAutomovil = a.CodigoAutomovil
        INNER JOIN Marca AS m 
            ON a.CodigoMarca = m.CodigoMarca
        INNER JOIN Linea AS l 
            ON a.CodigoLinea = l.CodigoLinea
        GROUP BY 
            m.Descripcion, 
            l.Descripcion
        ORDER BY 
            TotalVentas DESC

    COMMIT
END TRY
BEGIN CATCH
    ROLLBACK
    ;THROW 500009, 'Error al obtener el reporte de ventas por marca y línea', 1
END CATCH
END
GO

CREATE NONCLUSTERED INDEX IX_DetalleManoObra_Join
ON DetalleManoDeObra (NumeroManoDeObra, NumeroOrden)

EXEC sp_VentasPorMarcaYLinea @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

GO

-- j. Facturación. Para un período de tiempo mostrar el producto que más se utiliza.
CREATE OR ALTER PROCEDURE sp_ProductoMasUtilizadoPorPeriodo
	@FechaInicio DATE,
	@FechaFin DATE
	AS
	BEGIN
	BEGIN TRY
		SET TRANSACTION ISOLATION LEVEL READ COMMITTED
		BEGIN TRANSACTION
			SELECT 
					m.Descripcion AS Material,
					SUM(dc.Unidades) AS TotalUnidades
				FROM 
					DetalleCotizacion AS dc
				INNER JOIN 
					Cotizacion AS c ON dc.NumeroCotizacion = c.NumeroCotizacion
				INNER JOIN 
					Material AS m ON dc.CodigoMaterial = m.CodigoMaterial
				WHERE 
					c.FechaCotizacion BETWEEN @FechaInicio AND @FechaFin
				GROUP BY 
					m.Descripcion
				ORDER BY 
					TotalUnidades DESC
		COMMIT 
	END TRY
	BEGIN CATCH
		ROLLBACK
		;THROW 500007, 'Error al obtener el producto más utilizado por período', 1
	END CATCH
	END

CREATE NONCLUSTERED COLUMNSTORE INDEX IX_DetalleCotizacion_Unidades
ON DetalleCotizacion (NumeroCotizacion, CodigoMaterial, Unidades)

EXEC sp_ProductoMasUtilizadoPorPeriodo @FechaInicio = '2011-01-01', @FechaFin = '2026-12-31'

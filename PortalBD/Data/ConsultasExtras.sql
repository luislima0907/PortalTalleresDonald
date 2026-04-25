USE DonaldV2
GO

--1. Top 5 Vehículos con más visitas: Identifica qué vehículos (por placa) generan más ingresos por reparaciones constantes.

CREATE OR ALTER PROCEDURE sp_TopVehiculosIngresos
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
    BEGIN TRANSACTION

        ;WITH Materiales AS (
            SELECT 
                NumeroOrden,
                SUM(Unidades * PrecioVenta) AS TotalMaterial
            FROM DetalleMaterial
            GROUP BY NumeroOrden
        ),
        ManoDeObra AS (
            SELECT 
                dmo.NumeroOrden,
                SUM(dmo.Unidades * mo.Precio) AS TotalManoObra
            FROM DetalleManoDeObra AS dmo
            INNER JOIN ManoObra AS mo 
                ON dmo.CodigoManoObra = mo.CodigoManoObra
            GROUP BY dmo.NumeroOrden
        )

        SELECT TOP 5
            a.Placa AS Placa,
            COUNT(DISTINCT ot.NumeroOrden) AS CantidadVisitas,
            SUM(ISNULL(m.TotalMaterial,0) + ISNULL(mo.TotalManoObra,0)) AS TotalIngresos
        FROM Automovil AS a
        INNER JOIN Cita AS ci 
            ON a.CodigoAutomovil = ci.CodigoAutomovil
        INNER JOIN OrdeDeTrabajo AS ot 
            ON ci.NumeroCita = ot.NumeroCita
        LEFT JOIN Materiales AS m 
            ON ot.NumeroOrden = m.NumeroOrden
        LEFT JOIN ManoDeObra AS mo 
            ON ot.NumeroOrden = mo.NumeroOrden
        GROUP BY 
            a.Placa
        ORDER BY 
            TotalIngresos DESC

    COMMIT
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW 500011, 'Error al obtener top vehículos por ingresos', 1
END CATCH
END
GO


EXEC sp_TopVehiculosIngresos



--2. Identifica a los clientes que más ingresos generan (Suma de materiales y mano de obra)
GO
CREATE OR ALTER PROCEDURE sp_TopClientesIngresos
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED
    BEGIN TRANSACTION

        ;WITH Ordenes AS (
            SELECT 
                ot.NumeroOrden,
                ci.CodigoCliente
            FROM OrdeDeTrabajo AS ot
            INNER JOIN Cita AS ci 
                ON ot.NumeroCita = ci.NumeroCita
        ),
        ManoDeObra AS (
            SELECT 
                dmo.NumeroOrden,
                SUM(dmo.Unidades * mo.Precio) AS TotalManoObra
            FROM DetalleManoDeObra AS dmo
            INNER JOIN ManoObra AS mo 
                ON dmo.CodigoManoObra = mo.CodigoManoObra
            GROUP BY dmo.NumeroOrden
        )

        SELECT TOP 10
            CONCAT(sn.PrimerNombre, ' ', sn.PrimerApellido) AS Cliente,
            COUNT(o.NumeroOrden) AS TotalVisitas,
            SUM(ISNULL(mo.TotalManoObra,0)) AS ValorTotalHistorico
        FROM Ordenes AS o
        INNER JOIN Cliente AS c 
            ON o.CodigoCliente = c.CodigoCliente
        INNER JOIN SocioNegocio AS sn 
            ON c.CodigoSocio = sn.CodigoSocio
        LEFT JOIN ManoDeObra AS mo 
            ON o.NumeroOrden = mo.NumeroOrden
        GROUP BY 
            sn.PrimerNombre, 
            sn.PrimerApellido
        ORDER BY 
            ValorTotalHistorico DESC

    COMMIT
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW 500010, 'Error al obtener top clientes por ingresos', 1
END CATCH
END
GO
EXEC sp_TopClientesIngresos


--3. Antigüedad de Citas: Lista las citas que fueron creadas pero nunca se convirtieron en una "Orden de Trabajo" (Citas huérfanas).
GO
CREATE OR ALTER PROCEDURE sp_CitasSinOrdenTrabajo
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION

            SELECT TOP 1000
                c.NumeroCita, 
                c.FechaCita, 
                c.Observaciones,
                CONCAT(sn.PrimerNombre, ' ', sn.PrimerApellido) AS Cliente
            FROM Cita AS c
            INNER JOIN Cliente AS cl 
                ON c.CodigoCliente = cl.CodigoCliente
            INNER JOIN SocioNegocio AS sn 
                ON cl.CodigoSocio = sn.CodigoSocio
            WHERE NOT EXISTS (
                SELECT 1
                FROM OrdeDeTrabajo AS ot
                WHERE ot.NumeroCita = c.NumeroCita
            )

        COMMIT
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW 50003, 'Error al listar citas huérfanas', 1
    END CATCH
END
GO
EXEC sp_CitasSinOrdenTrabajo



--4. Alerta de Stock: Materiales más utilizados (Top Repuestos)
GO
CREATE OR ALTER PROCEDURE sp_RepuestosAltaRotacion
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION
            SELECT TOP 20
                m.Descripcion AS Repuesto,
                SUM(dm.Unidades) AS UnidadesConsumidas,
                COUNT(DISTINCT dm.NumeroOrden) AS NumeroDeOrdenes
            FROM Material AS m
            INNER JOIN DetalleMaterial AS dm ON m.CodigoMaterial = dm.CodigoMaterial
            GROUP BY m.Descripcion
            ORDER BY UnidadesConsumidas DESC
            COMMIT
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK;
            THROW 50004, 'Error al listar repuestos de alta rotación', 1
        END CATCH
END
GO

EXEC sp_RepuestosAltaRotacion


-- 5. Clientes cuya última visita fue hace más de 1 día
GO
CREATE OR ALTER PROCEDURE sp_ClientesAusentes
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION
            SELECT 
                sn.PrimerNombre + ' ' + ISNULL(sn.SegundoNombre, '') + ' ' + sn.PrimerApellido AS Cliente,
                sn.NIT,
                MAX(ot.FechaOrden) AS FechaUltimaVisita,
                DATEDIFF(MONTH, MAX(ot.FechaOrden), GETDATE()) AS MesesAusente
            FROM SocioNegocio AS sn
            INNER JOIN Cliente AS c ON sn.CodigoSocio = c.CodigoSocio
            INNER JOIN Cita AS ci ON c.CodigoCliente = ci.CodigoCliente
            INNER JOIN OrdeDeTrabajo AS ot ON ci.NumeroCita = ot.NumeroCita
            GROUP BY sn.PrimerNombre, sn.SegundoNombre, sn.PrimerApellido, sn.NIT
            HAVING DATEDIFF(DAY, MAX(ot.FechaOrden), GETDATE()) > 1
            ORDER BY FechaUltimaVisita ASC
        COMMIT
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW 50005, 'Error al consultar clientes ausentes', 1
    END CATCH
END

EXEC sp_ClientesAusentes

--6. Distribución de Clientes por Tipo: Conteo de cuántos clientes pertenecen a "Personas", "Empresas" u "ONGs".
GO
CREATE OR ALTER PROCEDURE sp_DistribucionClientesPorTipo
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION
            SELECT 
                tsn.Descripcion AS Categoria, 
                COUNT(c.CodigoCliente) AS TotalClientes
            FROM Cliente AS c
            INNER JOIN SocioNegocio AS sn ON c.CodigoSocio = sn.CodigoSocio
            INNER JOIN TipoSocioNegocio AS tsn ON sn.CodigoTipoSocioNegocio = tsn.CodigoTipoSocioNegocio
            GROUP BY tsn.Descripcion
        COMMIT
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW 50006, 'Error al distribuir clientes por tipo', 1
    END CATCH
END

EXEC sp_DistribucionClientesPorTipo



--7. Sucursales con más Citas Canceladas: Para detectar problemas de servicio al cliente en sedes específicas.
GO
CREATE OR ALTER PROCEDURE sp_CitasCanceladasPorSucursal
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION
            SELECT 
                s.NombreSucursal, 
                COUNT(c.NumeroCita) AS TotalCitas,
                SUM(CASE WHEN ot.NumeroOrden IS NULL THEN 1 ELSE 0 END) AS CitasSinAtender
            FROM Sucursal AS s
            INNER JOIN Cita AS c ON s.CodigoSucursal = c.CodigoSucursal
            LEFT JOIN OrdeDeTrabajo AS ot ON c.NumeroCita = ot.NumeroCita
            GROUP BY s.NombreSucursal
        COMMIT
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW 50007, 'Error al obtener citas canceladas por sucursal', 1;
    END CATCH
END

EXEC sp_CitasCanceladasPorSucursal



--8. Muestra el porcentaje de éxito: Citas que se convirtieron en Órdenes de Trabajo por Sucursal
GO
CREATE OR ALTER PROCEDURE sp_PorcentajeExitoCitas
AS
BEGIN
    BEGIN TRY
        SET TRANSACTION ISOLATION LEVEL READ COMMITTED
        BEGIN TRANSACTION
            SELECT 
                s.NombreSucursal,
                COUNT(c.NumeroCita) AS CitasCreadas,
                COUNT(ot.NumeroOrden) AS OrdenesGeneradas,
                CAST(COUNT(ot.NumeroOrden) AS FLOAT) / CAST(NULLIF(COUNT(c.NumeroCita), 0) AS FLOAT) * 100 AS PorcentajeConversion
            FROM Sucursal AS s
            INNER JOIN Cita AS c ON s.CodigoSucursal = c.CodigoSucursal
            LEFT JOIN OrdeDeTrabajo AS ot ON c.NumeroCita = ot.NumeroCita
            GROUP BY s.NombreSucursal
        COMMIT
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW 50008, 'Error al calcular porcentaje de éxito de citas', 1
    END CATCH
END

EXEC sp_PorcentajeExitoCitas


--9. Ventas por Marca de Repuesto: Identificar qué marca de materiales genera más movimiento económico.

GO
CREATE OR ALTER PROCEDURE sp_PrecioVentaTotalPorMarcaRepuesto
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    BEGIN TRANSACTION

        SELECT 
            m.Descripcion AS Material,
            SUM(dm.Unidades * dm.PrecioVenta) AS PrecioVentaTotal
        FROM DetalleMaterial AS dm
        INNER JOIN Material AS m 
            ON dm.CodigoMaterial = m.CodigoMaterial
        INNER JOIN DetalleVenta AS dv 
            ON dm.NumeroDetalleMaterial = dv.NumeroDetalleMaterial 
           AND dm.NumeroOrden = dv.NumeroOrden
        GROUP BY 
            m.CodigoMaterial,
            m.Descripcion
        ORDER BY 
            PrecioVentaTotal DESC

    COMMIT
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW 50009, 'Error al obtener ventas por marca', 1
END CATCH
END
GO

CREATE NONCLUSTERED INDEX IX_DetalleMaterial_Agregacion
ON DetalleMaterial (CodigoMaterial, NumeroOrden, NumeroDetalleMaterial)
INCLUDE (Unidades, PrecioVenta)

EXEC sp_PrecioVentaTotalPorMarcaRepuesto


--10. Mapa de Clientes por Departamento: Conteo de socios de negocio agrupados por ubicación geográfica.
GO
CREATE OR ALTER PROCEDURE sp_MapaClientesDepartamento
AS
BEGIN
BEGIN TRY
    SET TRANSACTION ISOLATION LEVEL READ COMMITTED
    BEGIN TRANSACTION

        ;WITH SociosUnicos AS (
            SELECT 
                snd.DepartamentoCodigo,
                sn.CodigoSocio
            FROM SocioNegocio AS sn
            INNER JOIN SocioNegocioDireccion AS snd 
                ON sn.CodigoSocio = snd.CodigoSocioNegocio
            GROUP BY 
                snd.DepartamentoCodigo,
                sn.CodigoSocio
        )

        SELECT 
            d.Descripcion AS Departamento,
            COUNT(*) AS CantidadClientes
        FROM SociosUnicos AS su
        INNER JOIN Departamento AS d 
            ON su.DepartamentoCodigo = d.CodigoDepartamento
        GROUP BY 
            d.Descripcion

    COMMIT
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW 50010, 'Error al obtener mapa de clientes por departamento', 1
END CATCH
END
GO

CREATE NONCLUSTERED INDEX IX_SocioDireccion_Ubicacion
ON [dbo].[SocioNegocioDireccion] ([DepartamentoCodigo])
INCLUDE ([CodigoSocioNegocio])

CREATE NONCLUSTERED INDEX IX_Departamento
ON Departamento (CodigoDepartamento)
INCLUDE (Descripcion)


EXEC sp_MapaClientesDepartamento
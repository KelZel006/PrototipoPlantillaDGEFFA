using EditorResoluciones.DA.Repositorios;
using EditorResoluciones.DA.Json;
using EditorResoluciones.DA.Sql;
using Microsoft.Extensions.DependencyInjection;

namespace EditorResoluciones.DA;

/// <summary>Registro de la capa de acceso a datos (DA): repositorios, unidad de trabajo y almacén de archivos.</summary>
public static class RegistroAccesoDatos
{
    /// <summary>
    /// Registra el almacenamiento en SQL Server: las tablas SEFH_ de la base indicada en <see cref="OpcionesAlmacenSql"/>.
    /// Los logos se guardan en la misma base.
    /// </summary>
    public static IServiceCollection AgregarAlmacenamientoSqlServer(this IServiceCollection servicios)
    {
        servicios.AddSingleton<AlmacenSql>();
        servicios.AddSingleton(typeof(IRepositorio<>), typeof(RepositorioSql<>));
        servicios.AddSingleton<IUnidadDeTrabajo, UnidadDeTrabajoSql>();
        servicios.AddSingleton<IDiagnosticoAlmacenamiento, DiagnosticoAlmacenamientoSql>();
        servicios.AddSingleton<IAlmacenArchivos, AlmacenArchivosSql>();
        return servicios;
    }

    /// <summary>
    /// Registra el almacenamiento simulado en archivos JSON. Lo usan las pruebas automáticas, que no dependen de una base
    /// de datos instalada.
    /// </summary>
    public static IServiceCollection AgregarAlmacenamientoJson(this IServiceCollection servicios)
    {
        servicios.AddSingleton<AlmacenJson>();
        servicios.AddSingleton(typeof(IRepositorio<>), typeof(RepositorioJson<>));
        servicios.AddSingleton<IUnidadDeTrabajo, UnidadDeTrabajoJson>();
        servicios.AddSingleton<IDiagnosticoAlmacenamiento, DiagnosticoAlmacenamientoJson>();
        servicios.AddSingleton<IAlmacenArchivos, AlmacenArchivosDisco>();
        return servicios;
    }
}

namespace EditorResoluciones.DA.Repositorios;

/// <summary>Contenido binario de los archivos cargados (logos). Se guarda en la base de datos o en disco, según el almacenamiento.</summary>
public interface IAlmacenArchivos
{
    Task GuardarAsync(string id, byte[] contenido, CancellationToken ct = default);

    /// <summary>Contenido del archivo, o null si no existe.</summary>
    Task<byte[]?> LeerAsync(string id, CancellationToken ct = default);

    Task EliminarAsync(string id, CancellationToken ct = default);
}

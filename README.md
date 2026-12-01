# Prototipo de editor de plantillas de resoluciones

Editor dinámico de resoluciones administrativas: Cabecera, Considerando y Resuelve, con campos dinámicos,
condiciones de visualización y tablas configurables.

> **Prototipo con datos de prueba.** Todos los datos son ficticios y se guardan en la base SQL Server
> `PlantillasDGEFFA` (tablas `SEFH_`). Los documentos que genere este prototipo no son resoluciones oficiales.

**Estado actual: Fase 3g (cuatro listas: Rubro, Sub Rubro, Tipo Documento y Documento; cinco secciones: Cabecera, Considerando numerado, Por Tanto, Resuelve con PRIMERO, SEGUNDO… y Firmas).** Detalle en
[docs/FASE3C.md](docs/FASE3C.md), [docs/FASE3B.md](docs/FASE3B.md),
[docs/FASE3.md](docs/FASE3.md) y [docs/FASE2.md](docs/FASE2.md). Plan general
en [docs/PLAN.md](docs/PLAN.md). Diseño de referencia en [docs/diseno/referencia.png](docs/diseno/referencia.png).

**En curso: Documento Consolidado (PLAN-AAAANNNN).** Fase 1 (diseño) aprobada en
[docs/CONSOLIDADO-FASE1.md](docs/CONSOLIDADO-FASE1.md). Fase 2 (modelo JSON, transacciones, usuarios de prueba y
permisos) en [docs/CONSOLIDADO-FASE2.md](docs/CONSOLIDADO-FASE2.md). Fase 3 (registro y edición: pantallas A, B y C; el editor trabaja sobre la propuesta y las plantillas vigentes ya no
se editan directamente) en [docs/CONSOLIDADO-FASE3.md](docs/CONSOLIDADO-FASE3.md). Fase 4 (.NET 10, bloques configurables por tipo
documental y comparación palabra por palabra) en [docs/CONSOLIDADO-FASE4.md](docs/CONSOLIDADO-FASE4.md). Fase 5 (envío a
verificación, revisión jurídica y devoluciones) en [docs/CONSOLIDADO-FASE5.md](docs/CONSOLIDADO-FASE5.md). Fase 6
(aprobación, publicación transaccional, vigencia y consolidado de plantillas) en
[docs/CONSOLIDADO-FASE6.md](docs/CONSOLIDADO-FASE6.md). Fase 7 (auditoría, concurrencia, permisos y cobertura de las reglas 1 a 20) en
[docs/CONSOLIDADO-FASE7.md](docs/CONSOLIDADO-FASE7.md). Fase 8 (estrategia para la base de datos real, propuesta para aprobación) en
[docs/CONSOLIDADO-FASE8.md](docs/CONSOLIDADO-FASE8.md). Scripts de las tablas para SQL Server 2019 y PostgreSQL en
[database/README.md](database/README.md).

## Tecnologías

| Parte | Tecnología |
|---|---|
| Backend | C# · ASP.NET Core 10 (LTS) (API REST con controladores) |
| Frontend | Angular 22 (componentes standalone, signals, sin zone.js) · TypeScript · CSS |
| Datos | SQL Server 2019 o superior (tablas `SEFH_`); archivos JSON solo para las pruebas automáticas |
| Pruebas | xUnit (backend) · Vitest (frontend) |
| Entorno | Visual Studio Code (también abre en Visual Studio 2022/2026) |

## Estructura

```
PrototipoPlantillaDGEFFA/
├── EditorResoluciones.sln                 Solución con las carpetas 1.DATA … 6.FRONT
├── 1.DATA/EditorResoluciones.DA/          Acceso a datos (DA)
│   ├── Repositorios/                      Interfaces IRepositorio<T>, IUnidadDeTrabajo, IAlmacenArchivos
│   ├── Sql/                               Almacenamiento en SQL Server (tablas SEFH_)
│   └── Json/                              Almacenamiento en archivos JSON (pruebas automáticas)
├── 2.OBJECTS/EditorResoluciones.DTO/      Objetos (DTO)
│   ├── Modelos/                           Entidades: plantillas, párrafos, catálogos, consolidados…
│   └── Comun/                             IEntidad, IUsuarioActual, excepciones, opciones JSON
├── 3.RDN/EditorResoluciones.RDN/          Reglas de negocio (RDN)
│   ├── Servicios/ Validacion/ Seguridad/  Servicios de entidades, validadores y permisos
│   ├── Consolidados/                      Propuestas, revisión, publicación y auditoría
│   └── Documento/ Pdf/                    Armado del documento y su PDF
├── 4.WEBAPI/EditorResoluciones.API/       API REST (controladores, manejo de errores, configuración)
│   ├── DatosSemilla/                      Datos de prueba iniciales (versionados)
│   └── Data/                              Datos en ejecución (se crea solo; no se versiona)
├── 5.PRUEBAS/EditorResoluciones.Pruebas/  Pruebas unitarias y de integración
├── 6.FRONT/EditorResoluciones.Front/      Aplicación Angular
│   └── src/app/
│       ├── core/                          Modelos, ApiService, estado del contexto, mensajes de error
│       └── editor/                        Selector de contexto, panel de plantilla, estado de datos
├── database/                              Scripts de SQL Server (SEFH_) y PostgreSQL
└── docs/                                  Plan, documentación por fase y diseño de referencia
```

Dependencias entre capas: `API → RDN → DA → DTO`. Los objetos (DTO) no dependen de ningún proyecto; el acceso a datos
(DA) solo conoce los objetos; las reglas de negocio (RDN) usan DA y DTO; la API solo llama a RDN.

## Requisitos

- SDK de .NET 10 (`dotnet --list-sdks`)
- Node.js 22.22+ o 24.15+ y npm (`node -v`)
- SQL Server 2019 o superior, con acceso por autenticación de Windows
- Visual Studio Code con las extensiones recomendadas (C# Dev Kit y Angular Language Service)

## Ejecutar

Primera vez:

1. Cree la base y cargue las tablas y los datos (en SSMS o con `sqlcmd`):
   ```sql
   CREATE DATABASE PlantillasDGEFFA COLLATE Modern_Spanish_CI_AI;
   ```
   ```bash
   sqlcmd -S localhost -E -C -b -f 65001 -d PlantillasDGEFFA -i database/sqlserver-sefh/01-SEFH-esquema.sql
   sqlcmd -S localhost -E -C -b -f 65001 -d PlantillasDGEFFA -i database/sqlserver-sefh/02-SEFH-datos.sql
   ```
2. Instale las dependencias del frontend:
   ```bash
   cd 6.FRONT/EditorResoluciones.Front
   npm install
   ```

La conexión está en `4.WEBAPI/EditorResoluciones.API/appsettings.json`, sección `Almacenamiento`
(`Server=localhost;Database=PlantillasDGEFFA;Integrated Security=True`). Cámbiela si su servidor o base tienen otro nombre.

En dos terminales:

```bash
dotnet run --project 4.WEBAPI/EditorResoluciones.API --launch-profile http
```
```bash
cd 6.FRONT/EditorResoluciones.Front
npm start
```

Abra <http://localhost:4200>. Angular envía `/api` a la API en `http://localhost:5080` mediante
[6.FRONT/EditorResoluciones.Front/proxy.conf.json](6.FRONT/EditorResoluciones.Front/proxy.conf.json).

En VS Code: **Terminal → Ejecutar tarea → Iniciar todo**, o en **Ejecutar y depurar** elija **API + Frontend**.

### Datos

- La API lee y escribe en las tablas `SEFH_` de la base `PlantillasDGEFFA`. Los logos se guardan en `SEFH_ARCHIVOS`.
- Cada operación que cambia varias tablas es una transacción del motor: se guarda todo o nada. Una escritura con una
  versión desactualizada responde 409.
- `SEFH_BLOQUEOS_PLANTILLA` y `SEFH_SECUENCIAS_PLAN` se recalculan solas cada vez que cambian los documentos.
- `OrdenRegistro` conserva el orden en que se agregó cada registro; la aplicación lista en ese orden.
- Cada tabla lleva la auditoría `ESTADO` (`ACTIVO`/`INACTIVO`), `USU_CRE`, `FEC_CRE`, `USU_MOD` y `FEC_MOD`: la API guarda el
  usuario que crea o modifica cada registro. La llave primaria de cada tabla se llama `ID_<siglas>_SEQ` (`ID_PLA_SEQ`…).
- **Para volver a los datos iniciales**, borre la base, créela otra vez y ejecute los dos scripts.
- La carpeta `Data/` y `DatosSemilla/` ya no las usa la aplicación. `generar-sefh.js` todavía toma de `Data/` los datos de
  `02-SEFH-datos.sql`.
- Para volver a los archivos JSON, ponga `"Proveedor": "Json"` en la sección `Almacenamiento`.

### Plantillas generales y específicas

Rubro y Sub Rubro son obligatorios; Tipo Documento, Documento y Beneficios son opcionales. Una lista vacía significa que la
plantilla sirve para cualquier valor de esa lista. A cada registro le corresponde la plantilla vigente **más específica** que
coincida: una Aclaratoria de ONGS con ISV usa la plantilla de ISV, si existe, y una con ISR usa la general de Aclaratoria de
ONGS. Se consulta en `GET /api/plantillas-vigentes/aplicable` y en la pantalla **Consolidado de Plantillas**.

## Pruebas

```bash
dotnet test EditorResoluciones.sln
```

Las pruebas usan su propia copia de datos en archivos JSON (`5.PRUEBAS/EditorResoluciones.Pruebas/DatosPrueba/`) y
no necesitan SQL Server. Las del almacenamiento en SQL Server (`AlmacenSqlServerPruebas`) solo se ejecutan si existe la
variable `PRUEBAS_SQLSERVER` con la conexión al servidor; cada una crea una base temporal y la borra:

```bash
PRUEBAS_SQLSERVER="Server=localhost;Integrated Security=True;TrustServerCertificate=True" dotnet test EditorResoluciones.sln
```
```bash
cd 6.FRONT/EditorResoluciones.Front
npx ng test --watch=false
```

## API REST

Todas las colecciones de la tabla ofrecen `GET` (listar), `GET /{id}`, `POST`, `PUT /{id}` y `DELETE /{id}?version=n`.

| Ruta | Filtros de `GET` |
|---|---|
| `/api/rubros` | — |
| `/api/subrubros` | `rubroId` |
| `/api/tipos-documento` | — |
| `/api/clases-documento` | — |
| `/api/beneficios` | — |
| `/api/plantillas` | `rubroId`, `subRubroId`, `tipoDocumentoId`, `claseDocumentoId`, `beneficioId` |
| `/api/parrafos` | `plantillaId`, `seccion` (ordenados por sección y orden) |
| `/api/campos` | — |
| `/api/solicitudes` | — |
| `/api/detalles-bienes` | `solicitudId` |

Otras rutas:

- `GET /api/plantillas/{id}/pdf?solicitudId=&interlineado=`: PDF de prueba con Cabecera, Considerando y Resuelve.
  Con `solicitudId` se sustituyen los campos, se aplican las condiciones y las filas con campos de lista se repiten
  por cada registro. `interlineado` va de `0.8` a `2.0`, de 0.1 en 0.1 (predeterminado `1.5`). El espacio entre firmas se guarda en la
  plantilla (`espacioFirmasCm`, de 0 a 10 cm).
- `POST /api/plantillas/{id}/logo` (multipart, campo `archivo`) y `DELETE /api/plantillas/{id}/logo`: logo del
  encabezado (PNG o JPEG hasta 1 MB, validado por su contenido). `GET /api/archivos/{id}` devuelve la imagen.
- `POST /api/parrafos/reordenar`: guarda el orden completo de una sección en una sola operación.
  Cuerpo: `{ plantillaId, seccion, elementos: [{ id, version }] }`.
- `POST /api/parrafos/{id}/duplicar`: copia el párrafo, con su condición, justo debajo del original.
- `GET /api/campos/operadores`: operadores de comparación permitidos por tipo de dato.
- `GET /api/campos/{id}/valores`: valores del campo en los datos de prueba (sugerencias para las condiciones).

- `GET /api/historial?coleccion=&entidadId=`: registro de cambios, solo lectura.
- `GET /api/salud`: estado de cada archivo JSON.
- `GET /openapi/v1.json`: especificación OpenAPI, solo en desarrollo.

Respuestas de error (ProblemDetails, en español):

| Código | Cuándo |
|---|---|
| 400 | Validación o referencias inexistentes |
| 404 | El registro no existe |
| 409 | Versión desactualizada o identificador repetido |
| 503 | Archivo de datos dañado |

## PDF

- Se genera con **PDFsharp-MigraDoc 6.2.4 (licencia MIT)**. **No actualizar a la 6.5.0 o posterior** sin revisar la
  licencia: desde esa versión es AGPL-3.0.
- Usa las fuentes de Windows (Arial). Para generar PDF en Linux habrá que incluir un archivo de fuente con el proyecto.
- Orden: Cabecera, Considerando (CONSIDERANDO(n):), «POR TANTO:», «RESUELVE:» (PRIMERO:, SEGUNDO:…) y Firmas. El texto va
  justificado; los títulos, centrados. El pie lleva el texto configurado y «Página X de Y».

## Reglas de los datos

- **Control de versiones optimista.** Cada registro tiene `version`. Un `PUT` o `DELETE` con una versión que no
  coincide con la guardada se rechaza con 409, así nadie pisa sin saberlo el cambio de otra persona.
- **Validación en el servidor.** Se revisan las referencias entre colecciones (por ejemplo, que el sub rubro pertenezca
  al rubro) y se impide eliminar registros que otros usan.
- **Campos dinámicos.** Su origen solo puede ser una colección y una propiedad de una lista permitida. No se ejecutan
  consultas ni código escrito por el usuario.
- **Contenido del editor.** Se guarda como JSON de TipTap y el servidor solo acepta párrafos, listas, saltos de línea,
  campos, negrita, cursiva, subrayado y enlaces http/https/mailto. Calcula por su cuenta los campos usados.
- **Condiciones.** Cada operador debe corresponder al tipo de dato del campo, y el valor debe tener el formato del
  tipo (números con punto, fechas AAAA-MM-DD).
- **Contexto.** Rubro + Sub Rubro + Tipo Documento + Documento identifican una única plantilla.

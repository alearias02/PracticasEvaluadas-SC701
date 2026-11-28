# Autorizacion.DA

Capa de acceso a datos que implementa las consultas a la base de datos de seguridad usando **Dapper**. Invoca stored procedures para obtener información de usuarios y sus perfiles.

## Paquete NuGet

| Propiedad  | Valor |
|------------|-------|
| Id         | `Autorizacion.DA` |
| Versión    | `2.0.9` |
| Feed       | `https://nuget.pkg.github.com/usauriogithub/index.json` |

## Instalación

```bash
dotnet add package Autorizacion.DA --version 2.0.9 --source https://nuget.pkg.github.com/usauriogithub/index.json
```

## Clases principales

| Clase | Implementa | Descripción |
|-------|-----------|-------------|
| `SeguridadDA` | `ISeguridadDA` | Ejecuta stored procedures: `[ObtenerUsuario]` y `[ObtenerPerfilesxUsuario]`. |
| `RepositorioDapper` | `IRepositorioDapper` | Administra la `SqlConnection` usando el connection string `"BDSeguridad"` de la configuración. |

## Stored procedures requeridos

```sql
[ObtenerUsuario]           -- recibe parámetros del modelo Usuario
[ObtenerPerfilesxUsuario]  -- recibe parámetros del modelo Usuario
```

## Configuración requerida (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "BDSeguridad": "Server=...;Database=...;..."
  }
}
```

## Dependencias

- `Dapper` v2.1.35
- `Microsoft.Extensions.Configuration.Abstractions` v2.1.1
- Proyecto: `Autorizacion.Abstracciones`

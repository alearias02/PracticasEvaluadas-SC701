# Autorizacion.Abstracciones

Proyecto de abstracciones (contratos) compartidas para la solución de middleware de autorización. Define las interfaces y modelos que deben implementar las demás capas.

## Paquete NuGet

| Propiedad  | Valor |
|------------|-------|
| Id         | `Autorizacion.Abstracciones` |
| Versión    | `2.0.6` |
| Feed       | `https://nuget.pkg.github.com/usauriogithub/index.json` |

## Instalación

```bash
dotnet add package Autorizacion.Abstracciones --version 2.0.6 --source https://nuget.pkg.github.com/usauriogithub/index.json
```

## Contenido

### Modelos

| Clase | Descripción |
|-------|-------------|
| `Usuario` | Entidad de usuario. Propiedades: `Id` (Guid), `NombreUsuario`, `PasswordHash`, `CorreoElectronico`. |
| `Perfil` | Entidad de perfil/rol. Propiedades: `Id` (int), `Nombre`. |

### Interfaces — Capa de Datos (`DA/`)

| Interfaz | Descripción |
|----------|-------------|
| `ISeguridadDA` | Contratos de acceso a datos: `ObtenerInformacionUsuario`, `ObtenerPerfilesxUsuario`. |
| `IRepositorioDapper` | Proveedor de conexión Dapper: `ObtenerRepositorioDapper()`. |

### Interfaces — Capa de Flujo (`Flujo/`)

| Interfaz | Descripción |
|----------|-------------|
| `IAutorizacionFlujo` | Contratos de negocio: `ObtenerUsuario`, `ObtenerPerfilesxUsuario`. |

## Dependencias

- `System.Data.SqlClient` v4.8.6

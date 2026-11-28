# Autorizacion.Flujo

Capa de lógica de negocio que orquesta el flujo de autorización. Actúa como mediador entre el middleware y la capa de acceso a datos.

## Paquete NuGet

| Propiedad  | Valor |
|------------|-------|
| Id         | `Autorizacion.Flujo` |
| Versión    | `2.0.6` |
| Feed       | `https://nuget.pkg.github.com/usauriogithub/index.json` |

## Instalación

```bash
dotnet add package Autorizacion.Flujo --version 2.0.6 --source https://nuget.pkg.github.com/usauriogithub/index.json
```

## Clases principales

| Clase | Implementa | Descripción |
|-------|-----------|-------------|
| `AutorizacionFlujo` | `IAutorizacionFlujo` | Delega `ObtenerUsuario` y `ObtenerPerfilesxUsuario` a la capa `ISeguridadDA`. |

## Registro de dependencias

```csharp
builder.Services.AddScoped<IAutorizacionFlujo, AutorizacionFlujo>();
```

## Dependencias

- Proyecto: `Autorizacion.Abstracciones`

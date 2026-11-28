# Autorizacion.Middleware

Middleware de ASP.NET Core 8 que enriquece el `HttpContext.User` agregando claims de perfil/rol obtenidos desde la base de datos de seguridad. Se integra en el pipeline de autenticación/autorización estándar de ASP.NET Core.

## Paquete NuGet

| Propiedad  | Valor |
|------------|-------|
| Id         | `Autorizacion.Middleware` |
| Versión    | `2.0.9` |
| Feed       | `https://nuget.pkg.github.com/usauriogithub/index.json` |

## Instalación

```bash
dotnet add package Autorizacion.Middleware --version 2.0.9 --source https://nuget.pkg.github.com/usauriogithub/index.json
```

## Uso

Registrar los servicios e insertar el middleware **entre** `UseAuthentication()` y `UseAuthorization()` en `Program.cs`:

```csharp
// Registro de dependencias
builder.Services.AddScoped<IRepositorioDapper, RepositorioDapper>();
builder.Services.AddScoped<ISeguridadDA, SeguridadDA>();
builder.Services.AddScoped<IAutorizacionFlujo, AutorizacionFlujo>();

// Pipeline HTTP
app.UseAuthentication();
app.AutorizacionClaims();   // ← este middleware
app.UseAuthorization();
```

## Funcionamiento

```
Request autenticado
  → Extrae el Id del usuario desde el claim NameIdentifier
  → Consulta la BD de seguridad para obtener los perfiles del usuario
  → Agrega cada Id de perfil como claim de tipo Role al HttpContext.User
  → Continúa el pipeline
```

## Clases principales

| Clase | Descripción |
|-------|-------------|
| `ClaimsPerfiles` | Middleware principal. Implementa `InvokeAsync`. |
| `ClaimsUsuarioMiddlewareExtensions` | Método de extensión `AutorizacionClaims()` para registro fluido. |

## Dependencias

- `Microsoft.AspNetCore.Http.Abstractions` v2.1.1
- `Microsoft.Extensions.Configuration.Abstractions` v2.1.1
- Proyecto: `Autorizacion.Abstracciones`

## Publicación

Usar el script `publish-middleware-package.ps1` en la raíz de la solución:

```powershell
.\publish-middleware-package.ps1 -Version "2.0.10" -UpdateFeed -GitHubPat "ghp_..."
```


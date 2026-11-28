using Abstracciones.Interfaces.Reglas;
using Abstracciones.Modelos.Seguridad;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Reglas;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace Web.Pages.Cuenta
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginRequest loginInfo { get; set; } = default!;
        public Token token { get; set; }
        private IConfiguracion _configuracion;

        public LoginModel(IConfiguracion configuracion)
        {
            _configuracion = configuracion;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            var hash = Autenticacion.GenerarHash(loginInfo.Password);
            loginInfo.PasswordHash = Autenticacion.ObtenerHash(hash);
            loginInfo.NombreUsuario = loginInfo.CorreoElectronico.Split("@")[0];

            string endpoint = _configuracion.ObtenerMetodo("ApiEndPointsSeguridad", "Login");
            var cliente = new HttpClient();
            var respuesta = await cliente.PostAsJsonAsync<LoginBase>(endpoint, new LoginBase
            {
                NombreUsuario = loginInfo.NombreUsuario,
                CorreoElectronico = loginInfo.CorreoElectronico,
                PasswordHash = loginInfo.PasswordHash
            });
            respuesta.EnsureSuccessStatusCode();

            var resultado = await respuesta.Content.ReadAsStringAsync();
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            token = JsonSerializer.Deserialize<Token>(resultado, opciones);

            if (token.ValidacionExitosa)
            {
                JwtSecurityToken jwtToken = Autenticacion.leerToken(token.AccessToken);
                var claims = Autenticacion.GenerarClaims(jwtToken, token.AccessToken);
                await EstablecerAutenticacion(claims);

                var urlRedirigir = $"{HttpContext.Request.Query["ReturnUrl"]}";
                if (string.IsNullOrEmpty(urlRedirigir))
                    return Redirect("/");
                return LocalRedirect(urlRedirigir);
            }
            return Page();
        }

        private async Task EstablecerAutenticacion(List<Claim> claims)
        {
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(principal);
        }
    }
}

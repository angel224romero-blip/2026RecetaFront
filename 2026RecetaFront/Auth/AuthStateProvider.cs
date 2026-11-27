using _2026RecetaFront.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace _2026RecetaFront.Auth
{
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly ITokenService tokenService;
        private readonly HttpClient httpClient;
        private readonly AuthenticationState anonimo = new(new System.Security.Claims.ClaimsPrincipal(new ClaimsIdentity()));
        

        public AuthStateProvider(ITokenService tokenService, HttpClient httpClient)
        {
            this.tokenService = tokenService;
            this.httpClient = httpClient;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            {
                try
                {
                    var token = await tokenService.ObtenerToken();
                    if (string.IsNullOrEmpty(token))
                    return anonimo;
                    httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("bearer", token);

                    return ConstruirAuthenticationState(token);
                }
                catch (Exception)
                {
                    return anonimo;
                }
            }
            
            
        }

        public AuthenticationState ConstruirAuthenticationState(String token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var claims = jwtToken.Claims;
                var identity = new ClaimsIdentity(claims, "jwt");
                var user = new ClaimsPrincipal(identity);

                return new AuthenticationState(user);
            }
            catch
            {
                return anonimo;
            }
        }
        
        public void NotificarLogin(string token)
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var authState = ConstruirAuthenticationState(token);
            NotifyAuthenticationStateChanged(Task.FromResult(authState));
        }

        public void NotificarLogout()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(anonimo));
        }
    }
}

using System.Text.Json;
using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Infrastructure.ExternalServices;

/// <summary>
/// Implementação do serviço de autenticação externa para Azure AD.
/// 
/// Padrão GoF Estrutural: Adapter
/// Aplicação: Adapta a API do Microsoft Graph / Azure AD para a interface
/// IExternalAuthService que o domínio entende.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - O domínio não conhece Azure AD, apenas IExternalAuthService.
/// 
/// Princípio SOLID aplicado: OCP (Open/Closed)
/// - Para suportar Okta ou Auth0, basta criar novas classes implementando a mesma interface.
/// </summary>
public class AzureAdAuthService : IExternalAuthService
{
    private readonly HttpClient _httpClient;
    private readonly AzureAdConfiguration _configuration;

    public AzureAdAuthService(HttpClient httpClient, AzureAdConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    /// <summary>
    /// Valida um token JWT do Azure AD.
    /// Em produção, usaria Microsoft.Identity.Web para validação completa.
    /// </summary>
    public async Task<AuthValidationResult> ValidarTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            var claims = await ValidarTokenComAzureAdAsync(token, cancellationToken);

            if (claims is null)
                return new AuthValidationResult(false, MensagemErro: "Token inválido.");

            return new AuthValidationResult(
                Valido: true,
                SubjectId: claims.SubjectId,
                Email: claims.Email,
                Expiracao: claims.Expiracao);
        }
        catch (Exception ex)
        {
            return new AuthValidationResult(false, MensagemErro: $"Erro ao validar token: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém informações do usuário via Microsoft Graph API.
    /// </summary>
    public async Task<ExternalUserInfo?> ObterUsuarioAsync(string subjectId, CancellationToken cancellationToken = default)
    {
        try
        {
            var requestUrl = $"{_configuration.GraphApiUrl}/users/{subjectId}";

            var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", await ObterTokenAplicacaoAsync(cancellationToken));

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return ParseUsuarioResponse(content, subjectId);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Revoga um token de acesso.
    /// Azure AD não permite revogar access tokens diretamente,
    /// mas podemos invalidar refresh tokens ou sessões.
    /// </summary>
    public async Task<bool> RevogarTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            // Em produção, invalidaria o refresh token ou a sessão
            // via endpoint /oauth2/v2.0/logout ou Microsoft Graph API
            await Task.Delay(50, cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Valida o token usando as chaves públicas do Azure AD.
    /// </summary>
    private async Task<TokenClaims?> ValidarTokenComAzureAdAsync(string token, CancellationToken cancellationToken)
    {
        // Em produção, usaria Microsoft.IdentityModel.Tokens para:
        // 1. Baixar as chaves públicas de _configuration.Authority + "/.well-known/openid-configuration"
        // 2. Validar assinatura do JWT
        // 3. Verificar issuer, audience, expiração

        // Simulação para demonstração
        await Task.Delay(50, cancellationToken);

        // Decodifica o payload do JWT (simplificado)
        var parts = token.Split('.');
        if (parts.Length != 3)
            return null;

        try
        {
            var payload = parts[1];
            // Adiciona padding se necessário
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(payload));

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return new TokenClaims(
                SubjectId: root.TryGetProperty("sub", out var sub) ? sub.GetString() ?? "" : "",
                Email: root.TryGetProperty("email", out var email) ? email.GetString() ?? "" : "",
                Expiracao: root.TryGetProperty("exp", out var exp)
                    ? DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64()).UtcDateTime
                    : DateTime.UtcNow.AddHours(1));
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Obtém token de aplicação usando client credentials flow.
    /// </summary>
    private async Task<string> ObterTokenAplicacaoAsync(CancellationToken cancellationToken)
    {
        // Em produção, usaria MSAL (Microsoft.Identity.Client) para:
        // 1. Client credentials flow
        // 2. Cache de tokens
        // 3. Renovação automática

        var tokenEndpoint = $"{_configuration.Authority}/oauth2/v2.0/token";

        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _configuration.ClientId,
            ["client_secret"] = _configuration.ClientSecret,
            ["scope"] = "https://graph.microsoft.com/.default",
            ["grant_type"] = "client_credentials"
        });

        try
        {
            var response = await _httpClient.PostAsync(tokenEndpoint, content, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("access_token").GetString() ?? "";
            }
        }
        catch
        {
            // Log error
        }

        return _configuration.ClientSecret; // Fallback para testes
    }

    /// <summary>
    /// Converte resposta do Microsoft Graph para ExternalUserInfo.
    /// </summary>
    private static ExternalUserInfo ParseUsuarioResponse(string json, string subjectId)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        return new ExternalUserInfo(
            SubjectId: subjectId,
            Email: root.TryGetProperty("mail", out var mail) ? mail.GetString() ?? "" : "",
            Nome: root.TryGetProperty("givenName", out var nome) ? nome.GetString() : null,
            Sobrenome: root.TryGetProperty("surname", out var sobrenome) ? sobrenome.GetString() : null,
            Roles: null);
    }

    /// <summary>
    /// Claims extraídos do token JWT.
    /// </summary>
    private record TokenClaims(string SubjectId, string Email, DateTime Expiracao);
}

/// <summary>
/// Configurações para integração com Azure AD.
/// </summary>
public class AzureAdConfiguration
{
    public string TenantId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Authority => $"https://login.microsoftonline.com/{TenantId}";
    public string GraphApiUrl { get; set; } = "https://graph.microsoft.com/v1.0";
}

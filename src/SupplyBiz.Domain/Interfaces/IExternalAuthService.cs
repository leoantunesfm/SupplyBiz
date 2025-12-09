namespace SupplyBiz.Domain.Interfaces;

/// <summary>
/// Interface para serviço de autenticação externa (IAM).
/// 
/// Padrão GoF Estrutural: Adapter
/// Objetivo: Adaptar diferentes provedores de identidade (Azure AD, Okta, Auth0)
/// para uma interface comum que o domínio entende.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - O domínio depende desta abstração, não de SDKs específicos de provedores.
/// 
/// Princípio SOLID aplicado: LSP (Liskov Substitution)
/// - Qualquer implementação pode substituir outra sem quebrar o sistema.
/// </summary>
public interface IExternalAuthService
{
    /// <summary>
    /// Valida um token JWT do provedor externo.
    /// </summary>
    Task<AuthValidationResult> ValidarTokenAsync(string token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém informações do usuário do provedor externo.
    /// </summary>
    Task<ExternalUserInfo?> ObterUsuarioAsync(string subjectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revoga um token de acesso.
    /// </summary>
    Task<bool> RevogarTokenAsync(string token, CancellationToken cancellationToken = default);
}

/// <summary>
/// Resultado da validação de token.
/// </summary>
public record AuthValidationResult(
    bool Valido,
    string? SubjectId = null,
    string? Email = null,
    DateTime? Expiracao = null,
    string? MensagemErro = null);

/// <summary>
/// Informações do usuário obtidas do provedor externo.
/// </summary>
public record ExternalUserInfo(
    string SubjectId,
    string Email,
    string? Nome,
    string? Sobrenome,
    IEnumerable<string>? Roles);

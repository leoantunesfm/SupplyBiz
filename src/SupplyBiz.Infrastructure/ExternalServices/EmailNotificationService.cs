using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Infrastructure.ExternalServices;

/// <summary>
/// Implementação do serviço de notificações via Email.
/// 
/// Padrão GoF Comportamental: Strategy
/// Aplicação: Estratégia alternativa de notificação via SMTP/SendGrid.
/// Intercambiável com WhatsAppNotificationService.
/// 
/// Princípio SOLID aplicado: OCP (Open/Closed)
/// - Esta implementação pode ser substituída sem modificar o código cliente.
/// </summary>
public class EmailNotificationService : INotificationService
{
    private readonly EmailConfiguration _configuration;

    public EmailNotificationService(EmailConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Envia notificação via Email.
    /// </summary>
    public async Task<NotificationResult> EnviarAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        if (!SuportaCanal(notification.Canal))
            return new NotificationResult(false, "Canal não suportado por este serviço.");

        try
        {
            await EnviarEmailAsync(notification, cancellationToken);

            return new NotificationResult(true, IdentificadorExterno: Guid.NewGuid().ToString());
        }
        catch (Exception ex)
        {
            return new NotificationResult(false, $"Erro ao enviar email: {ex.Message}");
        }
    }

    /// <summary>
    /// Envia múltiplos emails em lote.
    /// </summary>
    public async Task<NotificationResult> EnviarEmLoteAsync(IEnumerable<Notification> notifications, CancellationToken cancellationToken = default)
    {
        var tarefas = notifications.Select(n => EnviarAsync(n, cancellationToken));
        var resultados = await Task.WhenAll(tarefas);

        var falhas = resultados.Where(r => !r.Sucesso).ToList();

        if (falhas.Count == 0)
            return new NotificationResult(true);

        return new NotificationResult(false, $"{falhas.Count} emails falharam.");
    }

    /// <summary>
    /// Indica que este serviço suporta apenas o canal Email.
    /// </summary>
    public bool SuportaCanal(NotificationChannel channel)
    {
        return channel == NotificationChannel.Email;
    }

    /// <summary>
    /// Envia email usando SMTP ou serviço externo.
    /// </summary>
    private async Task EnviarEmailAsync(Notification notification, CancellationToken cancellationToken)
    {
        // Em produção, aqui seria integrado com:
        // - System.Net.Mail.SmtpClient
        // - SendGrid SDK
        // - Amazon SES SDK
        // - Mailgun API

        // Simulação de envio
        await Task.Delay(100, cancellationToken);

        // Log da operação (em produção, usar ILogger)
        Console.WriteLine($"[EMAIL] Enviando para: {notification.Destinatario}");
        Console.WriteLine($"[EMAIL] Assunto: {notification.Titulo}");
        Console.WriteLine($"[EMAIL] Corpo: {notification.Mensagem}");
    }
}

/// <summary>
/// Configurações para envio de email.
/// </summary>
public class EmailConfiguration
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
}

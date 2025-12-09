namespace SupplyBiz.Domain.Interfaces;

public interface INotificationService
{
    Task<NotificationResult> EnviarAsync(Notification notification, CancellationToken cancellationToken = default);

    Task<NotificationResult> EnviarEmLoteAsync(IEnumerable<Notification> notifications, CancellationToken cancellationToken = default);

    bool SuportaCanal(NotificationChannel channel);
}

public record Notification(
    string Destinatario,
    string Titulo,
    string Mensagem,
    NotificationChannel Canal,
    IDictionary<string, string>? Metadata = null);

public record NotificationResult(
    bool Sucesso,
    string? MensagemErro = null,
    string? IdentificadorExterno = null);

public enum NotificationChannel
{
    Email = 1,
    WhatsApp = 2,
    Sms = 3,
    Push = 4
}

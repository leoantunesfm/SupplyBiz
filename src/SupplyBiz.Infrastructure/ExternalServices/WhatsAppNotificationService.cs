using System.Text;
using System.Text.Json;
using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Infrastructure.ExternalServices;

public class WhatsAppNotificationService : INotificationService
{
    private readonly HttpClient _httpClient;
    private readonly WhatsAppConfiguration _configuration;

    public WhatsAppNotificationService(HttpClient httpClient, WhatsAppConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<NotificationResult> EnviarAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        if (!SuportaCanal(notification.Canal))
            return new NotificationResult(false, "Canal não suportado por este serviço.");

        try
        {
            var request = CriarRequisicao(notification);
            var response = await _httpClient.PostAsync(
                $"{_configuration.ApiUrl}/{_configuration.PhoneNumberId}/messages",
                request,
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var resultado = await response.Content.ReadAsStringAsync(cancellationToken);
                return new NotificationResult(true, IdentificadorExterno: ExtrairMessageId(resultado));
            }

            var erro = await response.Content.ReadAsStringAsync(cancellationToken);
            return new NotificationResult(false, $"Erro ao enviar WhatsApp: {erro}");
        }
        catch (Exception ex)
        {
            return new NotificationResult(false, $"Exceção ao enviar WhatsApp: {ex.Message}");
        }
    }

    public async Task<NotificationResult> EnviarEmLoteAsync(IEnumerable<Notification> notifications, CancellationToken cancellationToken = default)
    {
        var tarefas = notifications.Select(n => EnviarAsync(n, cancellationToken));
        var resultados = await Task.WhenAll(tarefas);

        var falhas = resultados.Where(r => !r.Sucesso).ToList();

        if (falhas.Count == 0)
            return new NotificationResult(true);

        return new NotificationResult(false, $"{falhas.Count} notificações falharam.");
    }

    public bool SuportaCanal(NotificationChannel channel)
    {
        return channel == NotificationChannel.WhatsApp;
    }

    private HttpContent CriarRequisicao(Notification notification)
    {
        var payload = new
        {
            messaging_product = "whatsapp",
            to = notification.Destinatario,
            type = "template",
            template = new
            {
                name = ObterTemplateName(notification),
                language = new { code = "pt_BR" },
                components = CriarComponentes(notification)
            }
        };

        var json = JsonSerializer.Serialize(payload);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static string ObterTemplateName(Notification notification)
    {
        if (notification.Metadata is null)
            return "mensagem_padrao";
        
        return notification.Metadata.TryGetValue("template", out var template) 
            ? template 
            : "mensagem_padrao";
    }

    private static object[] CriarComponentes(Notification notification)
    {
        return
        [
            new
            {
                type = "body",
                parameters = new object[]
                {
                    new { type = "text", text = notification.Titulo },
                    new { type = "text", text = notification.Mensagem }
                }
            }
        ];
    }

    private static string? ExtrairMessageId(string response)
    {
        try
        {
            using var doc = JsonDocument.Parse(response);
            return doc.RootElement
                .GetProperty("messages")[0]
                .GetProperty("id")
                .GetString();
        }
        catch
        {
            return null;
        }
    }
}

public class WhatsAppConfiguration
{
    public string ApiUrl { get; set; } = "https://graph.facebook.com/v17.0";
    public string PhoneNumberId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
}

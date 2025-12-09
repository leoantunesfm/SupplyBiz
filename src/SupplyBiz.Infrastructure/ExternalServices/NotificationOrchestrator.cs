using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Infrastructure.ExternalServices;

/// <summary>
/// Orquestrador de notificações que seleciona a estratégia correta.
/// 
/// Padrão GoF Comportamental: Strategy (Contexto)
/// Aplicação: Este é o "Contexto" do padrão Strategy. Ele mantém referência
/// para múltiplas estratégias de notificação e seleciona a apropriada
/// baseado no canal solicitado.
/// 
/// Padrão GoF Estrutural: Composite (variação)
/// Aplicação: Agrupa múltiplos serviços de notificação sob uma interface comum.
/// 
/// Princípio SOLID aplicado: OCP (Open/Closed)
/// - Novos canais são adicionados registrando novas estratégias no DI, sem modificar esta classe.
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Depende de INotificationService (abstração), não de implementações concretas.
/// </summary>
public class NotificationOrchestrator : INotificationService
{
    private readonly IEnumerable<INotificationService> _notificationServices;

    /// <summary>
    /// Recebe todas as estratégias de notificação via injeção de dependência.
    /// O container de DI injeta todas as implementações de INotificationService.
    /// </summary>
    public NotificationOrchestrator(IEnumerable<INotificationService> notificationServices)
    {
        // Filtra para não incluir a si mesmo (evita recursão)
        _notificationServices = notificationServices
            .Where(s => s.GetType() != typeof(NotificationOrchestrator))
            .ToList();
    }

    /// <summary>
    /// Seleciona a estratégia correta baseada no canal e envia a notificação.
    /// </summary>
    public async Task<NotificationResult> EnviarAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        var service = SelecionarEstrategia(notification.Canal);

        if (service is null)
            return new NotificationResult(false, $"Nenhum serviço disponível para o canal {notification.Canal}.");

        return await service.EnviarAsync(notification, cancellationToken);
    }

    /// <summary>
    /// Agrupa notificações por canal e distribui para as estratégias corretas.
    /// Otimiza o envio em lote direcionando cada grupo para o serviço apropriado.
    /// </summary>
    public async Task<NotificationResult> EnviarEmLoteAsync(IEnumerable<Notification> notifications, CancellationToken cancellationToken = default)
    {
        var notificationsList = notifications.ToList();

        if (notificationsList.Count == 0)
            return new NotificationResult(true);

        // Agrupa por canal para otimizar envio
        var porCanal = notificationsList.GroupBy(n => n.Canal);
        var tarefas = new List<Task<NotificationResult>>();

        foreach (var grupo in porCanal)
        {
            var service = SelecionarEstrategia(grupo.Key);

            if (service is not null)
            {
                tarefas.Add(service.EnviarEmLoteAsync(grupo, cancellationToken));
            }
        }

        if (tarefas.Count == 0)
            return new NotificationResult(false, "Nenhum serviço disponível para os canais solicitados.");

        var resultados = await Task.WhenAll(tarefas);
        var falhas = resultados.Where(r => !r.Sucesso).ToList();

        if (falhas.Count == 0)
            return new NotificationResult(true);

        return new NotificationResult(false, $"{falhas.Count} lotes falharam.");
    }

    /// <summary>
    /// Verifica se alguma estratégia registrada suporta o canal.
    /// </summary>
    public bool SuportaCanal(NotificationChannel channel)
    {
        return _notificationServices.Any(s => s.SuportaCanal(channel));
    }

    /// <summary>
    /// Seleciona a primeira estratégia que suporta o canal solicitado.
    /// </summary>
    private INotificationService? SelecionarEstrategia(NotificationChannel channel)
    {
        return _notificationServices.FirstOrDefault(s => s.SuportaCanal(channel));
    }
}

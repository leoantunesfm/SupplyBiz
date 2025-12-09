using SupplyBiz.Application.Common;
using SupplyBiz.Domain.Entities;
using SupplyBiz.Domain.Interfaces;

namespace SupplyBiz.Application.Services;

/// <summary>
/// Interface para serviço de notificações de cotações.
/// </summary>
public interface ICotacaoNotificationService
{
    Task<Result> NotificarFornecedoresSobreCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default);
    Task<Result> NotificarCompradoraSobrePropostaAsync(Guid propostaId, CancellationToken cancellationToken = default);
    Task<Result> EnviarLembretesExpiracaoAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Serviço de aplicação para envio de notificações relacionadas a cotações.
/// 
/// Demonstra o uso do padrão Strategy para integração com APIs externas:
/// - Notifica fornecedores sobre novas cotações
/// - Alerta compradores sobre propostas recebidas
/// - Envia lembretes de expiração
/// 
/// Princípio SOLID aplicado: DIP (Dependency Inversion)
/// - Depende de INotificationService, não de implementações concretas.
/// 
/// Princípio SOLID aplicado: SRP (Single Responsibility)
/// - Responsabilidade única de orquestrar notificações de cotações.
/// </summary>
public class CotacaoNotificationService : ICotacaoNotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public CotacaoNotificationService(
        IUnitOfWork unitOfWork,
        INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    /// <summary>
    /// Notifica fornecedores sobre uma nova cotação publicada.
    /// Para cotações privadas: notifica apenas convidados.
    /// Para cotações públicas: notifica fornecedores elegíveis.
    /// </summary>
    public async Task<Result> NotificarFornecedoresSobreCotacaoAsync(Guid cotacaoId, CancellationToken cancellationToken = default)
    {
        var cotacao = await _unitOfWork.Cotacoes.ObterComItensAsync(cotacaoId, cancellationToken);

        if (cotacao is null)
            return Result.Failure("Cotação não encontrada.");

        var fornecedores = cotacao.EhPrivada()
            ? cotacao.FornecedoresConvidados
            : await ObterFornecedoresElegiveisAsync(cancellationToken);

        if (!fornecedores.Any())
            return Result.Success(); // Nenhum fornecedor para notificar

        var notificacoes = fornecedores
            .Where(f => !string.IsNullOrEmpty(f.Telefone) || !string.IsNullOrEmpty(f.Email))
            .Select(f => CriarNotificacaoCotacao(cotacao, f));

        var resultado = await _notificationService.EnviarEmLoteAsync(notificacoes, cancellationToken);

        return resultado.Sucesso
            ? Result.Success()
            : Result.Failure(resultado.MensagemErro ?? "Erro ao enviar notificações.");
    }

    /// <summary>
    /// Notifica a empresa compradora sobre uma nova proposta recebida.
    /// </summary>
    public async Task<Result> NotificarCompradoraSobrePropostaAsync(Guid propostaId, CancellationToken cancellationToken = default)
    {
        var proposta = await _unitOfWork.Propostas.ObterComItensAsync(propostaId, cancellationToken);

        if (proposta is null)
            return Result.Failure("Proposta não encontrada.");

        var compradora = proposta.Cotacao.EmpresaCompradora;
        var destinatario = compradora.Telefone ?? compradora.Email;

        if (string.IsNullOrEmpty(destinatario))
            return Result.Failure("Empresa compradora não possui contato cadastrado.");

        var notificacao = new Notification(
            Destinatario: destinatario,
            Titulo: "Nova Proposta Recebida",
            Mensagem: $"Você recebeu uma nova proposta para a cotação {proposta.Cotacao.Codigo} " +
                      $"da empresa {proposta.EmpresaFornecedora.NomeFantasia}. " +
                      $"Valor total: {proposta.CalcularValorTotal()}.",
            Canal: DeterminarCanalPreferido(compradora),
            Metadata: new Dictionary<string, string>
            {
                ["template"] = "nova_proposta",
                ["cotacao_id"] = proposta.CotacaoId.ToString(),
                ["proposta_id"] = proposta.Id.ToString()
            });

        var resultado = await _notificationService.EnviarAsync(notificacao, cancellationToken);

        return resultado.Sucesso
            ? Result.Success()
            : Result.Failure(resultado.MensagemErro ?? "Erro ao enviar notificação.");
    }

    /// <summary>
    /// Envia lembretes para cotações próximas de expirar.
    /// Útil para execução via job agendado.
    /// </summary>
    public async Task<Result> EnviarLembretesExpiracaoAsync(CancellationToken cancellationToken = default)
    {
        var cotacoesPublicasAbertas = await _unitOfWork.Cotacoes.ObterPublicasAbertasAsync(cancellationToken);

        // Filtra cotações que expiram nos próximos 3 dias
        var proximasExpirar = cotacoesPublicasAbertas
            .Where(c => c.DataExpiracao <= DateTime.UtcNow.AddDays(3))
            .ToList();

        if (proximasExpirar.Count == 0)
            return Result.Success();

        var notificacoes = proximasExpirar
            .Where(c => !string.IsNullOrEmpty(c.EmpresaCompradora.Email))
            .Select(c => new Notification(
                Destinatario: c.EmpresaCompradora.Email!,
                Titulo: "Cotação Próxima de Expirar",
                Mensagem: $"A cotação {c.Codigo} - '{c.Titulo}' expira em " +
                          $"{(c.DataExpiracao - DateTime.UtcNow).Days} dias. " +
                          $"Verifique as propostas recebidas.",
                Canal: NotificationChannel.Email,
                Metadata: new Dictionary<string, string>
                {
                    ["template"] = "lembrete_expiracao",
                    ["cotacao_id"] = c.Id.ToString()
                }));

        var resultado = await _notificationService.EnviarEmLoteAsync(notificacoes, cancellationToken);

        return resultado.Sucesso
            ? Result.Success()
            : Result.Failure(resultado.MensagemErro ?? "Erro ao enviar lembretes.");
    }

    /// <summary>
    /// Obtém fornecedores ativos elegíveis para cotações públicas.
    /// </summary>
    private async Task<IEnumerable<Empresa>> ObterFornecedoresElegiveisAsync(CancellationToken cancellationToken)
    {
        return await _unitOfWork.Empresas.ObterFornecedoresAtivosAsync(cancellationToken);
    }

    /// <summary>
    /// Cria notificação formatada para nova cotação.
    /// </summary>
    private static Notification CriarNotificacaoCotacao(Cotacao cotacao, Empresa fornecedor)
    {
        var tipoVisibilidade = cotacao.EhPrivada() ? "privada" : "pública";

        return new Notification(
            Destinatario: fornecedor.Telefone ?? fornecedor.Email ?? "",
            Titulo: "Nova Cotação Disponível",
            Mensagem: $"Uma nova cotação {tipoVisibilidade} está disponível: '{cotacao.Titulo}'. " +
                      $"Prazo para envio de propostas: {cotacao.DataExpiracao:dd/MM/yyyy HH:mm}. " +
                      $"Empresa: {cotacao.EmpresaCompradora.NomeFantasia}.",
            Canal: DeterminarCanalPreferido(fornecedor),
            Metadata: new Dictionary<string, string>
            {
                ["template"] = "nova_cotacao",
                ["cotacao_id"] = cotacao.Id.ToString(),
                ["empresa_id"] = fornecedor.Id.ToString()
            });
    }

    /// <summary>
    /// Determina o canal de notificação preferido da empresa.
    /// Prefere WhatsApp se tem telefone, senão usa Email.
    /// </summary>
    private static NotificationChannel DeterminarCanalPreferido(Empresa empresa)
    {
        return !string.IsNullOrEmpty(empresa.Telefone)
            ? NotificationChannel.WhatsApp
            : NotificationChannel.Email;
    }
}

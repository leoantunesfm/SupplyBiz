namespace SupplyBiz.Domain.Enums;

/// <summary>
/// Define os tipos de visibilidade de uma cotação.
/// Privada: apenas fornecedores selecionados podem ver.
/// Publica: todos os fornecedores elegíveis podem visualizar.
/// </summary>
public enum TipoVisibilidadeCotacao
{
    Privada = 1,
    Publica = 2
}

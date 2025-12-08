namespace SupplyBiz.Domain.Enums;

/// <summary>
/// Define os status possíveis de uma cotação durante seu ciclo de vida.
/// </summary>
public enum StatusCotacao
{
    Rascunho = 1,
    Publicada = 2,
    EmAnalise = 3,
    Finalizada = 4,
    Cancelada = 5
}

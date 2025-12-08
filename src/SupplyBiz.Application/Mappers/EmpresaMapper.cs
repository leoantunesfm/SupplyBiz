using SupplyBiz.Application.DTOs;
using SupplyBiz.Domain.Entities;

namespace SupplyBiz.Application.Mappers;

/// <summary>
/// Mapper para conversão entre Empresa e seus DTOs.
/// 
/// Padrão GoF Estrutural: Adapter (variação)
/// Objetivo: Adapta a estrutura de dados do domínio para a camada de apresentação.
/// </summary>
public static class EmpresaMapper
{
    public static EmpresaDto ToDto(Empresa empresa)
    {
        return new EmpresaDto(
            empresa.Id,
            empresa.RazaoSocial,
            empresa.NomeFantasia,
            empresa.Cnpj.ObterFormatado(),
            empresa.Telefone,
            empresa.Email,
            empresa.Ativa,
            empresa.Papeis.Select(p => p.ToString()));
    }

    public static IEnumerable<EmpresaDto> ToDto(IEnumerable<Empresa> empresas)
    {
        return empresas.Select(ToDto);
    }

    public static EmpresaParametros ToParametros(CriarEmpresaDto dto)
    {
        return new EmpresaParametros(
            dto.RazaoSocial,
            dto.NomeFantasia,
            dto.Cnpj,
            dto.Telefone,
            dto.Email);
    }
}

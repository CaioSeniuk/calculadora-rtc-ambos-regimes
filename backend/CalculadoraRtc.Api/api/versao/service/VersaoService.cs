using System.Globalization;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Versao.Dto;
using CalculadoraRtc.Api.Versao.Repository;

namespace CalculadoraRtc.Api.Versao.Service;

public class VersaoService(VersaoBaseDadosRepository repository, IConfiguration configuration)
{
    public const string ChaveAmbiente = "Versao:Ambiente";

    /// <summary>Versões da aplicação e do banco em uso. Exemplo: <c>service.GetVersao().VersaoDb</c>.</summary>
    public VersaoDomain GetVersao()
    {
        var ultima = repository.BuscarUltimaVersao();
        return new VersaoDomain(
            VersaoAplicacaoService.VersaoAplicacao,
            ultima.NumeroVersao,
            ultima.Descricao,
            ultima.Data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            // Só o nome: o caminho do servidor não sai na resposta.
            Path.GetFileName(configuration[InjecaoDependencias.ChaveArquivoBanco])!,
            configuration[ChaveAmbiente] ?? "desconhecido");
    }
}

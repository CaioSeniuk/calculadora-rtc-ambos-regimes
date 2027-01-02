using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.SimplesNacional.Validation;
using CalculadoraRtc.Api.Versao.Repository;
using CalculadoraRtc.Api.Versao.Service;

namespace CalculadoraRtc.Api.Config;

public static class InjecaoDependencias
{
    public const string ChaveArquivoBanco = "BancoReferencia:Arquivo";

    /// <summary>
    /// Registra banco, repositórios e serviços do cálculo (todos sem estado).
    /// Exemplo: <c>builder.Services.AddServicosCalculo()</c>.
    /// </summary>
    public static IServiceCollection AddServicosCalculo(this IServiceCollection services) => services
        .AddSingleton(AbrirBanco)
        .AddParametrizacaoSimples()
        .AddNomenclatura()
        .AddValidacaoSimples()
        .AddProcessadorSimples()
        .AddOperacaoSimples()
        .AddAtividadesSimples()
        .AddVersao()
        .AddReferenciaRegimeRegular()
        .AddImpostoSeletivo()
        .AddCbsIbs();

    private static BancoReferencia AbrirBanco(IServiceProvider provider)
    {
        var arquivo = provider.GetRequiredService<IConfiguration>()[ChaveArquivoBanco];
        if (!File.Exists(arquivo))
            throw new InvalidOperationException(
                $"Banco de referência não encontrado em '{arquivo}' ({ChaveArquivoBanco}); " +
                "gere-o com: dotnet run --project CalculadoraRtc.Api -- gerar-banco");
        return new BancoReferencia(arquivo);
    }

    private static IServiceCollection AddReferenciaRegimeRegular(this IServiceCollection services) => services
        .AddSingleton<TratamentoTributarioRepository>()
        .AddSingleton<PercentualReducaoRepository>()
        .AddSingleton<AliquotaPadraoRepository>()
        .AddSingleton<AliquotaAdValoremRepository>()
        .AddSingleton<AliquotaAdRemRepository>()
        .AddSingleton<RedutorCompraGovernamentalRepository>()
        .AddSingleton<TratamentoTributarioService>()
        .AddSingleton<PercentualReducaoService>()
        .AddSingleton<AliquotaReferenciaService>()
        .AddSingleton<AliquotaPadraoService>()
        .AddSingleton<AliquotaAdValoremServicoService>()
        .AddSingleton<RedutorCompraGovernamentalService>();

    private static IServiceCollection AddImpostoSeletivo(this IServiceCollection services) => services
        .AddSingleton<AvaliadorExpressaoAritmetica>()
        .AddSingleton<AliquotaImpostoSeletivoService>()
        .AddSingleton<CalculoImpostoSeletivoService>();

    private static IServiceCollection AddCbsIbs(this IServiceCollection services) => services
        .AddSingleton<ClassificacaoCbsIbsRepository>()
        .AddSingleton<AliquotaCbsIbsService>()
        .AddSingleton<CalculoCbsIbsService>();

    private static IServiceCollection AddParametrizacaoSimples(this IServiceCollection services) => services
        .AddSingleton<TipoDfeCalculoSimplesRepository>()
        .AddSingleton<TipoReceitaBrutaSimplesRepository>()
        .AddSingleton<EnquadramentoRegimeSimplesRepository>()
        .AddSingleton<TransicaoAliquotaCompraGovSimplesRepository>()
        .AddSingleton<SituacaoIssParAliquotaSimplesRepository>()
        .AddSingleton<ClassificacaoTributariaSimplesRepository>()
        .AddSingleton<AtividadeSimplesCalculoRepository>()
        .AddSingleton<ParametroCalculoSimplesService>()
        .AddSingleton<SimplesNacionalCalculoService>();

    private static IServiceCollection AddValidacaoSimples(this IServiceCollection services) => services
        .AddSingleton<NomenclaturaRepository>()
        .AddSingleton<INcmRepository>(p => p.GetRequiredService<NomenclaturaRepository>())
        .AddSingleton<INbsRepository>(p => p.GetRequiredService<NomenclaturaRepository>())
        .AddSingleton<ValidacaoNomenclaturaAdapter>()
        .AddSingleton<ValidacaoGlobalSimples>();

    private static IServiceCollection AddProcessadorSimples(this IServiceCollection services) => services
        .AddSingleton<IClassificacaoItemSimples>(p => p.GetRequiredService<ClassificacaoTributariaSimplesRepository>())
        .AddSingleton<IAtividadeCalculoSimples>(p => p.GetRequiredService<AtividadeSimplesCalculoRepository>())
        .AddSingleton<ResolucaoClassificacaoItemSimples>()
        .AddSingleton<ResolucaoAtividadeItemSimples>()
        .AddSingleton<ProcessadorItemSimples>();

    private static IServiceCollection AddOperacaoSimples(this IServiceCollection services) => services
        .AddSingleton<IParametroOperacaoSimples>(p => p.GetRequiredService<ParametroCalculoSimplesService>())
        .AddSingleton<SimplesNacionalObservabilidadeService>()
        .AddSingleton<IParametroCalculoUnificado>(p => p.GetRequiredService<ParametroCalculoSimplesService>())
        .AddSingleton<ValidacaoOperacaoUnificada>()
        .AddSingleton<CalculoSimplesUnificadoService>()
        .AddSingleton<SimplesNacionalErroService>();

    private static IServiceCollection AddAtividadesSimples(this IServiceCollection services) => services
        .AddSingleton<IAtividadeSimplesRepository, AtividadeSimplesRepository>()
        .AddSingleton<IClassificacaoVigenteSimples>(p => p.GetRequiredService<ClassificacaoTributariaSimplesRepository>())
        .AddSingleton<IParametroReceitaBruta>(p => p.GetRequiredService<ParametroCalculoSimplesService>())
        .AddSingleton<AtividadeSimplesService>();

    private static IServiceCollection AddVersao(this IServiceCollection services) => services
        .AddSingleton<VersaoBaseDadosRepository>()
        .AddSingleton<VersaoAplicacaoService>()
        .AddSingleton<VersaoService>();

    private static IServiceCollection AddNomenclatura(this IServiceCollection services) => services
        .AddSingleton<IClassificacaoNomenclaturaRepository, ClassificacaoTributariaRepository>()
        .AddSingleton<NcmAplicavelRepository>()
        .AddSingleton<NbsAplicavelRepository>()
        .AddSingleton<INomenclaturaService, NomenclaturaService>()
        // Os dois recebem IAplicavelRepository: o registro automático trocaria NCM por NBS.
        .AddSingleton(p => new NcmAplicavelService(p.GetRequiredService<NcmAplicavelRepository>()))
        .AddSingleton(p => new NbsAplicavelService(p.GetRequiredService<NbsAplicavelRepository>()))
        .AddSingleton<ValidacaoNomenclaturaService>();
}

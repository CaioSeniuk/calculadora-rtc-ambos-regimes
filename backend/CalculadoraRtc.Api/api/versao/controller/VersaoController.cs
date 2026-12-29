using CalculadoraRtc.Api.Versao.Dto;
using CalculadoraRtc.Api.Versao.Service;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.Versao.Controller;

[ApiController]
[Tags("Versão da aplicação")]
[Route("versao")]
public class VersaoController(VersaoService versaoService, VersaoAplicacaoService versaoAplicacaoService)
    : ControllerBase
{
    [HttpGet]
    [EndpointName("getVersao")]
    [EndpointSummary("Consultar as informações de versão da aplicação")]
    [EndpointDescription(DescricoesVersao.Consultar)]
    [Produces("application/json")]
    [ProducesResponseType<VersaoDomain>(StatusCodes.Status200OK, "application/json",
        Description = "Informações de versão da instalação")]
    public VersaoDomain GetVersao()
    {
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return versaoService.GetVersao();
    }
}

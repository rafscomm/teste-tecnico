using Microsoft.AspNetCore.Mvc;
using Teste.Application.DTOs;
using Teste.Application.Interfaces;

namespace Teste.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrcamentoController : ControllerBase
{
    private readonly IOrcamentoService _orcamentoService;
    private readonly ILogger<OrcamentoController> _logger;
    public OrcamentoController(IOrcamentoService orcamentoService,ILogger<OrcamentoController> logger)
    {
        _orcamentoService = orcamentoService;
        _logger = logger;
    }
    
    [HttpPost]
    public async Task<ActionResult> Post([FromBody] OrcamentoDto orcamento)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await _orcamentoService.Add(orcamento);

            return Ok(res);
        }
        catch 
        {
            _logger.LogError("Erro ao criar orçamento");
            return StatusCode(500, "Erro interno ao criar orçamento");
        }

    }
}
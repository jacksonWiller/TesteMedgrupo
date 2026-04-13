using Ardalis.Result;
using Clientes.Api.Extensions;
using Clientes.Api.Models;
using Clientes.Aplicacao.Commands.CreateContato;
using Clientes.Aplicacao.Commands.DeleteContato;
using Clientes.Aplicacao.Commands.DesativarContato;
using Clientes.Aplicacao.Commands.UpdateContato;
using Clientes.Aplicacao.Queries.GetAllContatos;
using Clientes.Aplicacao.Queries.GetContatoById;
using Contatos.Aplicacao.Queries.GetAllContatos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace Clientes.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContatosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ContatosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    ////////////////////////
    // POST: /api/contatos
    ////////////////////////

    /// <summary>
    /// Cadastra um novo contato.
    /// </summary>
    /// <response code="200">Retorna o Id do novo contato.</response>
    /// <response code="400">Retorna lista de erros se a requisição for inválida.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<CreateContatoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody][Required] CreateContatoCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    //////////////////////
    // PUT: /api/contatos
    //////////////////////

    /// <summary>
    /// Atualiza um contato existente (apenas contatos ativos).
    /// </summary>
    /// <response code="200">Retorna a resposta com a mensagem de sucesso.</response>
    /// <response code="400">Retorna lista de erros se a requisição for inválida.</response>
    /// <response code="404">Quando nenhum contato é encontrado pelo Id informado ou está inativo.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpPut]
    [Consumes(MediaTypeNames.Application.Json)]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromBody][Required] UpdateContatoCommand command) =>
        (await _mediator.Send(command)).ToActionResult();

    //////////////////////////////
    // PATCH: /api/contatos/{id}/desativar
    //////////////////////////////

    /// <summary>
    /// Desativa um contato pelo Id.
    /// </summary>
    /// <response code="200">Retorna a resposta com a mensagem de sucesso.</response>
    /// <response code="400">Retorna lista de erros se a requisição for inválida.</response>
    /// <response code="404">Quando nenhum contato é encontrado pelo Id informado.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpPatch("{id:guid}/desativar")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Desativar([Required] Guid id) =>
        (await _mediator.Send(new DesativarContatoCommand(id))).ToActionResult();

    //////////////////////////////
    // DELETE: /api/contatos/{id}
    //////////////////////////////

    /// <summary>
    /// Exclui o contato pelo Id.
    /// </summary>
    /// <response code="200">Retorna a resposta com a mensagem de sucesso.</response>
    /// <response code="400">Retorna lista de erros se a requisição for inválida.</response>
    /// <response code="404">Quando nenhum contato é encontrado pelo Id informado.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpDelete("{id:guid}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([Required] Guid id) =>
        (await _mediator.Send(new DeleteContatoCommand(id))).ToActionResult();

    //////////////////////
    // GET: /api/contatos
    //////////////////////

    /// <summary>
    /// Obtém uma lista de todos os contatos ativos.
    /// </summary>
    /// <response code="200">Retorna a lista de contatos ativos.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpGet]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<GetAllContatosQueryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllContatosQuery query) =>
        (await _mediator.Send(query)).ToActionResult();

    //////////////////////////////
    // GET: /api/contatos/{id}
    //////////////////////////////

    /// <summary>
    /// Obtém um contato ativo pelo seu ID.
    /// </summary>
    /// <response code="200">Retorna o contato solicitado.</response>
    /// <response code="404">Quando nenhum contato é encontrado pelo Id informado ou está inativo.</response>
    /// <response code="500">Quando ocorre um erro interno inesperado no servidor.</response>
    [HttpGet("{id:guid}")]
    [Produces(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ApiResponse<GetContatoByIdQueryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([Required] Guid id) =>
        (await _mediator.Send(new GetContatoByIdQuery(id))).ToActionResult();
}

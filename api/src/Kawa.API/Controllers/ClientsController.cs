using Kawa.Application.Commands.RegisterMigrationClient;
using Kawa.Application.Commands.RegisterNewClient;
using Kawa.Application.DTOs;
using Kawa.Application.Queries.GetAllClients;
using Kawa.Application.Queries.GetClientById;
using Kawa.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Kawa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ClientsController(IMediator mediator) : ControllerBase
{
    [HttpPost("new")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterNew(
        [FromBody] RegisterNewClientCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("migration")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterMigration(
        [FromBody] RegisterMigrationClientCommand command,
        CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetClientByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClientDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] ClientType? type,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllClientsQuery(type), ct);
        return Ok(result);
    }
}

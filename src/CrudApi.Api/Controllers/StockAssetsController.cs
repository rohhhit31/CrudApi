using CrudApi.Application.DTOs;
using CrudApi.Application.Features.Assets.Commands;
using CrudApi.Application.Features.Assets.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi.Api.Controllers;

/// <summary>
/// RESTful API controller for managing stock assets.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StockAssetsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockAssetsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Retrieves all stock assets.
    /// </summary>
    /// <returns>A list of all stock assets.</returns>
    /// <response code="200">Returns the list of stock assets.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AssetResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAllAssetsQuery(), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a stock asset by its unique identifier.
    /// </summary>
    /// <param name="id">The GUID of the stock asset.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The requested stock asset.</returns>
    /// <response code="200">Returns the stock asset.</response>
    /// <response code="404">If the stock asset is not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AssetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAssetByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Adds a new stock asset.
    /// </summary>
    /// <param name="request">The asset details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The newly created stock asset.</returns>
    /// <response code="201">Returns the newly created stock asset.</response>
    /// <response code="400">If the request is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(AssetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] AddAssetRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CreateAssetCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates an existing stock asset.
    /// </summary>
    /// <param name="id">The GUID of the stock asset to update.</param>
    /// <param name="request">The updated asset details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated stock asset.</returns>
    /// <response code="200">Returns the updated stock asset.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <response code="404">If the stock asset is not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AssetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAssetRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new UpdateAssetCommand(id, request), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes a stock asset by its unique identifier.
    /// </summary>
    /// <param name="id">The GUID of the stock asset to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="204">The stock asset was deleted successfully.</response>
    /// <response code="404">If the stock asset is not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteAssetCommand(id), cancellationToken);
        return NoContent();
    }
}

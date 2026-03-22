using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Command to delete a stock asset by its identifier.
/// </summary>
public sealed record DeleteAssetCommand(Guid Id) : IRequest<Unit>;

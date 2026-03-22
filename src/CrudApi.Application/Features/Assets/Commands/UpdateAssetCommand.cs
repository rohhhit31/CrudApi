using CrudApi.Application.DTOs;
using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Command to update an existing stock asset.
/// </summary>
public sealed record UpdateAssetCommand(Guid Id, UpdateAssetRequest Request) : IRequest<AssetResponse>;

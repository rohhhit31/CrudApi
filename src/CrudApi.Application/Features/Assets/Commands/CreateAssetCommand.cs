using CrudApi.Application.DTOs;
using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Command to create a new stock asset.
/// </summary>
public sealed record CreateAssetCommand(AddAssetRequest Request) : IRequest<AssetResponse>;

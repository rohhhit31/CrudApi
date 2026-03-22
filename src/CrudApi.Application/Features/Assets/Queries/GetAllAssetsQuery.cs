using CrudApi.Application.DTOs;
using MediatR;

namespace CrudApi.Application.Features.Assets.Queries;

/// <summary>
/// Query to retrieve all stock assets.
/// </summary>
public sealed record GetAllAssetsQuery : IRequest<IReadOnlyList<AssetResponse>>;

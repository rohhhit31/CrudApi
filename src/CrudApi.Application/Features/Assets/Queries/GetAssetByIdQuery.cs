using CrudApi.Application.DTOs;
using MediatR;

namespace CrudApi.Application.Features.Assets.Queries;

/// <summary>
/// Query to retrieve a single stock asset by its identifier.
/// </summary>
public sealed record GetAssetByIdQuery(Guid Id) : IRequest<AssetResponse>;

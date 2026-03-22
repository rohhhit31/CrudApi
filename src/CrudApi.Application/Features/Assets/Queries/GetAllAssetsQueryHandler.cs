using AutoMapper;
using CrudApi.Application.DTOs;
using CrudApi.Domain.Interfaces;
using MediatR;

namespace CrudApi.Application.Features.Assets.Queries;

/// <summary>
/// Handles the <see cref="GetAllAssetsQuery"/>.
/// </summary>
public sealed class GetAllAssetsQueryHandler : IRequestHandler<GetAllAssetsQuery, IReadOnlyList<AssetResponse>>
{
    private readonly IStockAssetRepository _repository;
    private readonly IMapper _mapper;

    public GetAllAssetsQueryHandler(IStockAssetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AssetResponse>> Handle(GetAllAssetsQuery request, CancellationToken cancellationToken)
    {
        var assets = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<AssetResponse>>(assets);
    }
}

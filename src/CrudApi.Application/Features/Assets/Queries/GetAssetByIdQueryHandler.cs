using AutoMapper;
using CrudApi.Application.DTOs;
using CrudApi.Domain.Exceptions;
using CrudApi.Domain.Interfaces;
using MediatR;

namespace CrudApi.Application.Features.Assets.Queries;

/// <summary>
/// Handles the <see cref="GetAssetByIdQuery"/>.
/// </summary>
public sealed class GetAssetByIdQueryHandler : IRequestHandler<GetAssetByIdQuery, AssetResponse>
{
    private readonly IStockAssetRepository _repository;
    private readonly IMapper _mapper;

    public GetAssetByIdQueryHandler(IStockAssetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AssetResponse> Handle(GetAssetByIdQuery request, CancellationToken cancellationToken)
    {
        var asset = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.StockAsset), request.Id);

        return _mapper.Map<AssetResponse>(asset);
    }
}

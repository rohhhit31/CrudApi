using AutoMapper;
using CrudApi.Application.DTOs;
using CrudApi.Domain.Entities;
using CrudApi.Domain.Interfaces;
using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Handles the <see cref="CreateAssetCommand"/>.
/// </summary>
public sealed class CreateAssetCommandHandler : IRequestHandler<CreateAssetCommand, AssetResponse>
{
    private readonly IStockAssetRepository _repository;
    private readonly IMapper _mapper;

    public CreateAssetCommandHandler(IStockAssetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AssetResponse> Handle(CreateAssetCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var asset = StockAsset.Create(
            request.TickerSymbol,
            request.CompanyName,
            request.PurchasePrice,
            request.TargetPrice,
            request.AssetType);

        await _repository.AddAsync(asset, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AssetResponse>(asset);
    }
}

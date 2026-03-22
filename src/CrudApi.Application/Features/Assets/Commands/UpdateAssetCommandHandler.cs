using AutoMapper;
using CrudApi.Application.DTOs;
using CrudApi.Domain.Exceptions;
using CrudApi.Domain.Interfaces;
using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Handles the <see cref="UpdateAssetCommand"/>.
/// </summary>
public sealed class UpdateAssetCommandHandler : IRequestHandler<UpdateAssetCommand, AssetResponse>
{
    private readonly IStockAssetRepository _repository;
    private readonly IMapper _mapper;

    public UpdateAssetCommandHandler(IStockAssetRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<AssetResponse> Handle(UpdateAssetCommand command, CancellationToken cancellationToken)
    {
        var asset = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.StockAsset), command.Id);

        var request = command.Request;

        asset.Update(
            request.TickerSymbol,
            request.CompanyName,
            request.PurchasePrice,
            request.TargetPrice,
            request.AssetType);

        _repository.Update(asset);
        await _repository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AssetResponse>(asset);
    }
}

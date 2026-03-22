using CrudApi.Domain.Exceptions;
using CrudApi.Domain.Interfaces;
using MediatR;

namespace CrudApi.Application.Features.Assets.Commands;

/// <summary>
/// Handles the <see cref="DeleteAssetCommand"/>.
/// </summary>
public sealed class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, Unit>
{
    private readonly IStockAssetRepository _repository;

    public DeleteAssetCommandHandler(IStockAssetRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteAssetCommand command, CancellationToken cancellationToken)
    {
        var asset = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.StockAsset), command.Id);

        _repository.Delete(asset);
        await _repository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

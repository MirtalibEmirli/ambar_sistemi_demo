using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.StockDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.StockCommands;

public class UpdateStockCommand : IRequest<IResult<DomainSuccess<GetStockDto>, DomainError>>
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? MinimumQuantity { get; set; }
    public decimal? MaximumQuantity { get; set; }
}

public class UpdateStockCommandValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
    }
}

public class UpdateStockCommandHandler
    : IRequestHandler<UpdateStockCommand, IResult<DomainSuccess<GetStockDto>, DomainError>>
{
    private readonly IRepository<Stock, int> _repository;
    private readonly IRepository<Warehouse, int> _warehouseRepository;
    private readonly IRepository<Product, int> _productRepository;
    private readonly ILocalizationService _localizer;

    public UpdateStockCommandHandler(
        IRepository<Stock, int> repository,
        IRepository<Warehouse, int> warehouseRepository,
        IRepository<Product, int> productRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetStockDto>, DomainError>> Handle(
        UpdateStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (stock is null)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.StockNotFound)]));

        if (request.Quantity < 0)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.StockQuantityInvalid)]));

        var warehouseExists = await _warehouseRepository.GetAll()
            .AnyAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        var productExists = await _productRepository.GetAll()
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductNotFound)]));

        var stockTaken = await _repository.GetAll()
            .AnyAsync(x => x.WarehouseId == request.WarehouseId && x.ProductId == request.ProductId && x.Id != request.Id, cancellationToken);
        if (stockTaken)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.StockAlreadyExists)]));

        stock.WarehouseId = request.WarehouseId;
        stock.ProductId = request.ProductId;
        stock.Quantity = request.Quantity;
        stock.MinimumQuantity = request.MinimumQuantity;
        stock.MaximumQuantity = request.MaximumQuantity;

        _repository.Update(stock);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetStockDto
        {
            Id = stock.Id,
            WarehouseId = stock.WarehouseId,
            ProductId = stock.ProductId,
            Quantity = stock.Quantity,
            MinimumQuantity = stock.MinimumQuantity,
            MaximumQuantity = stock.MaximumQuantity,
            CreatedDate = stock.CreatedDate,
            LastModifiedDate = stock.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetStockDto>, DomainError>(
            DomainSuccess<GetStockDto>.OK(dto,
                _localizer[nameof(ResponseMessages.StockUpdatedSuccessfully)]));
    }
}

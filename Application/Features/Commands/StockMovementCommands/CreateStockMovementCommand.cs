using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.StockMovementDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Common.Utility;
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.StockMovementCommands;

public class CreateStockMovementCommand : IRequest<IResult<DomainSuccess<GetStockMovementDto>, DomainError>>
{
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int? SupplierId { get; set; }
    public decimal Quantity { get; set; }
    public StockMovementType MovementType { get; set; }
    public string? DocumentNo { get; set; }
    public string? Note { get; set; }
    public DateTime? MovementDate { get; set; }
}

public class CreateStockMovementCommandValidator : AbstractValidator<CreateStockMovementCommand>
{
    public CreateStockMovementCommandValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.DocumentNo).MaximumLength(100);
        RuleFor(x => x.Note).MaximumLength(500);
    }
}

public class CreateStockMovementCommandHandler
    : IRequestHandler<CreateStockMovementCommand, IResult<DomainSuccess<GetStockMovementDto>, DomainError>>
{
    private readonly IRepository<StockMovement, int> _repository;
    private readonly IRepository<Warehouse, int> _warehouseRepository;
    private readonly IRepository<Product, int> _productRepository;
    private readonly IRepository<Supplier, int> _supplierRepository;
    private readonly ILocalizationService _localizer;

    public CreateStockMovementCommandHandler(
        IRepository<StockMovement, int> repository,
        IRepository<Warehouse, int> warehouseRepository,
        IRepository<Product, int> productRepository,
        IRepository<Supplier, int> supplierRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;
        _supplierRepository = supplierRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetStockMovementDto>, DomainError>> Handle(
        CreateStockMovementCommand request, CancellationToken cancellationToken)
    {
        if (request.Quantity <= 0)
            return Result.Failure<DomainSuccess<GetStockMovementDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.StockMovementQuantityInvalid)]));

        var warehouseExists = await _warehouseRepository.GetAll()
            .AnyAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            return Result.Failure<DomainSuccess<GetStockMovementDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        var productExists = await _productRepository.GetAll()
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists)
            return Result.Failure<DomainSuccess<GetStockMovementDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductNotFound)]));

        if (request.SupplierId.HasValue)
        {
            var supplierExists = await _supplierRepository.GetAll()
                .AnyAsync(s => s.Id == request.SupplierId.Value, cancellationToken);
            if (!supplierExists)
                return Result.Failure<DomainSuccess<GetStockMovementDto>, DomainError>(
                    DomainError.NotFound(_localizer[nameof(ResponseMessages.SupplierNotFound)]));
        }

        var stockMovement = new StockMovement
        {
            WarehouseId = request.WarehouseId,
            ProductId = request.ProductId,
            SupplierId = request.SupplierId,
            Quantity = request.Quantity,
            MovementType = request.MovementType,
            DocumentNo = request.DocumentNo?.Trim(),
            Note = request.Note?.Trim(),
            MovementDate = request.MovementDate ?? Utilities.GetDateTimeNowByEnvironment()
        };

        await _repository.AddAsync(stockMovement, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetStockMovementDto
        {
            Id = stockMovement.Id,
            WarehouseId = stockMovement.WarehouseId,
            ProductId = stockMovement.ProductId,
            SupplierId = stockMovement.SupplierId,
            Quantity = stockMovement.Quantity,
            MovementType = stockMovement.MovementType,
            DocumentNo = stockMovement.DocumentNo,
            Note = stockMovement.Note,
            MovementDate = stockMovement.MovementDate,
            CreatedDate = stockMovement.CreatedDate
        };

        return Result.Success<DomainSuccess<GetStockMovementDto>, DomainError>(
            DomainSuccess<GetStockMovementDto>.Created(dto,
                _localizer[nameof(ResponseMessages.StockMovementCreatedSuccessfully)]));
    }
}

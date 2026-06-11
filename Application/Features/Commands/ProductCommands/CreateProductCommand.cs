using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ProductDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.ProductCommands;

public class CreateProductCommand : IRequest<IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string Code { get; set; } = default!;
    public string? Barcode { get; set; }
    public int ProductCategoryId { get; set; }
    public int UnitId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Barcode).MaximumLength(100);
        RuleFor(x => x.ProductCategoryId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
    }
}

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly IRepository<ProductCategory, int> _categoryRepository;
    private readonly IRepository<Unit, int> _unitRepository;
    private readonly ILocalizationService _localizer;

    public CreateProductCommandHandler(
        IRepository<Product, int> repository,
        IRepository<ProductCategory, int> categoryRepository,
        IRepository<Unit, int> unitRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitRepository = unitRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetProductDto>, DomainError>> Handle(
        CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NameAz))
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.ProductNameRequired)]));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.ProductCodeRequired)]));

        var categoryExists = await _categoryRepository.GetAll()
            .AnyAsync(c => c.Id == request.ProductCategoryId, cancellationToken);
        if (!categoryExists)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));

        var unitExists = await _unitRepository.GetAll()
            .AnyAsync(u => u.Id == request.UnitId, cancellationToken);
        if (!unitExists)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UnitNotFound)]));

        var code = request.Code.Trim();
        var codeExists = await _repository.GetAll()
            .AnyAsync(x => x.Code == code, cancellationToken);
        if (codeExists)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductAlreadyExists)]));

        var barcode = request.Barcode?.Trim();
        if (!string.IsNullOrEmpty(barcode))
        {
            var barcodeExists = await _repository.GetAll()
                .AnyAsync(x => x.Barcode == barcode, cancellationToken);
            if (barcodeExists)
                return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                    DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductBarcodeAlreadyExists)]));
        }

        var product = new Product
        {
            NameAz = request.NameAz.Trim(),
            NameEn = request.NameEn?.Trim(),
            NameRu = request.NameRu?.Trim(),
            Code = code,
            Barcode = barcode,
            ProductCategoryId = request.ProductCategoryId,
            UnitId = request.UnitId,
            IsActive = request.IsActive
        };

        await _repository.AddAsync(product, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetProductDto
        {
            Id = product.Id,
            NameAz = product.NameAz,
            NameEn = product.NameEn,
            NameRu = product.NameRu,
            Code = product.Code,
            Barcode = product.Barcode,
            ProductCategoryId = product.ProductCategoryId,
            UnitId = product.UnitId,
            IsActive = product.IsActive,
            CreatedDate = product.CreatedDate,
            LastModifiedDate = product.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetProductDto>, DomainError>(
            DomainSuccess<GetProductDto>.Created(dto,
                _localizer[nameof(ResponseMessages.ProductCreatedSuccessfully)]));
    }
}

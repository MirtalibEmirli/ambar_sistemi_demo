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

public class UpdateProductCommand : IRequest<IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string Code { get; set; } = default!;
    public string? Barcode { get; set; }
    public int ProductCategoryId { get; set; }
    public int UnitId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Barcode).MaximumLength(100);
        RuleFor(x => x.ProductCategoryId).GreaterThan(0);
        RuleFor(x => x.UnitId).GreaterThan(0);
    }
}

public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly IRepository<ProductCategory, int> _categoryRepository;
    private readonly IRepository<Unit, int> _unitRepository;
    private readonly ILocalizationService _localizer;

    public UpdateProductCommandHandler(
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
        UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (product is null)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductNotFound)]));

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
        var codeTaken = await _repository.GetAll()
            .AnyAsync(x => x.Code == code && x.Id != request.Id, cancellationToken);
        if (codeTaken)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductAlreadyExists)]));

        var barcode = request.Barcode?.Trim();
        if (!string.IsNullOrEmpty(barcode))
        {
            var barcodeTaken = await _repository.GetAll()
                .AnyAsync(x => x.Barcode == barcode && x.Id != request.Id, cancellationToken);
            if (barcodeTaken)
                return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                    DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductBarcodeAlreadyExists)]));
        }

        product.NameAz = request.NameAz.Trim();
        product.NameEn = request.NameEn?.Trim();
        product.NameRu = request.NameRu?.Trim();
        product.Code = code;
        product.Barcode = barcode;
        product.ProductCategoryId = request.ProductCategoryId;
        product.UnitId = request.UnitId;
        product.IsActive = request.IsActive;

        _repository.Update(product);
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
            DomainSuccess<GetProductDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ProductUpdatedSuccessfully)]));
    }
}

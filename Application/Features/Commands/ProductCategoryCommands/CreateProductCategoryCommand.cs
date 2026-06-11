using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ProductCategoryDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.ProductCategoryCommands;

public class CreateProductCategoryCommand : IRequest<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public int? ParentId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateProductCategoryCommandValidator : AbstractValidator<CreateProductCategoryCommand>
{
    public CreateProductCategoryCommandValidator()
    {
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
    }
}

public class CreateProductCategoryCommandHandler
    : IRequestHandler<CreateProductCategoryCommand, IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public CreateProductCategoryCommandHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>> Handle(
        CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NameAz))
            return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.ProductCategoryNameRequired)]));

        if (request.ParentId.HasValue)
        {
            var parentExists = await _repository.AnyAsync(c => c.Id == request.ParentId.Value, cancellationToken);
            if (!parentExists)
                return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                    DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));
        }

        var nameAz = request.NameAz.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(x => x.NameAz == nameAz, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductCategoryAlreadyExists)]));

        var productCategory = new ProductCategory
        {
            NameAz = nameAz,
            NameEn = request.NameEn?.Trim(),
            NameRu = request.NameRu?.Trim(),
            ParentId = request.ParentId,
            IsActive = request.IsActive
        };

        await _repository.AddAsync(productCategory, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetProductCategoryDto
        {
            Id = productCategory.Id,
            NameAz = productCategory.NameAz,
            NameEn = productCategory.NameEn,
            NameRu = productCategory.NameRu,
            ParentId = productCategory.ParentId,
            IsActive = productCategory.IsActive,
            CreatedDate = productCategory.CreatedDate,
            LastModifiedDate = productCategory.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetProductCategoryDto>, DomainError>(
            DomainSuccess<GetProductCategoryDto>.Created(dto,
                _localizer[nameof(ResponseMessages.ProductCategoryCreatedSuccessfully)]));
    }
}

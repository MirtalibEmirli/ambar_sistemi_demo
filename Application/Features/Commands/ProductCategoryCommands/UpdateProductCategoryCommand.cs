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

public class UpdateProductCategoryCommand : IRequest<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public int? ParentId { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateProductCategoryCommandValidator : AbstractValidator<UpdateProductCategoryCommand>
{
    public UpdateProductCategoryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
    }
}

public class UpdateProductCategoryCommandHandler
    : IRequestHandler<UpdateProductCategoryCommand, IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public UpdateProductCategoryCommandHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>> Handle(
        UpdateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var productCategory = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (productCategory is null)
            return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));

        if (request.ParentId.HasValue)
        {
            if (request.ParentId.Value == request.Id)
                return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                    DomainError.BadRequest(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));

            var parentExists = await _repository.AnyAsync(c => c.Id == request.ParentId.Value, cancellationToken);
            if (!parentExists)
                return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                    DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));
        }

        var nameAz = request.NameAz.Trim();
        var nameTaken = await _repository.GetAll()
            .AnyAsync(x => x.NameAz == nameAz && x.Id != request.Id, cancellationToken);
        if (nameTaken)
            return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ProductCategoryAlreadyExists)]));

        productCategory.NameAz = nameAz;
        productCategory.NameEn = request.NameEn?.Trim();
        productCategory.NameRu = request.NameRu?.Trim();
        productCategory.ParentId = request.ParentId;
        productCategory.IsActive = request.IsActive;

        _repository.Update(productCategory);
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
            DomainSuccess<GetProductCategoryDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ProductCategoryUpdatedSuccessfully)]));
    }
}

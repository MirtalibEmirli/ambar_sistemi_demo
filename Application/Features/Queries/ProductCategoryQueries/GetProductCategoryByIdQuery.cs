using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ProductCategoryDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ProductCategoryQueries;

public class GetProductCategoryByIdQuery : IRequest<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetProductCategoryByIdQueryHandler
    : IRequestHandler<GetProductCategoryByIdQuery, IResult<DomainSuccess<GetProductCategoryDto>, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetProductCategoryByIdQueryHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetProductCategoryDto>, DomainError>> Handle(
        GetProductCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new GetProductCategoryDto
            {
                Id = c.Id,
                NameAz = c.NameAz,
                NameEn = c.NameEn,
                NameRu = c.NameRu,
                ParentId = c.ParentId,
                IsActive = c.IsActive,
                CreatedDate = c.CreatedDate,
                LastModifiedDate = c.LastModifiedDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetProductCategoryDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));

        return Result.Success<DomainSuccess<GetProductCategoryDto>, DomainError>(
            DomainSuccess<GetProductCategoryDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ProductCategoryRetrievedSuccessfully)]));
    }
}

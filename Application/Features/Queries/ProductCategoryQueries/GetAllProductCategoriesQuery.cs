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

public class GetAllProductCategoriesQuery : IRequest<IResult<DomainSuccess<List<GetProductCategoryDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllProductCategoriesQueryHandler
    : IRequestHandler<GetAllProductCategoriesQuery, IResult<DomainSuccess<List<GetProductCategoryDto>>, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllProductCategoriesQueryHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetProductCategoryDto>>, DomainError>> Handle(
        GetAllProductCategoriesQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(c => c.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(c => c.Id)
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
            .ToListAsync(cancellationToken);

        return Result.Success<DomainSuccess<List<GetProductCategoryDto>>, DomainError>(
            DomainSuccess<List<GetProductCategoryDto>>.OK(items,
                _localizer[nameof(ResponseMessages.ProductCategoriesRetrievedSuccessfully)]));
    }
}

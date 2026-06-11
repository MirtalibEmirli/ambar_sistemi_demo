using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.ProductCategoryDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ProductCategoryQueries;

public class GetAllProductCategoriesWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetProductCategoryDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllProductCategoriesWithPaginationQueryHandler
    : IRequestHandler<GetAllProductCategoriesWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetProductCategoryDto>>, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllProductCategoriesWithPaginationQueryHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetProductCategoryDto>>, DomainError>> Handle(
        GetAllProductCategoriesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(c => c.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(c => c.NameAz.Contains(term)
                || (c.NameEn != null && c.NameEn.Contains(term))
                || (c.NameRu != null && c.NameRu.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(c => c.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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

        var paginated = new PaginatedList<GetProductCategoryDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetProductCategoryDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetProductCategoryDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.ProductCategoriesRetrievedSuccessfully)]));
    }
}

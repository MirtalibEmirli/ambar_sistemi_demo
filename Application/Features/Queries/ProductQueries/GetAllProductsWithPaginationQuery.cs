using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.ProductDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ProductQueries;

public class GetAllProductsWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetProductDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllProductsWithPaginationQueryHandler
    : IRequestHandler<GetAllProductsWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetProductDto>>, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllProductsWithPaginationQueryHandler(IRepository<Product, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetProductDto>>, DomainError>> Handle(
        GetAllProductsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(p => p.NameAz.Contains(term) || p.Code.Contains(term) || (p.Barcode != null && p.Barcode.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new GetProductDto
            {
                Id = p.Id,
                NameAz = p.NameAz,
                NameEn = p.NameEn,
                NameRu = p.NameRu,
                Code = p.Code,
                Barcode = p.Barcode,
                ProductCategoryId = p.ProductCategoryId,
                UnitId = p.UnitId,
                IsActive = p.IsActive,
                CreatedDate = p.CreatedDate,
                LastModifiedDate = p.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetProductDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetProductDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetProductDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.ProductsRetrievedSuccessfully)]));
    }
}

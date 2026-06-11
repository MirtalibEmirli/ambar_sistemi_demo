using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.SupplierDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.SupplierQueries;

public class GetAllSuppliersWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetSupplierDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllSuppliersWithPaginationQueryHandler
    : IRequestHandler<GetAllSuppliersWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetSupplierDto>>, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllSuppliersWithPaginationQueryHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetSupplierDto>>, DomainError>> Handle(
        GetAllSuppliersWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(x => x.Name.Contains(term)
                || (x.TaxNumber != null && x.TaxNumber.Contains(term))
                || (x.Email != null && x.Email.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GetSupplierDto
            {
                Id = x.Id,
                Name = x.Name,
                TaxNumber = x.TaxNumber,
                PhoneNumber = x.PhoneNumber,
                Email = x.Email,
                Address = x.Address,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetSupplierDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetSupplierDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetSupplierDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.SuppliersRetrievedSuccessfully)]));
    }
}

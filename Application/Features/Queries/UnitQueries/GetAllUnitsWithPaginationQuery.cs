using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.UnitDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.UnitQueries;

public class GetAllUnitsWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetUnitDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllUnitsWithPaginationQueryHandler
    : IRequestHandler<GetAllUnitsWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetUnitDto>>, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllUnitsWithPaginationQueryHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetUnitDto>>, DomainError>> Handle(
        GetAllUnitsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(x => x.NameAz.Contains(term) || (x.ShortName != null && x.ShortName.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GetUnitDto
            {
                Id = x.Id,
                NameAz = x.NameAz,
                NameEn = x.NameEn,
                NameRu = x.NameRu,
                ShortName = x.ShortName,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetUnitDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetUnitDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetUnitDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.UnitsRetrievedSuccessfully)]));
    }
}

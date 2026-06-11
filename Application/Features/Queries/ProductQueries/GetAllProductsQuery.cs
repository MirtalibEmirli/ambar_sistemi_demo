using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ProductDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ProductQueries;

public class GetAllProductsQuery : IRequest<IResult<DomainSuccess<List<GetProductDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, IResult<DomainSuccess<List<GetProductDto>>, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllProductsQueryHandler(IRepository<Product, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetProductDto>>, DomainError>> Handle(
        GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(p => p.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(p => p.Id)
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

        return Result.Success<DomainSuccess<List<GetProductDto>>, DomainError>(
            DomainSuccess<List<GetProductDto>>.OK(items,
                _localizer[nameof(ResponseMessages.ProductsRetrievedSuccessfully)]));
    }
}

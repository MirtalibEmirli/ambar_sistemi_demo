using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.SupplierDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.SupplierQueries;

public class GetAllSuppliersQuery : IRequest<IResult<DomainSuccess<List<GetSupplierDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllSuppliersQueryHandler
    : IRequestHandler<GetAllSuppliersQuery, IResult<DomainSuccess<List<GetSupplierDto>>, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllSuppliersQueryHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetSupplierDto>>, DomainError>> Handle(
        GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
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

        return Result.Success<DomainSuccess<List<GetSupplierDto>>, DomainError>(
            DomainSuccess<List<GetSupplierDto>>.OK(items,
                _localizer[nameof(ResponseMessages.SuppliersRetrievedSuccessfully)]));
    }
}

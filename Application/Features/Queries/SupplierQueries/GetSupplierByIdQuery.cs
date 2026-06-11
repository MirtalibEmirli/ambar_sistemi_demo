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

public class GetSupplierByIdQuery : IRequest<IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetSupplierByIdQueryHandler
    : IRequestHandler<GetSupplierByIdQuery, IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetSupplierByIdQueryHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetSupplierDto>, DomainError>> Handle(
        GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetSupplierDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.SupplierNotFound)]));

        return Result.Success<DomainSuccess<GetSupplierDto>, DomainError>(
            DomainSuccess<GetSupplierDto>.OK(dto,
                _localizer[nameof(ResponseMessages.SupplierRetrievedSuccessfully)]));
    }
}

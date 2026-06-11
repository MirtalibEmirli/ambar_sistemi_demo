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

public class GetProductByIdQuery : IRequest<IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, IResult<DomainSuccess<GetProductDto>, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetProductByIdQueryHandler(IRepository<Product, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetProductDto>, DomainError>> Handle(
        GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetProductDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductNotFound)]));

        return Result.Success<DomainSuccess<GetProductDto>, DomainError>(
            DomainSuccess<GetProductDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ProductRetrievedSuccessfully)]));
    }
}

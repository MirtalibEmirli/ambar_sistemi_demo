using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.SupplierDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.SupplierCommands;

public class CreateSupplierCommand : IRequest<IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    public string Name { get; set; } = default!;
    public string? TaxNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxNumber).MaximumLength(50);
        RuleFor(x => x.PhoneNumber).MaximumLength(50);
        RuleFor(x => x.Email).MaximumLength(200);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class CreateSupplierCommandHandler
    : IRequestHandler<CreateSupplierCommand, IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public CreateSupplierCommandHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetSupplierDto>, DomainError>> Handle(
        CreateSupplierCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetSupplierDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.SupplierNameRequired)]));

        var taxNumber = request.TaxNumber?.Trim();
        if (!string.IsNullOrWhiteSpace(taxNumber))
        {
            var exists = await _repository.GetAll()
                .AnyAsync(x => x.TaxNumber == taxNumber, cancellationToken);
            if (exists)
                return Result.Failure<DomainSuccess<GetSupplierDto>, DomainError>(
                    DomainError.Conflict(_localizer[nameof(ResponseMessages.SupplierAlreadyExists)]));
        }

        var supplier = new Supplier
        {
            Name = request.Name.Trim(),
            TaxNumber = taxNumber,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Email = request.Email?.Trim(),
            Address = request.Address?.Trim(),
            IsActive = request.IsActive
        };

        await _repository.AddAsync(supplier, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetSupplierDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            TaxNumber = supplier.TaxNumber,
            PhoneNumber = supplier.PhoneNumber,
            Email = supplier.Email,
            Address = supplier.Address,
            IsActive = supplier.IsActive,
            CreatedDate = supplier.CreatedDate,
            LastModifiedDate = supplier.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetSupplierDto>, DomainError>(
            DomainSuccess<GetSupplierDto>.Created(dto,
                _localizer[nameof(ResponseMessages.SupplierCreatedSuccessfully)]));
    }
}

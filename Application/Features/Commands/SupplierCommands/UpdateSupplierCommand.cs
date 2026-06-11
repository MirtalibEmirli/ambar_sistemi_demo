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

public class UpdateSupplierCommand : IRequest<IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? TaxNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
{
    public UpdateSupplierCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxNumber).MaximumLength(50);
        RuleFor(x => x.PhoneNumber).MaximumLength(50);
        RuleFor(x => x.Email).MaximumLength(200);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class UpdateSupplierCommandHandler
    : IRequestHandler<UpdateSupplierCommand, IResult<DomainSuccess<GetSupplierDto>, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public UpdateSupplierCommandHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetSupplierDto>, DomainError>> Handle(
        UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (supplier is null)
            return Result.Failure<DomainSuccess<GetSupplierDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.SupplierNotFound)]));

        var taxNumber = request.TaxNumber?.Trim();
        if (!string.IsNullOrWhiteSpace(taxNumber))
        {
            var taxNumberTaken = await _repository.GetAll()
                .AnyAsync(x => x.TaxNumber == taxNumber && x.Id != request.Id, cancellationToken);
            if (taxNumberTaken)
                return Result.Failure<DomainSuccess<GetSupplierDto>, DomainError>(
                    DomainError.Conflict(_localizer[nameof(ResponseMessages.SupplierAlreadyExists)]));
        }

        supplier.Name = request.Name.Trim();
        supplier.TaxNumber = taxNumber;
        supplier.PhoneNumber = request.PhoneNumber?.Trim();
        supplier.Email = request.Email?.Trim();
        supplier.Address = request.Address?.Trim();
        supplier.IsActive = request.IsActive;

        _repository.Update(supplier);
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
            DomainSuccess<GetSupplierDto>.OK(dto,
                _localizer[nameof(ResponseMessages.SupplierUpdatedSuccessfully)]));
    }
}

using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.RackDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.RackCommands;

public class CreateRackCommand : IRequest<IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    public int WarehouseSectionId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class CreateRackCommandValidator : AbstractValidator<CreateRackCommand>
{
    public CreateRackCommandValidator()
    {
        RuleFor(x => x.WarehouseSectionId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class CreateRackCommandHandler
    : IRequestHandler<CreateRackCommand, IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly IRepository<WarehouseSection, int> _sectionRepository;
    private readonly ILocalizationService _localizer;

    public CreateRackCommandHandler(
        IRepository<Rack, int> repository,
        IRepository<WarehouseSection, int> sectionRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _sectionRepository = sectionRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRackDto>, DomainError>> Handle(
        CreateRackCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.RackNameRequired)]));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.RackCodeRequired)]));

        var sectionExists = await _sectionRepository.GetAll()
            .AnyAsync(s => s.Id == request.WarehouseSectionId, cancellationToken);
        if (!sectionExists)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseSectionNotFound)]));

        var code = request.Code.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(r => r.WarehouseSectionId == request.WarehouseSectionId && r.Code == code, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.RackAlreadyExists)]));

        var rack = new Rack
        {
            WarehouseSectionId = request.WarehouseSectionId,
            Name = request.Name.Trim(),
            Code = code,
            IsActive = request.IsActive
        };

        await _repository.AddAsync(rack, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetRackDto
        {
            Id = rack.Id,
            WarehouseSectionId = rack.WarehouseSectionId,
            Name = rack.Name,
            Code = rack.Code,
            IsActive = rack.IsActive,
            CreatedDate = rack.CreatedDate,
            LastModifiedDate = rack.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetRackDto>, DomainError>(
            DomainSuccess<GetRackDto>.Created(dto,
                _localizer[nameof(ResponseMessages.RackCreatedSuccessfully)]));
    }
}

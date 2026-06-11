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

public class UpdateRackCommand : IRequest<IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    public int Id { get; set; }
    public int WarehouseSectionId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class UpdateRackCommandValidator : AbstractValidator<UpdateRackCommand>
{
    public UpdateRackCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.WarehouseSectionId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class UpdateRackCommandHandler
    : IRequestHandler<UpdateRackCommand, IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly IRepository<WarehouseSection, int> _sectionRepository;
    private readonly ILocalizationService _localizer;

    public UpdateRackCommandHandler(
        IRepository<Rack, int> repository,
        IRepository<WarehouseSection, int> sectionRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _sectionRepository = sectionRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRackDto>, DomainError>> Handle(
        UpdateRackCommand request, CancellationToken cancellationToken)
    {
        var rack = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (rack is null)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RackNotFound)]));

        var sectionExists = await _sectionRepository.GetAll()
            .AnyAsync(s => s.Id == request.WarehouseSectionId, cancellationToken);
        if (!sectionExists)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseSectionNotFound)]));

        var code = request.Code.Trim();
        var codeTaken = await _repository.GetAll()
            .AnyAsync(r => r.WarehouseSectionId == request.WarehouseSectionId && r.Code == code && r.Id != request.Id, cancellationToken);
        if (codeTaken)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.RackAlreadyExists)]));

        rack.WarehouseSectionId = request.WarehouseSectionId;
        rack.Name = request.Name.Trim();
        rack.Code = code;
        rack.IsActive = request.IsActive;

        _repository.Update(rack);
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
            DomainSuccess<GetRackDto>.OK(dto,
                _localizer[nameof(ResponseMessages.RackUpdatedSuccessfully)]));
    }
}

using MediatR;
using SSC.Application.Features.Admin.Masters.DTOs;
using SSC.Application.ResultPattern;

namespace SSC.Application.Features.Admin.Masters.Queries
{
    public sealed record GetLaboratoriesQuery : IRequest<Result<IReadOnlyList<LaboratoryDto>>>;
}

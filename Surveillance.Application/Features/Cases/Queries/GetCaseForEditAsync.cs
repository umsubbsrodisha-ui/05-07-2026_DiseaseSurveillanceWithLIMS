using MediatR;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Features.Cases.Queries
{
    public class GetCaseForEditQuery : IRequest<EditCaseDto?>
    {
        public int Id { get; set; }
        // Authorization context
        public int? RequestingFacilityId { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsAnalystGroup { get; set; }
    }
}
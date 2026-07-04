using MediatR;
using Surveillance.Domain.Enums;

namespace Surveillance.Application.Features.Lab.Commands
{
    public class EnterLabResultCommand : IRequest<bool>
    {
        public Guid CaseRecordLabTestId { get; set; }

        public string ResultValue { get; set; } = string.Empty;

        public LabResultStatus ResultStatus { get; set; }

        public string? EnteredByUserId { get; set; }

        public bool IsVerified { get; set; }

        public string? VerifiedByUserId { get; set; }

        public string? Remarks { get; set; }

        public string? ReportPath { get; set; }

        public bool IsAdminUpdate { get; set; }

        // Authorization context
        public int? RequestingFacilityId { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsMB { get; set; }


    }
}
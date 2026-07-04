using System;
using System.Collections.Generic;
using System.Text;

using MediatR;
using Surveillance.Application.DTOs;

namespace Surveillance.Application.Features.Facilities.Queries
{
    public class GetCasesByFacilityQuery : IRequest<FacilityCasesDto>
    {
        public int FacilityId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        // Authorization context
        public int? RequestingFacilityId { get; set; }

        public bool IsAdmin { get; set; }

        public bool IsAnalystGroup { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS.ManageAgentDTO;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.DTOS.ManageCompanyDTO
{
    public class AllRequestDtos
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string Languages { get; set; }
        public string Status { get; set; }
        public int NumAgents { get; set; }


    }
    public class RequestByIdDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int TeamSize { get; set; }
        public string Languages { get; set; }
        public string? Department { get; set; }
        public string UrgencyLevel { get; set; }
        public DateTime? ExpectedStartDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Requirements { get; set; }
        public string JobDescription { get; set; }
        public string Code { get; set; }
        public RequestStatus Status { get; set; }

        public string? CompanyId { get; set; }

        public List<AgentDto> AssignedAgents { get; set; }
        public List<AgentDto> AvailableAgents { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.ManageAgentDTO
{
    public class AssignAgentsDto
    {
        public string CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string? Industry { get; set; }


        public List<AgentDto> AvailableAgents { get; set; }
        public List<AgentDto> AssignedAgents { get; set; }
    }

    public class AgentDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string CurrentJobTitle { get; set; }
        public int Experience { get; set; }
        public string JopStatus { get; set; }
        public string ProfilePicture { get; set; }
        public List<string> Languages { get; set; }
        public List<string>? Companies { get; set; }
    }
    public class AssignRequest
    {
        public string CompanyId { get; set; }
        public string AgentId { get; set; }
    }

}

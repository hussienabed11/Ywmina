using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.ManageAgentDTO
{
    public class AllAgentDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public string Language { get; set; }
        public string EnterView { get; set; }
        public DateTime? DateMeet { get; set; }
        public List<string>? CompanyName { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Infrastructure.DTOS.ManageCompanyDTO
{
    public class CompanyRequestDto
    {
        // للعرض
        public List<CompanyRequest> Requests { get; set; } = new();

        // للإضافة
        public CompanyRequestInputDto NewRequest { get; set; } = new();
    }

    public class CompanyRequestInputDto
    {
        public string Title { get; set; }
        public int TeamSize { get; set; }
        public List<string> Languages { get; set; }
        public string? Department { get; set; }
        public string UrgencyLevel { get; set; }
        public DateTime? ExpectedStartDate { get; set; }
        public string? Requirements { get; set; }
        public string JobDescription { get; set; }

    }

}

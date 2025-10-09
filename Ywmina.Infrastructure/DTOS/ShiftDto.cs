using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS
{
    public class ShiftDto
    {
        public string CompanyId { get; set; } = string.Empty;
        public string ShiftDate { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int RequiredCount { get; set; }
        public int AvailableCount { get; set; }
    }
}

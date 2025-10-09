using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.Entites
{
    public class Shift
    {

        public int Id { get; set; }

        public DateTime ShiftDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public int RequiredCount { get; set; }

        public int AvailableCount { get; set; }

        public string CompanyId { get; set; }
        public virtual Company Company { get; set; }
    }


}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.Enum
{
    public enum CompanyStatus
    {
        Pending = 0,   // لسه الشركة مقدمة ومستنية مراجعة
        Approved = 1,  // اتقبلت
        Rejected = 2   // اترفضت
    }
}

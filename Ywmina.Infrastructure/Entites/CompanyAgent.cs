using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.Entites
{
    public class CompanyAgent
    {
        public string CompanyId { get; set; }
        public string AgentId { get; set; }

        public virtual Company Company { get; set; }
        public virtual AgentProfile Agent { get; set; }
    }

}

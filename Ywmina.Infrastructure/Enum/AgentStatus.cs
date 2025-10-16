using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.Enum
{
    public enum AgentStatus
    {
        NewComing = 0,    
        ProfileCompleted = 1, 
        InterviewPending = 2, 
        InterviewDone = 3,   
        Active = 4,          
        Rejected = 5       
    }
    public enum AgentJopStatus
    {      
        Active = 1,
        Training = 2
    }
}

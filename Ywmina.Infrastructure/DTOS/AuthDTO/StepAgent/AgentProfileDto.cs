using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent
{
    public class AgentProfileDto
    {
        public PersonalInfoDto PersonalInfo { get; set; }
        public ProfessionalInfoDto ProfessionalInfo { get; set; }
        public AdditionalInfoDto AdditionalInfo { get; set; }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS.AuthDTO.StepAgent;

namespace Ywmina.Infrastructure.DTOS
{
    public class ProfileProgress
    {
        public bool Step1Completed { get; set; }
        public bool Step2Completed { get; set; }
        public bool Step3Completed { get; set; }

        public PersonalInfoDto? Step1Data { get; set; }
        public ProfessionalInfoDto? Step2Data { get; set; }
        public AdditionalInfoDto? Step3Data { get; set; }
    }
}

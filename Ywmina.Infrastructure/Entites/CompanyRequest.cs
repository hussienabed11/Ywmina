using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Infrastructure.Entites
{
    public class CompanyRequest : Base<int>
    {
        public string Title {  get; set; }
        public int TeamSize {  get; set; }
        public string Languages {  get; set; }
        public string? Department {  get; set; }
        public string UrgencyLevel {  get; set; }
        public DateTime? ExpectedStartDate {  get; set; }
        public DateTime CreatedAt {  get; set; } = DateTime.Now;
        public string? Requirements {  get; set; }
        public string JobDescription {  get; set; }
        public string Code {  get; set; }
        public RequestStatus Status { get; set; }= RequestStatus.Pending;

        public string? CompanyId { get; set; }
        public virtual Company? Company { get; set; }

       
    }
}

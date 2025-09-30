using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.DTOS
{
    public class AllContactUsDTo
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
        public string Status { get; set; }

        public string PersonType { get; set; } // Company or Agent

        public string Message { get; set; }
        public DateTime Date { get; set; }
    }
}

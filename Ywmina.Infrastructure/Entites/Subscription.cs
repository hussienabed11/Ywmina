using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Infrastructure.Entites
{
    public class Subscription : Base<int>
    {
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    }
}

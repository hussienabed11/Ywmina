using System.ComponentModel.DataAnnotations;

namespace Ywmina.Infrastructure.Entites
{
    public class Base<T> 
    {
        [Key]
        public T Id { get; set; }
      
    }
}

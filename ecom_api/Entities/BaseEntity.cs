using System.ComponentModel.DataAnnotations;

namespace ecom_api.Entities
{
    public class BaseEntity 
    {
        [Key]
        public long Id { get; set; }
    }
}

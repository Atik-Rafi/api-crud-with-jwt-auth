using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace jwt_crud_api.Models
{
    public class Products
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public DateOnly AvailableFrom { get; set; }
        public virtual ICollection<Details> Details { get; set; }
        public Products()
        {
            Details = new List<Details>();
        }
    }
}

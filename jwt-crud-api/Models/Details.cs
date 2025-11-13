using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace jwt_crud_api.Models
{
    public class Details
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public required string DetailsName { get; set; }
        [ForeignKey(nameof(Products.Id))]
        [JsonIgnore]
        public int ProductId { get; set; }
    }
}

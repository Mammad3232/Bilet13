using System.ComponentModel.DataAnnotations;

namespace Bilet13.Models
{
    public class Products:BaseEntity
    {
        [Required]
        public string ImageURL { get; set; }
        [Required,MaxLength(30,ErrorMessage ="Ad qisa yaz")]
        public string Name { get; set; }
       
        [Required, MaxLength(30, ErrorMessage = "Ad qisa yaz")]
        public string Title { get; set; }
    }
}

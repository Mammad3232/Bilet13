using System.ComponentModel.DataAnnotations;

namespace Bilet13.Areas.AdminPanel.ViewModels
{
    public class CreateVM
    {
       
        public string? ImageURL { get; set; }
        [Required, MaxLength(30, ErrorMessage = "Ad qisa yaz")]
        public string Name { get; set; }

        [Required, MaxLength(30, ErrorMessage = "Ad qisa yaz")]
        public string Title { get; set; }
     
        public IFormFile imageFile { get; set; }

    }
}

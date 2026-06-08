using System.ComponentModel.DataAnnotations;

namespace Bilet2.ViewModels
{
    public class UpdateVM
    {

        public string? Image { get; set; }


        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Name { get; set; }


        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Description { get; set; }

        public IFormFile? Photo {  get; set; }

    }
}

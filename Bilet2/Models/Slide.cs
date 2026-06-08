using System.ComponentModel.DataAnnotations;
using Bilet2.Models.BaseEntity;

namespace Bilet2.Models
{
    public class Slide:Base
    {
       
        public string Image { get; set; }


        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Name { get; set; }


        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Description { get; set; }


    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;


namespace PusaWeb.Models
{
    public class Pusa
    {
        [Key]
        public int CatId { get; set; }

        [Required]
        [StringLength(50)]
        public string CatName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string BreedName { get; set; } = string.Empty;


        [StringLength(100)]
        public string Origin { get; set; } = string.Empty;

        [StringLength(100)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string LifeSpan { get; set; } = string.Empty;

        [StringLength(100)]
        public string Temperement { get; set; } = string.Empty;

        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty; // Path ng saved file

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

       
    }
}

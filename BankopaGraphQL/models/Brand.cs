using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankopaGraphQL.models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        [Required]
        [StringLength(75)]
        public string Description { get; set; }

        [ForeignKey("Subcategory")]
        public int? SubcategoryId { get; set; }

        public virtual Subcategory Subcategory { get; set; }

    }
}

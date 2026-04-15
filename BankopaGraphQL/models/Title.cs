using System.ComponentModel.DataAnnotations;

namespace BankopaGraphQL.models
{
    public class Title
    {
        [Key]
        public int TitleID { get; set; }

        [Required]
        [StringLength(50)]
        public string TitleName { get; set; }

        [StringLength(40)]
        public string myGuid { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

    }
}

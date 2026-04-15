using System.ComponentModel.DataAnnotations;

namespace BankopaGraphQL.models
{
    public class Account
    {
        [Key]
        public int AccountID { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountName { get; set; }

        [Required]
        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(40)]
        public string myGuid { get; set; }

        [Required]
        public int AccountTypeID { get; set; }

        [Required]
        [StringLength(75)]
        public DateTime LastUpdated { get; set; }

    }
}

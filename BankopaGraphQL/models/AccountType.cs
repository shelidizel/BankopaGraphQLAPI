using System.ComponentModel.DataAnnotations;

namespace BankopaGraphQL.models
{
    public class AccountType
    {
        [Key]
        public int AccountTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountTypeName { get; set; }

        [StringLength(40)]
        public string myGuid { get; set; }

        [Required]
        public DateTime LastUpdated { get; set; }

    }
}

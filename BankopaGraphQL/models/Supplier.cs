using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankopaGraphQL.models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(6)]
        public string Code { get; set; } = "";
        public bool InActive { get; set; } = false;

        [Required]
        [MaxLength(75)]
        public string Name { get; set; } = "";


        [Remote("IsEmailExists", "Supplier", AdditionalFields = "Id", ErrorMessage = "Email Id Already Exists")]
        [Required]
        [MaxLength(75)]
        [DataType(DataType.EmailAddress, ErrorMessage = "E-Mail is not Valid")]
        public string Email { get; set; } = "";

        [MaxLength(75)]
        public string Address { get; set; } = "";

        [MaxLength(75)]
        public string PhoneNo { get; set; } = "";

        [Required]
        [ForeignKey("Account")]
        public int AccountId { get; set; }
        public virtual Account Account { get; private set; }

    }
}

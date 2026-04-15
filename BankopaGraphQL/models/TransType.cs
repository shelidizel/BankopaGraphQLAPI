using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankopaGraphQL.models
{
    public class TransType
    {
        [Key]
        public int TransTypeID { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Trans Type")]
        public string TransTypeName { get; set; }

        [Required]
        [StringLength(255)]
        [DisplayName("Description")]
        public string Description { get; set; }

        [StringLength(25)]
        public string Abbr { get; set; }

        [Required]
        [ForeignKey("DrCrID")]
        [DisplayName("Dr Cr")]
        public int DrCrID { get; set; }
        public virtual DrCr DrCr { get; private set; }

        //[Remote("IsEmailExists", "TransType", AdditionalFields = "TransTypeID", ErrorMessage = "Email already exists")]
        //[Required]
        //[MaxLength(50)]
        //[DataType(DataType.EmailAddress, ErrorMessage = "Email is not valid")]
        //[DisplayName("Email")]
        //public string Email { get; set; } = "";

        //[Remote("IsEmailExists", "TransType", AdditionalFields = "TransTypeID", ErrorMessage = "Email already exists")]
        //[Required]
        //[MaxLength(50)]
        //[DataType(DataType.Url, ErrorMessage = "Website is not valid")]
        //[DisplayName("Website")]
        //public string Website { get; set; } = "";

        //[StringLength(255)]
        //[DisplayName("PO Box")]
        //public string POBox { get; set; }

        //[StringLength(255)]
        //[DisplayName("Postal Code")]
        //public string PostalCode { get; set; }

        //[StringLength(255)]
        //[DisplayName("Image")]
        //public string Image { get; set; }

        //[StringLength(500)]
        //[DisplayName("Attachment")]
        //public string Attachment { get; set; }

        //[DisplayName("InActive")]
        //public bool InActive { get; set; }

        [StringLength(40)]
        [DisplayName("myGuid")]
        public string myGuid { get; set; }

        [Required]
        [DisplayName("Last Updated")]
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime LastUpdated { get; set; }
        //public DateTime LastUpdated { get; set; } = DateTime.MinValue;

    }
}

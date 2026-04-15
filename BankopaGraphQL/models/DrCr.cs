using System.ComponentModel.DataAnnotations;

namespace BankopaGraphQL.models
{
        public class DrCr
        {
            [Key]
            public int DrCrID { get; set; }

            [Required]
            [StringLength(50)]
            public string DrCrName { get; set; }

            [StringLength(40)]
            public string myGuid { get; set; }

            [Required]
            public DateTime LastUpdated { get; set; }

        }
    }

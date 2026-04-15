using System.ComponentModel.DataAnnotations;

namespace BankopaGraphQL.models
{
    public class Ilem
    {
        [Key]
        public int IlemID { get; set; }

        [MaxLength(255)]
        public string IlemName { get; set; } = "";

    }

}

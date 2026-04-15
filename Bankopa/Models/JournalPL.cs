namespace Bankopa.Models
{
    public class JournalPL
    {
        [Key]
        public int JournalPLID { get; set; }

        [Required]
        [ForeignKey("PoHeader")]
        public int PoId { get; set; }
        public virtual Journal PoHeader { get; private set; }

        [Required]
        [ForeignKey("Ilem")]
        public int IlemID { get; set; }
        public virtual Ilem Ilem { get; private set; }

        [Range(1, 10, ErrorMessage = "Select Range")]
        public int Rating { get; set; }
        [StringLength(50)]
        public string UnitName { get; set; }
        public string Rate { get; set; }
        public string FoB { get; set; }
        public double PrcInBaseCur { get; set; }
        public bool IsDeleted { get; set; }
        public string Quantity { get; set; }
        public string Total { get; set; }
        public string Description { get; set; }

        [NotMapped]
        public bool IsHIdden { get; set; }

    }
}

namespace Bankopa
{

    [Table("Journal")]
    public partial class JournalReportQ
    {
        public int Id { get; set; }
        public string PoNumber { get; set; }
        public DateTime PoDate { get; set; }
        public int SupplierId { get; set; }
        public string Code { get; set; }
        public string SupplierName { get; set; }
        public string EmailId { get; set; }
        public string Address { get; set; }
        public string PhoneNo { get; set; }
        public int BaseCurrencyId { get; set; }
        public string BaseCurrency { get; set; }
        public int TransCurrencyID { get; set; }
        public string TransCurrency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal DiscountPercent { get; set; }
        public string QuotationNo { get; set; }
        public DateTime QuotationDate { get; set; }
        public string PaymentTerms { get; set; }
        public string Remarks { get; set; }
        public string PhotoUrl { get; set; }
        public int? TransTypeID { get; set; }
        public string TransTypeName { get; set; }
    }
}

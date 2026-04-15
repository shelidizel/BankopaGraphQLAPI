using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IJournal
    {
        public string GetErrors();
        PaginatedList<Journal> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5);
        Journal GetRow(int id); // read particular item
        bool Create(Journal journal);
        bool Edit(Journal journal);
        bool Delete(Journal journal);
        public bool IsPoNumberExists(string poNumber);
        public bool IsPoNumberExists(string poNumber, int Id);
        public bool IsQuotationNoExists(string quoNumber);
        public bool IsQuotationNoExists(string quoNumber, int Id);
        public string GetNewPONumber();
    }
}

using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface ITransType
    {
        PaginatedList<TransType> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        TransType GetRow(int transtypeid);

        bool Create(TransType transtype);

        bool Edit(TransType transtype);

        bool Delete(TransType transtype);

        public bool IsRowExists(string transtypename);
        public bool IsRowExists(string transtypename, int transtypeid);

        public string GetErrors();

    }
}

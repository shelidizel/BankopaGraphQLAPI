using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IDrCr
    {
        PaginatedList<DrCr> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        DrCr GetRow(int drcrid);

        bool Create(DrCr drcr);

        bool Edit(DrCr drcr);

        bool Delete(DrCr drcr);

        public bool IsRowExists(string drcrname);
        public bool IsRowExists(string drcrname, int drcrid);

        public string GetErrors();

    }
}

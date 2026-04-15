using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface ITitle
    {
        PaginatedList<Title> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Title GetRow(int titleId); // read particular item

        Title Create(Title title);

        Title Edit(Title title);

        Title Delete(Title title);

        public bool IsRowExists(string titlename);
        public bool IsRowExists(string titlename, int titleId);

    }
}


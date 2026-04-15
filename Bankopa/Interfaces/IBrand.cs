using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IBrand
    {
        PaginatedList<Brand> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Brand GetRow(int id); // read particular item

        Brand Create(Brand unit);

        Brand Edit(Brand unit);

        Brand Delete(Brand unit);

        public bool IsRowExists(string name);
        public bool IsRowExists(string name, int Id);


    }
}



using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface ICategory
    {
        PaginatedList<Category> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Category GetRow(int id); // read particular item

        Category Create(Category unit);

        Category Edit(Category unit);

        Category Delete(Category unit);

        public bool IsRowExists(string name);
        public bool IsRowExists(string name, int Id);


    }
}


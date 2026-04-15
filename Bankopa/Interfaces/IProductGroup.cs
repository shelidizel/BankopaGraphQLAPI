using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IProductGroup
    {
        PaginatedList<ProductGroup> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        ProductGroup GetRow(int id); // read particular item

        ProductGroup Create(ProductGroup unit);

        ProductGroup Edit(ProductGroup unit);

        ProductGroup Delete(ProductGroup unit);

        public bool IsRowExists(string name);
        public bool IsRowExists(string name, int Id);
    }
}



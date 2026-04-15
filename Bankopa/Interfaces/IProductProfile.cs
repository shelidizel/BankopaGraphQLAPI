using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IProductProfile
    {
        PaginatedList<ProductProfile> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        ProductProfile GetRow(int id); // read particular item

        ProductProfile Create(ProductProfile unit);

        ProductProfile Edit(ProductProfile unit);

        ProductProfile Delete(ProductProfile unit);

        public bool IsRowExists(string name);
        public bool IsRowExists(string name, int Id);


    }
}



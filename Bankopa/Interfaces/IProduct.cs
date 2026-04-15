using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IProduct
    {
        PaginatedList<Product> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Product GetRow(string Code); // read particular item
        Product Create(Product product);
        Product Edit(Product product);
        Product Delete(Product product);

        public bool IsRowExists(string name);
        public bool IsRowExists(string name, string Code);
        public bool IsRowCodeExists(string itemCode);
        public bool IsRowCodeExists(string itemCode, string name);

    }
}


using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface ISupplier
    {
        List<Supplier> GetRowsByFilter(string SortProperty, SortOrder sortOrder, int AccountID = 0); //read all
        PaginatedList<Supplier> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Supplier GetRow(int id); // read particular item

        Supplier Create(Supplier supplier);
        Supplier Edit(Supplier supplier);
        Supplier Delete(Supplier supplier);
        public bool IsSupplierNameExists(string name);
        public bool IsSupplierNameExists(string name, int Id);

        public bool IsSupplierCodeExists(string code);
        public bool IsSupplierCodeExists(string code, int Id);

        public bool IsSupplierEmailExists(string email);
        public bool IsSupplierEmailExists(string email, int Id);
    }
}

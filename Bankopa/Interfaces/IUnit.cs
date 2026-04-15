using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IUnit
    {
        PaginatedList<Unit> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Unit GetUnit(int id); // read particular item

        Unit Create(Unit unit);

        Unit Edit(Unit unit);

        Unit Delete(Unit unit);

        public bool IsRowNameExists(string name);
        public bool IsRowNameExists(string name, int Id);


    }
}

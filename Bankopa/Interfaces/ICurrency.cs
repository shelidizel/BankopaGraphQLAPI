using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface ICurrency
    {
        PaginatedList<Currency> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Currency GetRow(int id);
        bool Create(Currency currency);
        bool Edit(Currency currency);
        bool Delete(Currency currency);
        public bool IsRowExists(string name);
        public bool IsRowExists(string name, int id);
        public bool IsCurrencyCombExists(int srcCurrencyId, int excCurrencyId);
        public string GetErrors();

    }
}

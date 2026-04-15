using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IAccountType
    {
        PaginatedList<AccountType> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        AccountType GetRow(int accountTypeId);

        bool Create(AccountType accountType);

        bool Edit(AccountType accountType);

        bool Delete(AccountType accountType);

        public bool IsRowExists(string accountTypeName);
        public bool IsRowExists(string accountTypeName, int accountTypeId);

        public string GetErrors();

    }
}

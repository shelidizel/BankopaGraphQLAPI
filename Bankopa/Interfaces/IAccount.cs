using Bankopa.Models.Helper;

namespace Bankopa.Interfaces
{
    public interface IAccount
    {
        PaginatedList<Account> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5); //read all
        Account GetRow(int accountId);

        bool Create(Account account);

        bool Edit(Account account);

        bool Delete(Account account);

        public bool IsRowExists(string accountName);
        public bool IsRowExists(string accountName, int accountId);

        public string GetErrors();

    }
}

using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class AccountRepo : IAccount
    {
        private readonly AppDBContext _context; // for connecting to ef core.
        private string _errors = "";

        public AccountRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(Account account)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(account.AccountName)) return false;
                _context.Account.Add(account);
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(Account account)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(account.AccountName, account.AccountID)) return false;

                _context.Account.Attach(account);
                _context.Entry(account).State = EntityState.Modified;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occurred, Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Delete(Account account)
        {
            try
            {
                _context.Account.Attach(account);
                _context.Entry(account).State = EntityState.Deleted;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    _errors = "Delete Failed - Sql Exception Occurred , Error Info : " + ex.InnerException.Message;
                }
                else
                {
                    _errors = "Delete Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                }

                return false;
            }
        }

        public string GetErrors()
        {
            return _errors;
        }

        private List<Account> DoSort(List<Account> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "accountname")
            {

                if (sortOrder == SortOrder.Ascending)
                {
                    rows = rows.OrderBy(n => n.AccountName).ToList();
                }
                else
                {
                    rows = rows.OrderByDescending(n => n.AccountName).ToList();
                }

            }
            else
            {

                if (sortOrder == SortOrder.Ascending)
                {
                    rows = rows.OrderBy(d => d.AccountTypeID).ToList();
                }
                else
                {
                    rows = rows.OrderByDescending(d => d.AccountTypeID).ToList();
                }

            }

            return rows;
        }

        public Account GetRow(int id)
        {
            Account row = _context.Account.Where(u => u.AccountID == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<Account> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<Account> rows;
            string errMessage = "";

            try
            {
                if (SearchText != "" && SearchText != null)
                {
                    rows = _context.Account.
                        Where(n => n.AccountName.Contains(SearchText)
                        || n.Description.Contains(SearchText))
                        .ToList();
                }
                else
                {
                    rows = _context.Account.ToList();
                }

                rows = DoSort(rows, SortProperty, sortOrder);

                PaginatedList<Account> retRows = new PaginatedList<Account>(rows, pageIndex, pageSize);

                return retRows;

            }
            catch (Exception ex)//could be some table field missing value
            {
                errMessage = errMessage + " " + ex.Message;
                return null;
            }

        }
        private string GetAccountName(int CountryId)
        {
            string countryName = _context.Account.Where(ct => ct.AccountID == CountryId).SingleOrDefault().AccountName;
            return countryName;
        }

        public bool IsRowExists(string accountName)
        {
            int ct = _context.Account.Where(n => n.AccountName.ToLower() == accountName.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " AccountName " + accountName + " Exists Already";
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsRowExists(string accountName, int accountId)
        {
            int ct = _context.Account.Where(n => n.AccountName.ToLower() == accountName.ToLower() && n.AccountID != accountId).Count();
            if (ct > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}

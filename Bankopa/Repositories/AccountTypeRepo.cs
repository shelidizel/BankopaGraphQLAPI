using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class AccountTypeRepo : IAccountType
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        private string _errors = "";

        /// <summary>
        /// AccountTypeRepo
        /// </summary>
        /// <param name="context"></param>
        public AccountTypeRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="accountType"></param>
        /// <returns></returns>
        public bool Create(AccountType accountType)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(accountType.AccountTypeName)) return false;
                _context.AccountType.Add(accountType);
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(AccountType accountType)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(accountType.AccountTypeName, accountType.AccountTypeID)) return false;

                _context.AccountType.Attach(accountType);
                _context.Entry(accountType).State = EntityState.Modified;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Detail(AccountType accountType)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(accountType.AccountTypeName, accountType.AccountTypeID)) return false;

                _context.AccountType.Attach(accountType);
                //_context.Entry(drcr).State = EntityState.Modified;
                //_context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Delete(AccountType accountType)
        {
            try
            {
                _context.AccountType.Attach(accountType);
                _context.Entry(accountType).State = EntityState.Deleted;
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

        private List<AccountType> DoSort(List<AccountType> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "drcrname")
            {

                if (sortOrder == SortOrder.Ascending)
                {
                    rows = rows.OrderBy(n => n.AccountTypeName).ToList();
                }
                else
                {
                    rows = rows.OrderByDescending(n => n.AccountTypeName).ToList();
                }

            }

            return rows;
        }

        public AccountType GetRow(int id)
        {
            AccountType row = _context.AccountType.Where(u => u.AccountTypeID == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<AccountType> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<AccountType> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.AccountType.Where(n => n.AccountTypeName.Contains(SearchText))
                    .ToList();
            }
            else
            {
                rows = _context.AccountType.ToList();
            }

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<AccountType> retRows = new PaginatedList<AccountType>(rows, pageIndex, pageSize);

            return retRows;

        }

        public bool IsRowExists(string accountTypeName)
        {
            int ct = _context.AccountType.Where(n => n.AccountTypeName.ToLower() == accountTypeName.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " AccountTypeName " + accountTypeName + " Exists Already";
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsRowExists(string accountTypeName, int accountTypeId)
        {
            int ct = _context.AccountType.Where(n => n.AccountTypeName.ToLower() == accountTypeName.ToLower() && n.AccountTypeID != accountTypeId).Count();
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

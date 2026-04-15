using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class CurrencyRepo : ICurrency
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        private string _errors = "";

        public CurrencyRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(Currency currency)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (!IsDescriptionValid(currency)) return false;
                //2. rule
                if (IsRowExists(currency.Name)) return false;
                _context.Currencies.Add(currency);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Delete(Currency currency)
        {
            try
            {
                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Deleted;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                    _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                else
                    _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(Currency currency)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (!IsDescriptionValid(currency)) return false;

                //2. rule
                if (IsRowExists(currency.Name, currency.Id)) return false;

                _context.Currencies.Attach(currency);
                _context.Entry(currency).State = EntityState.Modified;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public string GetErrors()
        {
            return _errors;
        }

        private List<Currency> DoSort(List<Currency> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "name")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.Name).ToList();
                else
                    rows = rows.OrderByDescending(n => n.Name).ToList();
            }
            else
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(d => d.Description).ToList();
                else
                    rows = rows.OrderByDescending(d => d.Description).ToList();
            }

            return rows;
        }

        public Currency GetRow(int id)
        {
            Currency row = _context.Currencies.Where(u => u.Id == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<Currency> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<Currency> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Currencies.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                rows = _context.Currencies.ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Currency> retRows = new PaginatedList<Currency>(rows, pageIndex, pageSize);

            return retRows;

        }


        //Rules List
        public bool IsCurrencyCombExists(int srcCurrencyId, int excCurrencyId)
        {
            int ct = _context.Currencies.Where(n => n.Id == srcCurrencyId && n.ExchangeCurrencyId == excCurrencyId).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsRowExists(string name)
        {
            int ct = _context.Currencies.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " Name " + name + " Exists Already";
                return true;
            }
            else
                return false;
        }

        public bool IsRowExists(string name, int id)
        {
            int ct = _context.Currencies.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        private bool IsDescriptionValid(Currency row)
        {
            if (row.Description.Length < 4 || row.Description == null)
            {
                _errors = "Description Must be atleast 4 Characters";
                return false;
            }
            return true;
        }


    }
}

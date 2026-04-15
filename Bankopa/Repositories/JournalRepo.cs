using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{

    public class JournalRepo : IJournal
    {
        private string _errors = "";

        /// <summary>
        /// GetErrors
        /// </summary>
        /// <returns></returns>
        public string GetErrors()
        {
            return _errors;
        }

        /// <summary>
        /// AppDBContext
        /// </summary>
        private readonly AppDBContext _context; // for connect to efcore.


        /// <summary>
        /// JournalRepo
        /// </summary>
        /// <param name="context"></param>
        public JournalRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="journal"></param>
        /// <returns></returns>
        public bool Create(Journal journal)
        {
            bool retVal = false;
            _errors = "";

            try
            {
                _context.Journal.Add(journal);
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occured , Error Info : " + ex.Message;
            }
            return retVal;
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="journal"></param>
        /// <returns></returns>
        public bool Delete(Journal journal)
        {
            bool retVal = false;
            _errors = "";

            try
            {
                _context.Attach(journal);
                _context.Entry(journal).State = EntityState.Deleted;
                _context.SaveChanges();
                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Delete Failed - Sql Exception Occurred , Error Info : " + ex.Message;
            }
            return retVal;
        }

        /// <summary>
        /// Edit
        /// </summary>
        /// <param name="journal"></param>
        /// <returns></returns>
        public bool Edit(Journal journal)
        {
            bool retVal = false;
            _errors = "";

            try
            {
                //List<PoDetail> poDetails = _context.PoDetails.Where(d => d. == journal.Id).ToList();
                //_context.PoDetails.RemoveRange(poDetails);
                //_context.SaveChanges();

                _context.Attach(journal);
                _context.Entry(journal).State = EntityState.Modified;
                _context.PoDetails.AddRange(journal.PoDetails);
                _context.SaveChanges();

                retVal = true;
            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occurred, Error Info : " + ex.Message;
            }
            return retVal;
        }


        /// <summary>
        /// List
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="SortProperty"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        private List<Journal> DoSort(List<Journal> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty == "PONumber")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.PoNumber).ToList();
                else
                    rows = rows.OrderByDescending(n => n.PoNumber).ToList();
            }
            else if (SortProperty.ToLower() == "quotationno")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.QuotationNo).ToList();
                else
                    rows = rows.OrderByDescending(n => n.QuotationNo).ToList();
            }
            else if (SortProperty == "QuotationDate")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.QuotationDate).ToList();
                else
                    rows = rows.OrderByDescending(n => n.QuotationDate).ToList();
            }
            else if (SortProperty.ToLower() == "supplier")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.Supplier).ToList();
                else
                    rows = rows.OrderByDescending(n => n.Supplier).ToList();
            }
            else if (SortProperty.ToLower() == "pocurrency")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.POCurrency).ToList();
                else
                    rows = rows.OrderByDescending(n => n.POCurrency).ToList();
            }
            else if (SortProperty == "BaseCurrency")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.BaseCurrency).ToList();
                else
                    rows = rows.OrderByDescending(n => n.BaseCurrency).ToList();
            }
            else
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderByDescending(d => d.Id).ToList();
                else
                    rows = rows.OrderBy(d => d.Id).ToList();
            }

            return rows;
        }


        /// <summary>
        /// PaginatedList
        /// </summary>
        /// <param name="SortProperty"></param>
        /// <param name="sortOrder"></param>
        /// <param name="SearchText"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public PaginatedList<Journal> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Journal> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Journal.Where(n => n.PoNumber.Contains(SearchText)
                || n.QuotationNo.Contains(SearchText)
                )
                    .Include(s => s.Supplier)
                    .Include(t => t.TransType)
                    .Include(p => p.POCurrency)
                    .Include(c => c.BaseCurrency)
                    .ToList();
            }
            else
                rows = _context.Journal
                   .Include(s => s.Supplier)
                   .Include(t => t.TransType)
                   .Include(p => p.POCurrency)
                   .Include(c => c.BaseCurrency)
                   .ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Journal> retRows = new PaginatedList<Journal>(rows, pageIndex, pageSize);

            return retRows;
        }


        /// <summary>
        /// Journal
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Journal GetRow(int Id)
        {
            Journal row = Queryable.Where<Journal>(_context.Journal, i => i.Id == Id)

                     .Include(d => d.PoDetails)

                     .ThenInclude(i => i.Product)
                     .ThenInclude(u => u.Units)

                     .FirstOrDefault();

            row.PoDetails.ForEach(i => i.UnitName = i.Product.Units.Name);

            row.PoDetails.ForEach(p => p.Description = p.Product.Description);

            row.PoDetails.ForEach(t => t.Total = t.Quantity * t.PrcInBaseCur);

            return row;
        }

        /// <summary>
        /// IsPoNumberExists
        /// </summary>
        /// <param name="ponumber"></param>
        /// <returns></returns>
        public bool IsPoNumberExists(string ponumber)
        {
            int ct = _context.Journal.Where(n => n.PoNumber.ToLower() == ponumber.ToLower()).Count();

            if (ct > 0)
                return true;
            else
                return false;
        }


        /// <summary>
        /// IsPoNumberExists
        /// </summary>
        /// <param name="ponumber"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool IsPoNumberExists(string ponumber, int Id = 0)
        {
            if (Id == 0)
                return IsPoNumberExists(ponumber);

            var poHeads = _context.Journal.Where(n => n.PoNumber == ponumber).Max(cd => cd.Id);

            if (poHeads == 0 || poHeads == Id)
                return false;
            else
                return true;
        }


        /// <summary>
        /// IsQuotationNoExists
        /// </summary>
        /// <param name="quotationNo"></param>
        /// <returns></returns>
        public bool IsQuotationNoExists(string quotationNo)
        {
            int ct = _context.Journal.Where(n => n.QuotationNo.ToLower() == quotationNo.ToLower()).Count();

            if (ct > 0)
                return true;
            else
                return false;
        }


        /// <summary>
        /// IsQuotationNoExists
        /// </summary>
        /// <param name="quotationNo"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool IsQuotationNoExists(string quotationNo, int Id = 0)
        {
            if (Id == 0)
                return IsQuotationNoExists(quotationNo);

            var strQuotNo = _context.Journal.Where(n => n.QuotationNo == quotationNo).Max(nm => nm.Id);

            if (strQuotNo == 0 || strQuotNo == Id)
                return false;
            else
                return true;
        }


        /// <summary>
        /// GetNewPONumber
        /// </summary>
        /// <returns></returns>
        public string GetNewPONumber()
        {
            string ponumber = "";
            var LastPoNumber = _context.Journal.Max(cd => cd.PoNumber);

            if (LastPoNumber == null)
                ponumber = "PO00001";
            else
            {
                int lastdigit = 1;
                int.TryParse(LastPoNumber.Substring(2, 4).ToString(), out lastdigit);

                ponumber = "PO" + (lastdigit + 1).ToString().PadLeft(5, '0');
            }

            return ponumber;

        }

    }

}

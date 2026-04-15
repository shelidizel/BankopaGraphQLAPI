using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class SupplierRepo : ISupplier
    {
        private readonly AppDBContext _context;

        /// <summary>
        /// SupplierRepo
        /// </summary>
        /// <param name="context"></param>
        public SupplierRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }

        /// <summary>
        /// Create Supplier given supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        public Supplier Create(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
            return supplier;
        }

        /// <summary>
        /// Edit Supplier given supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        public Supplier Edit(Supplier supplier)
        {
            _context.Suppliers.Attach(supplier);
            _context.Entry(supplier).State = EntityState.Modified;
            _context.SaveChanges();
            return supplier;
        }

        /// <summary>
        /// Delete Supplier given supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        public Supplier Delete(Supplier supplier)
        {
            _context.Suppliers.Attach(supplier);
            _context.Entry(supplier).State = EntityState.Deleted;
            _context.SaveChanges();
            return supplier;
        }

        /// <summary>
        /// Supplier
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Supplier GetRow(int id)
        {
            Supplier supplier = _context.Suppliers.Where(s => s.Id == id).FirstOrDefault();
            return supplier;
        }

        /// <summary>
        /// Sort Supplier given SupplierList, SortProperty & SortOrder
        /// </summary>
        /// <param name="suppliers"></param>
        /// <param name="SortProperty"></param>
        /// <param name="sortOrder"></param>
        /// <returns></returns>
        private List<Supplier> DoSort(List<Supplier> suppliers, string SortProperty, SortOrder sortOrder)
        {
            if (SortProperty.ToLower() == "name")
            {
                if (sortOrder == SortOrder.Ascending)
                    suppliers = suppliers.OrderBy(n => n.Name).ToList();
                else
                    suppliers = suppliers.OrderByDescending(n => n.Name).ToList();
            }
            else
            {
                if (sortOrder == SortOrder.Ascending)
                    suppliers = suppliers.OrderBy(d => d.Code).ToList();
                else
                    suppliers = suppliers.OrderByDescending(d => d.Code).ToList();
            }

            return suppliers;
        }

        /// <summary>
        /// Return Supplier PaginatedList given SortProperty, SortOrder, 
        /// Search string, PageIndex and PageSize
        /// </summary>
        /// <param name="SortProperty"></param>
        /// <param name="sortOrder"></param>
        /// <param name="SearchText"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public PaginatedList<Supplier> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<Supplier> suppliers;

            if (SearchText != "" && SearchText != null)
            {
                suppliers = _context.Suppliers.Where(n => n.Name.Contains(SearchText) || n.Code.Contains(SearchText))
                    .ToList();
            }
            else
            {
                suppliers = _context.Suppliers.ToList();
            }

            suppliers = DoSort(suppliers, SortProperty, sortOrder);

            PaginatedList<Supplier> rows = new PaginatedList<Supplier>(suppliers, pageIndex, pageSize);

            return rows;

        }

        /// <summary>
        /// Return Supplier by desired Filter, given SortProperty, SortOrder & Filter
        /// </summary>
        /// <param name="SortProperty"></param>
        /// <param name="sortOrder"></param>
        /// <param name="AccountID"></param>
        /// <returns></returns>
        public List<Supplier> GetRowsByFilter(string SortProperty, SortOrder sortOrder, int AccountID = 0)
        {

            List<Supplier> suppliers;

            if (AccountID > 0)
            {
                suppliers = _context.Suppliers.Where(n => n.AccountId == AccountID)
                    .ToList();
            }
            else
            {
                suppliers = _context.Suppliers.ToList();
            }

            suppliers = DoSort(suppliers, SortProperty, sortOrder);

            List<Supplier> rows = new List<Supplier>(suppliers);

            return rows;

        }

        /// <summary>
        /// Return Supplier Name given SupplierID
        /// </summary>
        /// <param name="SupplierId"></param>
        /// <returns></returns>
        private string GetSupplierName(int SupplierId)
        {
            string SupplierName = _context.Suppliers.Where(ct => ct.Id == SupplierId).SingleOrDefault().Name;
            return SupplierName;
        }

        /// <summary>
        /// Check if Supplier code already exists given Code
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool IsSupplierCodeExists(string code)
        {

            int ct = _context.Suppliers.
                Where(s => s.Code.ToLower() == code.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// Check if Supplier code already exists given Code & SupplierID
        /// </summary>
        /// <param name="code"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool IsSupplierCodeExists(string code, int Id)
        {
            int ct = _context.Suppliers.
                Where(s => s.Code.ToLower() == code.ToLower() && s.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// Check if Supplier email already exists given Email
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool IsSupplierEmailExists(string email)
        {
            int ct = _context.Suppliers.
                Where(s => s.Email.ToLower() == email.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// Check if Supplier Email already exists given Email & SupplierID
        /// </summary>
        /// <param name="email"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool IsSupplierEmailExists(string email, int Id)
        {
            int ct = _context.Suppliers.
                Where(s => s.Email.ToLower() == email.ToLower() && s.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Check if SupplierName already exists given SupplierName
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsSupplierNameExists(string name)
        {
            int ct = _context.Suppliers.
                Where(s => s.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;

        }

        /// <summary>
        /// Check if SupplierName already exists given SupplierName & SupplierID
        /// </summary>
        /// <param name="name"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public bool IsSupplierNameExists(string name, int Id)
        {
            int ct = _context.Suppliers.
                Where(s => s.Name.ToLower() == name.ToLower() && s.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
    }
}

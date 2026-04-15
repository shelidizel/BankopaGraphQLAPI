using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class DrCrRepo : IDrCr
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        private string _errors = "";

        public DrCrRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(DrCr drCr)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(drCr.DrCrName)) return false;
                _context.DrCr.Add(drCr);
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(DrCr drCr)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(drCr.DrCrName, drCr.DrCrID)) return false;

                _context.DrCr.Attach(drCr);
                _context.Entry(drCr).State = EntityState.Modified;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occurred , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Detail(DrCr drCr)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(drCr.DrCrName, drCr.DrCrID)) return false;

                _context.DrCr.Attach(drCr);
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

        public bool Delete(DrCr drCr)
        {
            try
            {
                _context.DrCr.Attach(drCr);
                _context.Entry(drCr).State = EntityState.Deleted;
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

        private List<DrCr> DoSort(List<DrCr> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "drcrname")
            {

                if (sortOrder == SortOrder.Ascending)
                {
                    rows = rows.OrderBy(n => n.DrCrName).ToList();
                }
                else
                {
                    rows = rows.OrderByDescending(n => n.DrCrName).ToList();
                }

            }

            return rows;
        }

        public DrCr GetRow(int id)
        {
            DrCr row = _context.DrCr.Where(u => u.DrCrID == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<DrCr> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<DrCr> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.DrCr.Where(n => n.DrCrName.Contains(SearchText)                )
                    .ToList();
            }
            else
            {
                rows = _context.DrCr.ToList();
            }

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<DrCr> retRows = new PaginatedList<DrCr>(rows, pageIndex, pageSize);

            return retRows;

        }

        public bool IsRowExists(string drCrName)
        {
            int ct = _context.DrCr.Where(n => n.DrCrName.ToLower() == drCrName.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " DrCrName " + drCrName + " Exists Already";
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsRowExists(string drCrName, int drCrId)
        {
            int ct = _context.DrCr.Where(n => n.DrCrName.ToLower() == drCrName.ToLower() && n.DrCrID != drCrId).Count();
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

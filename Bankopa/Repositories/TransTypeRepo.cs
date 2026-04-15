using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class TransTypeRepo : ITransType
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        private string _errors = "";

        public TransTypeRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(TransType transtype)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(transtype.TransTypeName)) return false;
                _context.TransType.Add(transtype);
                _context.SaveChanges();

                return true;

            } catch (Exception ex) {
                _errors = "Create Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(TransType transtype)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(transtype.TransTypeName, transtype.TransTypeID)) return false;

                _context.TransType.Attach(transtype);
                _context.Entry(transtype).State = EntityState.Modified;
                _context.SaveChanges();

                return true;

            } catch (Exception ex) {
                _errors = "Update Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Delete(TransType transtype)
        {
            try
            {
                _context.TransType.Attach(transtype);
                _context.Entry(transtype).State = EntityState.Deleted;
                _context.SaveChanges();

                return true;

            } catch (Exception ex) {

                if (ex.InnerException != null) {
                    _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                } else {
                _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.Message;
                }

                return false;
            }
        }

        public string GetErrors()
        {
            return _errors;
        }

        private List<TransType> DoSort(List<TransType> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "transtypename")
            {

                if (sortOrder == SortOrder.Ascending) { 
                    rows = rows.OrderBy(n => n.TransTypeName).ToList();
                } else { 
                    rows = rows.OrderByDescending(n => n.TransTypeName).ToList();
                }

            } else {

                if (sortOrder == SortOrder.Ascending) {
                    rows = rows.OrderBy(d => d.DrCrID).ToList();
                } else {
                    rows = rows.OrderByDescending(d => d.DrCrID).ToList();
                }

            }

            return rows;
        }

        public TransType GetRow(int id)
        {
            TransType row = _context.TransType.Where(u => u.TransTypeID == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<TransType> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<TransType> rows;
            string errMessage = "";

            try
            {
                if (SearchText != "" && SearchText != null)
                {
                    rows = _context.TransType.Where(n => n.TransTypeName.Contains(SearchText)
                    || n.Abbr.Contains(SearchText))
                        .ToList();
                }
                else
                {
                    rows = _context.TransType.ToList();
                }

                rows = DoSort(rows, SortProperty, sortOrder);

                PaginatedList<TransType> retRows = new PaginatedList<TransType>(rows, pageIndex, pageSize);

                return retRows;

            }
            catch (Exception ex)//could be some table field missing value
            {
                errMessage = errMessage + " " + ex.Message;
                return null;
            }

        }

        public bool IsRowExists(string transtypename)
        {
            int ct = _context.TransType.Where(n => n.TransTypeName.ToLower() == transtypename.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " TransTypeName " + transtypename + " Exists Already";
                return true;
            } else {
                return false;
            } 
        }

        public bool IsRowExists(string transtypename, int transtypeid)
        {
            int ct = _context.TransType.Where(n => n.TransTypeName.ToLower() == transtypename.ToLower() && n.TransTypeID != transtypeid).Count();
            if (ct > 0) { 
                return true;
            } else { 
                return false;
            }
        }

    }
}

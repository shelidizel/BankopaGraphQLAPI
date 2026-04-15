using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class TitleRepo : ITitle
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        private string _errors = "";

        public TitleRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public bool Create(Title title)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(title.TitleName)) return false;
                _context.Title.Add(title);
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Create Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Edit(Title title)
        {
            try
            {
                //check the entity against rules list.
                //1. rule 
                if (IsRowExists(title.TitleName, title.TitleID)) return false;

                _context.Title.Attach(title);
                _context.Entry(title).State = EntityState.Modified;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {
                _errors = "Update Failed - Sql Exception Occured , Error Info : " + ex.Message;
                return false;
            }
        }

        public bool Delete(Title title)
        {
            try
            {
                _context.Title.Attach(title);
                _context.Entry(title).State = EntityState.Deleted;
                _context.SaveChanges();

                return true;

            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.InnerException.Message;
                }
                else
                {
                    _errors = "Delete Failed - Sql Exception Occured , Error Info : " + ex.Message;
                }

                return false;
            }
        }

        public string GetErrors()
        {
            return _errors;
        }

        private List<Title> DoSort(List<Title> rows, string SortProperty, SortOrder sortOrder)
        {

            if (SortProperty.ToLower() == "titlename")
            {

                if (sortOrder == SortOrder.Ascending)
                {
                    rows = rows.OrderBy(n => n.TitleName).ToList();
                }
                else
                {
                    rows = rows.OrderByDescending(n => n.TitleName).ToList();
                }

            }
            return rows;
        }

        public Title GetRow(int id)
        {
            Title row = _context.Title.Where(u => u.TitleID == id).FirstOrDefault();
            return row;
        }

        public PaginatedList<Title> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {

            List<Title> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Title.Where(n => n.TitleName.Contains(SearchText))
                    .ToList();
            }
            else
            {
                rows = _context.Title.ToList();
            }

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Title> retRows = new PaginatedList<Title>(rows, pageIndex, pageSize);

            return retRows;

        }

        public bool IsRowExists(string titlename)
        {
            int ct = _context.Title.Where(n => n.TitleName.ToLower() == titlename.ToLower()).Count();
            if (ct > 0)
            {
                _errors = " TitleName " + titlename + " Exists Already";
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsRowExists(string titlename, int titleid)
        {
            int ct = _context.Title.Where(n => n.TitleName.ToLower() == titlename.ToLower() && n.TitleID != titleid).Count();
            if (ct > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        Title ITitle.Create(Title title)
        {
            throw new NotImplementedException();
        }

        Title ITitle.Edit(Title title)
        {
            throw new NotImplementedException();
        }

        Title ITitle.Delete(Title title)
        {
            throw new NotImplementedException();
        }
    }
}

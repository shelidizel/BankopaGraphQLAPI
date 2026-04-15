using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class CategoryRepo : ICategory
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        public CategoryRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public Category Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return category;
        }

        public Category Delete(Category category)
        {
            _context.Categories.Attach(category);
            _context.Entry(category).State = EntityState.Deleted;
            _context.SaveChanges();
            return category;
        }

        public Category Edit(Category category)
        {
            _context.Categories.Attach(category);
            _context.Entry(category).State = EntityState.Modified;
            _context.SaveChanges();
            return category;
        }


        private List<Category> DoSort(List<Category> rows, string SortProperty, SortOrder sortOrder)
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

        public PaginatedList<Category> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Category> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Categories.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                rows = _context.Categories.ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Category> retRows = new PaginatedList<Category>(rows, pageIndex, pageSize);

            return retRows;
        }

        public Category GetRow(int id)
        {
            Category row = _context.Categories.Where(u => u.Id == id).FirstOrDefault();
            return row;
        }
        public bool IsRowExists(string name)
        {
            int ct = _context.Categories.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsRowExists(string name, int Id)
        {
            int ct = _context.Categories.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

    }
}

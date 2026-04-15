using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class BrandRepo : IBrand
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        public BrandRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public Brand Create(Brand Brand)
        {
            _context.Brands.Add(Brand);
            _context.SaveChanges();
            return Brand;
        }

        public Brand Delete(Brand Brand)
        {
            _context.Brands.Attach(Brand);
            _context.Entry(Brand).State = EntityState.Deleted;
            _context.SaveChanges();
            return Brand;
        }

        public Brand Edit(Brand Brand)
        {
            _context.Brands.Attach(Brand);
            _context.Entry(Brand).State = EntityState.Modified;
            _context.SaveChanges();
            return Brand;
        }


        private List<Brand> DoSort(List<Brand> rows, string SortProperty, SortOrder sortOrder)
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

        public PaginatedList<Brand> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Brand> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Brands.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                rows = _context.Brands.ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Brand> retRows = new PaginatedList<Brand>(rows, pageIndex, pageSize);

            return retRows;
        }

        public Brand GetRow(int id)
        {
            Brand row = _context.Brands.Where(u => u.Id == id).FirstOrDefault();
            return row;
        }
        public bool IsRowExists(string name)
        {
            int ct = _context.Brands.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsRowExists(string name, int Id)
        {
            int ct = _context.Brands.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

    }
}

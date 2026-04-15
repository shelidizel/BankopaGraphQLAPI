using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class ProductGroupRepo : IProductGroup
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        public ProductGroupRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public ProductGroup Create(ProductGroup ProductGroup)
        {
            _context.ProductGroups.Add(ProductGroup);
            _context.SaveChanges();
            return ProductGroup;
        }

        public ProductGroup Delete(ProductGroup ProductGroup)
        {
            _context.ProductGroups.Attach(ProductGroup);
            _context.Entry(ProductGroup).State = EntityState.Deleted;
            _context.SaveChanges();
            return ProductGroup;
        }

        public ProductGroup Edit(ProductGroup ProductGroup)
        {
            _context.ProductGroups.Attach(ProductGroup);
            _context.Entry(ProductGroup).State = EntityState.Modified;
            _context.SaveChanges();
            return ProductGroup;
        }


        private List<ProductGroup> DoSort(List<ProductGroup> rows, string SortProperty, SortOrder sortOrder)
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

        public PaginatedList<ProductGroup> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<ProductGroup> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.ProductGroups.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                rows = _context.ProductGroups.ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<ProductGroup> retRows = new PaginatedList<ProductGroup>(rows, pageIndex, pageSize);

            return retRows;
        }

        public ProductGroup GetRow(int id)
        {
            ProductGroup row = _context.ProductGroups.Where(u => u.Id == id).FirstOrDefault();
            return row;
        }
        public bool IsRowExists(string name)
        {
            int ct = _context.ProductGroups.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsRowExists(string name, int Id)
        {
            int ct = _context.ProductGroups.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

    }
}

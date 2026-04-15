using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class ProductProfileRepo : IProductProfile
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        public ProductProfileRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public ProductProfile Create(ProductProfile ProductProfile)
        {
            _context.ProductProfiles.Add(ProductProfile);
            _context.SaveChanges();
            return ProductProfile;
        }

        public ProductProfile Delete(ProductProfile ProductProfile)
        {
            _context.ProductProfiles.Attach(ProductProfile);
            _context.Entry(ProductProfile).State = EntityState.Deleted;
            _context.SaveChanges();
            return ProductProfile;
        }

        public ProductProfile Edit(ProductProfile ProductProfile)
        {
            _context.ProductProfiles.Attach(ProductProfile);
            _context.Entry(ProductProfile).State = EntityState.Modified;
            _context.SaveChanges();
            return ProductProfile;
        }


        private List<ProductProfile> DoSort(List<ProductProfile> rows, string SortProperty, SortOrder sortOrder)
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

        public PaginatedList<ProductProfile> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<ProductProfile> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.ProductProfiles.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .ToList();
            }
            else
                rows = _context.ProductProfiles.ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<ProductProfile> retRows = new PaginatedList<ProductProfile>(rows, pageIndex, pageSize);

            return retRows;
        }

        public ProductProfile GetRow(int id)
        {
            ProductProfile row = _context.ProductProfiles.Where(u => u.Id == id).FirstOrDefault();
            return row;
        }
        public bool IsRowExists(string name)
        {
            int ct = _context.ProductProfiles.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

        public bool IsRowExists(string name, int Id)
        {
            int ct = _context.ProductProfiles.Where(n => n.Name.ToLower() == name.ToLower() && n.Id != Id).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }

    }
}

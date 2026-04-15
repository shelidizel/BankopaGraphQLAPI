using Bankopa.Models.Helper;

namespace Bankopa.Repositories
{
    public class ProductRepo : IProduct
    {
        private readonly AppDBContext _context; // for connecting to efcore.
        public ProductRepo(AppDBContext context) // will be passed by dependency injection.
        {
            _context = context;
        }
        public Product Create(Product Product)
        {
            _context.Products.Add(Product);
            _context.SaveChanges();
            return Product;
        }

        public Product Delete(Product Product)
        {
            Product = pGetRow(Product.Code);
            _context.Products.Attach(Product);
            _context.Entry(Product).State = EntityState.Deleted;
            _context.SaveChanges();
            return Product;
        }

        public Product Edit(Product Product)
        {
            _context.Products.Attach(Product);
            _context.Entry(Product).State = EntityState.Modified;
            _context.SaveChanges();
            return Product;
        }

        private List<Product> DoSort(List<Product> rows, string SortProperty, SortOrder sortOrder)
        {
            if (SortProperty.ToLower() == "name")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.Name).ToList();
                else
                    rows = rows.OrderByDescending(n => n.Name).ToList();
            }
            else if (SortProperty.ToLower() == "code")
            {
                if (sortOrder == SortOrder.Ascending)
                    rows = rows.OrderBy(n => n.Code).ToList();
                else
                    rows = rows.OrderByDescending(n => n.Code).ToList();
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

        public PaginatedList<Product> GetRows(string SortProperty, SortOrder sortOrder, string SearchText = "", int pageIndex = 1, int pageSize = 5)
        {
            List<Product> rows;

            if (SearchText != "" && SearchText != null)
            {
                rows = _context.Products.Where(n => n.Name.Contains(SearchText) || n.Description.Contains(SearchText))
                    .Include(u => u.Units)
                    .ToList();
            }
            else

                rows = _context.Products.Include(u => u.Units).ToList();

            rows = DoSort(rows, SortProperty, sortOrder);

            PaginatedList<Product> retRows = new PaginatedList<Product>(rows, pageIndex, pageSize);

            return retRows;
        }

        public Product GetRow(string Code)
        {
            Product row = _context.Products.Where(u => u.Code == Code)
                .Include(u => u.Units)
                .FirstOrDefault();

            row.BreifPhotoName = GetBriefPhotoName(row.PhotoUrl);

            return row;
        }


        private string GetBriefPhotoName(string fileName)
        {
            if (fileName == null)
                return "";

            string[] words = fileName.Split('_');
            return words[words.Length - 1];
        }



        public Product pGetRow(string Code)
        {
            Product row = _context.Products.Where(u => u.Code == Code)
                .FirstOrDefault();
            return row;
        }
        public bool IsRowExists(string name)
        {
            int ct = _context.Products.Where(n => n.Name.ToLower() == name.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
        public bool IsRowExists(string name, string Code)
        {
            if (Code == "")
                return IsRowExists(name);
            var strCode = _context.Products.Where(n => n.Name == name).Max(cd => cd.Code);
            if (strCode == null || strCode == Code)
                return false;
            else
                return true;
        }
        public bool IsRowCodeExists(string rowCode)
        {
            int ct = _context.Products.Where(n => n.Code.ToLower() == rowCode.ToLower()).Count();
            if (ct > 0)
                return true;
            else
                return false;
        }
        public bool IsRowCodeExists(string rowCode, string name)
        {
            if (name == "")
                return IsRowCodeExists(rowCode);
            var strName = _context.Products.Where(n => n.Code == rowCode).Max(nm => nm.Name);
            if (strName == null || strName == name)
                return false;
            else
                return IsRowExists(name);
        }
    }
}

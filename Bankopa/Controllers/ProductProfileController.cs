using Bankopa.Interfaces;
using Bankopa.Models.Helper;

namespace Bankopa.Controllers
{
    [Authorize]
    public class ProductProfileController : Controller
    {

        private readonly IProductProfile _Repo;
        public ProductProfileController(IProductProfile repo) // here the repository will be passed by the dependency injection.
        {
            _Repo = repo;
        }


        public IActionResult Index(string sortExpression = "", string SearchText = "", int pg = 1, int pageSize = 5)
        {
            SortModel sortModel = new SortModel();
            sortModel.AddColumn("name");
            sortModel.AddColumn("description");
            sortModel.ApplySort(sortExpression);
            ViewData["sortModel"] = sortModel;

            ViewBag.SearchText = SearchText;

            PaginatedList<ProductProfile> rows = _Repo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);


            var pager = new PagerModel(rows.TotalRecords, pg, pageSize);
            pager.SortExpression = sortExpression;
            ViewBag.Pager = pager;


            TempData["CurrentPage"] = pg;


            return View(rows);
        }


        public IActionResult Create()
        {
            ProductProfile row = new ProductProfile();
            return View(row);
        }

        [HttpPost]
        public IActionResult Create(ProductProfile row)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                if (row.Description.Length < 4 || row.Description == null)
                    errMessage = "Description Must be atleast 4 Characters";

                if (_Repo.IsRowExists(row.Name) == true)
                    errMessage = errMessage + " " + " Name " + row.Name + " Exists Already";

                if (errMessage == "")
                {
                    row = _Repo.Create(row);
                    bolret = true;
                }
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }
            if (bolret == false)
            {
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            }
            else
            {
                TempData["SuccessMessage"] = "" + row.Name + " Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Details(int id) //Read
        {
            ProductProfile row = _Repo.GetRow(id);
            return View(row);
        }


        public IActionResult Edit(int id)
        {
            ProductProfile row = _Repo.GetRow(id);
            TempData.Keep();
            return View(row);
        }

        [HttpPost]
        public IActionResult Edit(ProductProfile row)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                if (row.Description.Length < 4 || row.Description == null)
                    errMessage = "Description Must be atleast 4 Characters";

                if (_Repo.IsRowExists(row.Name, row.Id) == true)
                    errMessage = errMessage + row.Name + " Already Exists";

                if (errMessage == "")
                {
                    row = _Repo.Edit(row);
                    TempData["SuccessMessage"] = row.Name + ", Saved Successfully";
                    bolret = true;
                }
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }



            int currentPage = 1;
            if (TempData["CurrentPage"] != null)
                currentPage = (int)TempData["CurrentPage"];


            if (bolret == false)
            {
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            }
            else
                return RedirectToAction(nameof(Index), new { pg = currentPage });
        }

        public IActionResult Delete(int id)
        {
            ProductProfile row = _Repo.GetRow(id);
            TempData.Keep();
            return View(row);
        }


        [HttpPost]
        public IActionResult Delete(ProductProfile row)
        {
            try
            {
                row = _Repo.Delete(row);
            }
            catch (Exception ex)
            {
                string errMessage = ex.Message;
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);

            }

            int currentPage = 1;
            if (TempData["CurrentPage"] != null)
                currentPage = (int)TempData["CurrentPage"];

            TempData["SuccessMessage"] = row.Name + " Deleted Successfully";
            return RedirectToAction(nameof(Index), new { pg = currentPage });


        }


    }
}


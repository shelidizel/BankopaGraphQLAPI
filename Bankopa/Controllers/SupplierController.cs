using Bankopa.Interfaces;
using Bankopa.Models.Helper;

namespace Bankopa.Controllers
{
    [Authorize]
    public class SupplierController : Controller
    {

        private readonly ISupplier _repo;
        /// <summary>
        /// Pass the Repo by Dependency Injection
        /// </summary>
        /// <param name="repo"></param>
        public SupplierController(ISupplier repo) // here the repository will be passed by the dependency injection.
        {
            _repo = repo;
        }

        /// <summary>
        /// Check if Email already exists given Email and SupplierID
        /// </summary>
        /// <param name="Email"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        [AcceptVerbs("Get", "Post")]
        public JsonResult IsEmailExists(string Email, int Id = 0)
        {
            bool isexists = _repo.IsSupplierEmailExists(Email, Id);

            if (isexists)
                return Json(data: false);
            else
                return Json(data: true);
        }

        /// <summary>
        /// Return Supplier object for the Index View given SortExpression, SearchText & PageSize
        /// </summary>
        /// <param name="sortExpression"></param>
        /// <param name="SearchText"></param>
        /// <param name="pg"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public IActionResult Index(string sortExpression = "", string SearchText = "", int pg = 1, int pageSize = 5)
        {
            SortModel sortModel = new SortModel();
            sortModel.AddColumn("name");
            sortModel.AddColumn("code");
            sortModel.ApplySort(sortExpression);
            ViewData["sortModel"] = sortModel;

            ViewBag.SearchText = SearchText;
            PaginatedList<Supplier> suppliers = _repo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);

            var pager = new PagerModel(suppliers.TotalRecords, pg, pageSize);
            pager.SortExpression = sortExpression;
            ViewBag.Pager = pager;


            TempData["CurrentPage"] = pg;
            return View(suppliers);
        }

        /// <summary>
        /// Return Supplier object for Create View
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            Supplier supplier = new Supplier();
            return View(supplier);
        }

        /// <summary>
        /// Create new Supplier given the fill Supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Create(Supplier supplier)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                if (_repo.IsSupplierCodeExists(supplier.Code) == true)
                    errMessage = errMessage + " " + " Supplier Code " + supplier.Code + " already exists";

                if (_repo.IsSupplierNameExists(supplier.Name) == true)
                    errMessage = errMessage + " " + " Supplier Name " + supplier.Name + " already exists";

                if (_repo.IsSupplierEmailExists(supplier.Email) == true)
                    errMessage = errMessage + " " + " Supplier Email " + supplier.Email + " already exists";

                if (errMessage == "")
                {
                    supplier = _repo.Create(supplier);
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
                return View(supplier);
            }
            else
            {
                TempData["SuccessMessage"] = "Supplier " + supplier.Name + " created successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Return Supplier object for Detail View given SupplierID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Details(int id) //Read
        {
            Supplier supplier = _repo.GetRow(id);
            return View(supplier);
        }

        /// <summary>
        /// Return Supplier object for Edit View
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Edit(int id)
        {
            Supplier supplier = _repo.GetRow(id);
            TempData.Keep();
            return View(supplier);
        }

        /// <summary>
        /// Update Supplier record given Supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Edit(Supplier supplier)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                if (_repo.IsSupplierCodeExists(supplier.Code, supplier.Id) == true)
                    errMessage = errMessage + " " + " Supplier Code " + supplier.Code + " already exists";

                if (_repo.IsSupplierNameExists(supplier.Name, supplier.Id) == true)
                    errMessage = errMessage + " " + " Supplier Name " + supplier.Name + " already exists";

                if (_repo.IsSupplierEmailExists(supplier.Email, supplier.Id) == true)
                    errMessage = errMessage + " " + " Supplier Email " + supplier.Email + " already exists";
                if (errMessage == "")
                {
                    supplier = _repo.Edit(supplier);
                    TempData["SuccessMessage"] = supplier.Name + ", Supplier saved successfully";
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
                return View(supplier);
            }
            else
                return RedirectToAction(nameof(Index), new { pg = currentPage });
        }

        /// <summary>
        /// Stage the Supplier to be deleted in the Delete View given the SupplierID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Delete(int id)
        {
            Supplier supplier = _repo.GetRow(id);
            TempData.Keep();
            return View(supplier);
        }

        /// <summary>
        /// Delete Supplier given the Supplier object
        /// </summary>
        /// <param name="supplier"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Delete(Supplier supplier)
        {
            try
            {
                supplier = _repo.Delete(supplier);
            }
            catch (Exception ex)
            {
                string errMessage = ex.Message;
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(supplier);
            }

            int currentPage = 1;
            if (TempData["CurrentPage"] != null)
                currentPage = (int)TempData["CurrentPage"];

            TempData["SuccessMessage"] = "Supplier " + supplier.Name + " deleted successfully";
            return RedirectToAction(nameof(Index), new { pg = currentPage });

        }

    }
}

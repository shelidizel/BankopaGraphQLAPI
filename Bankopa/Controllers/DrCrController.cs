using Bankopa.Models.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bankopa.Controllers
{
    public class DrCrController : Controller
    {
        private readonly IDrCr _Repo;

        public DrCrController(IDrCr repo) // here the repository will be passed by the dependency injection.
        {
            _Repo = repo;
        }

        // GET: DrCrController
        public IActionResult Index(string sortExpression = "", string SearchText = "", int pg = 1, int pageSize = 5)
        {
            SortModel sortModel = new SortModel();
            sortModel.AddColumn("drcrname");
            sortModel.AddColumn("myguid");
            sortModel.AddColumn("lastupdated");
            sortModel.ApplySort(sortExpression);
            ViewData["sortModel"] = sortModel;

            ViewBag.SearchText = SearchText;

            PaginatedList<DrCr> rows = _Repo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);

            var pager = new PagerModel(rows.TotalRecords, pg, pageSize);
            pager.SortExpression = sortExpression;
            this.ViewBag.Pager = pager;

            TempData["CurrentPage"] = pg;
            return View(rows);
        }


        // GET: DrCrController
        //public ActionResult Index()
        //{
        //    return View();
        //}

        // GET: DrCrController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DrCrController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DrCrController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DrCrController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DrCrController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DrCrController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DrCrController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

using Bankopa.Interfaces;
using Bankopa.Models.Helper;
using Bankopa.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Bankopa.Controllers
{
    [Authorize]
    public class TransTypeController : Controller
    {
        private readonly ITransType _TransTypeRepo;
        private readonly IDrCr _DrCrRepo;

        /// <summary>
        /// TransTypeController
        /// </summary>
        /// <param name="TransTypeRepo"></param>
        /// <param name="drCrRepo"></param>
        public TransTypeController(
            ITransType TransTypeRepo, 
            IDrCr drCrRepo) // here the repo will be passed by the dependency injection.
        {
            _TransTypeRepo = TransTypeRepo;
            _DrCrRepo = drCrRepo;
        }

        /// <summary>
        /// GET: TransTypeController
        /// </summary>
        /// <param name="sortExpression"></param>
        /// <param name="SearchText"></param>
        /// <param name="pg"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public IActionResult Index(string sortExpression = "", string SearchText = "", int pg = 1, int pageSize = 5)
        {
            SortModel sortModel = new SortModel();
            sortModel.AddColumn("transtypename");
            sortModel.AddColumn("description");
            sortModel.AddColumn("abbr");
            sortModel.AddColumn("drcrid");
            sortModel.AddColumn("email");
            sortModel.AddColumn("website");
            sortModel.AddColumn("pobox");
            sortModel.AddColumn("postalcode");
            sortModel.AddColumn("image");
            sortModel.AddColumn("attachment");
            sortModel.AddColumn("inactive");
            sortModel.AddColumn("myguid");
            sortModel.AddColumn("lastupdated");
            sortModel.ApplySort(sortExpression);
            ViewData["sortModel"] = sortModel;

            ViewBag.SearchText = SearchText;

            PaginatedList<TransType> rows = _TransTypeRepo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);

            if (rows == null)
            {//could be some table field missing value

                return View(null);

            } else { 

                var pager = new PagerModel(rows.TotalRecords, pg, pageSize);
                pager.SortExpression = sortExpression;
                this.ViewBag.Pager = pager;

                //Foreign Key Fields
                ViewBag.DrCrList = GetDrCrList();
                TempData["CurrentPage"] = pg;
                return View(rows);

            }
        }

        /// <summary>
        /// GET: TransTypeController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            TransType row = new TransType();

            //Foreign Key Fields
            ViewBag.DrCrList = GetDrCrList();

            return View(row);
        }

        /// <summary>
        /// POST: TransTypeController/Create
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TransType row)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                bolret = _TransTypeRepo.Create(row);
            } catch (Exception ex) {
                errMessage = errMessage + " " + ex.Message;
            }

            if (!bolret)
            {
                errMessage = errMessage + " " + _TransTypeRepo.GetErrors();

                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            } else {
                TempData["SuccessMessage"] = "" + row.TransTypeName + " Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// GET: TransTypeController/Details/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Details(int id) //Read
        {
            TransType row = _TransTypeRepo.GetRow(id);
            //ViewBag.TransTypeID = GetTransTypeList();
            ViewBag.DrCrList = GetDrCrList();
            return View(row);
        }

        /// <summary>
        /// POST: TransTypeController/Edit/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult AddEdit(int id)
        {
            TransType row;
            if (id == 0)
            {
                row = new TransType();

                //Foreign Key Fields
                ViewBag.DrCrList = GetDrCrList();
            }
            else
            {
                row = _TransTypeRepo.GetRow(id);

                //Foreign Key Fields
                ViewBag.DrCrList = GetDrCrList();
                TempData.Keep();
            }
            return View(row);
        }

        /// <summary>
        /// POST: TransTypeController/Edit/row
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddEdit(TransType row)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                bolret = _TransTypeRepo.Edit(row);
            }
            catch (Exception ex)
            {
                errMessage = errMessage + " " + ex.Message;
            }

            int currentPage = 1;
            if (TempData["CurrentPage"] != null)
            {
                currentPage = (int)TempData["CurrentPage"];
            }

            if (bolret == false)
            {

                errMessage = errMessage + " " + _TransTypeRepo.GetErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);

            }
            else
            {
                return RedirectToAction(nameof(Index), new { pg = currentPage });
            }
        }

        /// <summary>
        /// GET: TransTypeController/Edit/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Edit(int id)
        {
            TransType row = _TransTypeRepo.GetRow(id);
            //ViewBag.TransTypeID = GetTransTypeList();
            ViewBag.DrCrList = GetDrCrList();
            TempData.Keep();
            return View(row);
        }

        /// <summary>
        /// POST: TransTypeController/Edit/5
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TransType row)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                bolret = _TransTypeRepo.Edit(row);
            } catch (Exception ex) {
                errMessage = errMessage + " " + ex.Message;
            }

            int currentPage = 1;
            if (TempData["CurrentPage"] != null) { 
                currentPage = (int)TempData["CurrentPage"];
            }

            if (bolret == false)
            {

                errMessage = errMessage + " " + _TransTypeRepo.GetErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);

            } else {
                return RedirectToAction(nameof(Index), new { pg = currentPage });
            }
        }

        /// <summary>
        /// GET: TransTypeController/Delete/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Delete(int id)
        {
            TransType row = _TransTypeRepo.GetRow(id);
            //ViewBag.TransTypeID = GetTransTypeList();
            TempData.Keep();
            return View(row);
        }

        /// <summary>
        /// POST: TransTypeController/Delete/5
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(TransType row)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                bolret = _TransTypeRepo.Delete(row);
            } catch (Exception ex) {
                errMessage = ex.Message;
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            }

            int currentPage = 1;
            if (TempData["CurrentPage"] != null)
                currentPage = (int)TempData["CurrentPage"];


            if (bolret == false)
            {
                errMessage = errMessage + " " + _TransTypeRepo.GetErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            } else {
                TempData["SuccessMessage"] = row.TransTypeName + " Deleted Successfully";
                return RedirectToAction(nameof(Index), new { pg = currentPage });
            }
        }

        //private List<SelectListItem> GetTransTypeList()
        //{
        //    var lstRows = new List<SelectListItem>();

        //    PaginatedList<TransType> rows = _Repo.GetRows("TransTypeName", SortOrder.Ascending, "", 1, 1000);
        //    lstRows = rows.Select(ut => new SelectListItem()
        //    {
        //        Value = ut.TransTypeID.ToString(),
        //        Text = ut.TransTypeName
        //    }).ToList();

        //    var defRow = new SelectListItem()
        //    {
        //        Value = "",
        //        Text = "- Select Trans Type -"
        //    };

        //    lstRows.Insert(0, defRow);

        //    return lstRows;
        //}

        /// <summary>
        /// GetDrCrs List
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> GetDrCrList()
        {
            var DrCrList = new List<SelectListItem>();

            PaginatedList<DrCr> drCrs = _DrCrRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

            DrCrList = drCrs.Select(sp => new SelectListItem()
            {
                Value = sp.DrCrID.ToString(),
                Text = sp.DrCrName
            }).ToList();

            var defRow = new SelectListItem()
            {
                Value = "",
                Text = "- Select DrCr -"
            };

            DrCrList.Insert(0, defRow);

            return DrCrList;
        }

        /// <summary>
        /// GET: TransTypeController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Grid()
        {
            TransType row = new TransType();

            //Foreign Key Fields
            ViewBag.DrCrList = GetDrCrList();

            return View(row);
        }

        /// <summary>
        /// GET: TransTypeController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Dashboard()
        {
            TransType row = new TransType();

            //Foreign Key Fields
            ViewBag.DrCrList = GetDrCrList();

            return View(row);
        }

    }
}

using Bankopa.Models.Helper;
using System.Net.Http;
using System.Threading.Tasks;
namespace Bankopa.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IAccount _AccountRepo;
        private readonly IAccountType _AccountTypeRepo;

        /// <summary>
        /// AccountController
        /// </summary>
        /// <param name="AccountRepo"></param>
        /// <param name="AccountTypeRepo"></param>
        public AccountController(
            IAccount AccountRepo,
            IAccountType AccountTypeRepo,
            IHttpClientFactory httpClientFactory) // here the repo will be passed by the dependency injection.
        {
            _AccountRepo = AccountRepo;
            _AccountTypeRepo = AccountTypeRepo;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// GET: AccountController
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

            PaginatedList<Account> rows = _AccountRepo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);

            if (rows == null)
            {//could be some table field missing value

                return View(null);

            }
            else
            {

                var pager = new PagerModel(rows.TotalRecords, pg, pageSize);
                pager.SortExpression = sortExpression;
                this.ViewBag.Pager = pager;

                //Foreign Key Fields
                ViewBag.AccountTypeList = GetAccountTypeList();
                TempData["CurrentPage"] = pg;
                return View(rows);

            }
        }

        /// <summary>
        /// GET: AccountController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            Account row = new Account();

            //Foreign Key Fields
            ViewBag.AccountTypeList = GetAccountTypeList();

            return View(row);
        }

        /// <summary>
        /// POST: AccountController/Create
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Account account)
        {
            //bool bolret = false;
            //string errMessage = "";
            //try
            //{
            //    bolret = _AccountRepo.Create(row);
            //}
            //catch (Exception ex)
            //{
            //    errMessage = errMessage + " " + ex.Message;
            //}

            //if (!bolret)
            //{
            //    errMessage = errMessage + " " + _AccountRepo.GetErrors();

            //    TempData["ErrorMessage"] = errMessage;
            //    ModelState.AddModelError("", errMessage);
            //    return View(row);
            //}
            //else
            //{
            //    TempData["SuccessMessage"] = "" + row.AccountName + " Created Successfully";
            //    return RedirectToAction(nameof(Index));
            //}

            var client = _httpClientFactory.CreateClient();

            var jsonContent = System.Text.Json.JsonSerializer.Serialize(account);

            HttpContent content = new StringContent(
                jsonContent,
                System.Text.Encoding.UTF8,
                "application/json"
                );

            var response = await client.PostAsync("https://localhost:7146/api/account", content);

            try
            {

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {

                    ModelState.AddModelError(string.Empty, "API request failed with status code: " + response.StatusCode);
                    return View(account);
                }
            }
            catch (Exception ex)
            {

                ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);
                return View(account);
            }
        }

        /// <summary>
        /// GET: AccountController/Details/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Details(int id) //Read
        {
            Account row = _AccountRepo.GetRow(id);
            //ViewBag.AccountID = GetAccountList();
            ViewBag.AccountTypeList = GetAccountTypeList();
            return View(row);
        }

        /// <summary>
        /// POST: AccountController/Edit/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult AddEdit(int id)
        {
            Account row;
            if (id == 0)
            {
                row = new Account();

                //Foreign Key Fields
                ViewBag.AccountTypeList = GetAccountTypeList();
            }
            else
            {
                row = _AccountRepo.GetRow(id);

                //Foreign Key Fields
                ViewBag.AccountTypeList = GetAccountTypeList();
                TempData.Keep();
            }
            return View(row);
        }

        /// <summary>
        /// POST: AccountController/Edit/row
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddEdit(Account row)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                bolret = _AccountRepo.Edit(row);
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

                errMessage = errMessage + " " + _AccountRepo.GetErrors();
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
        /// GET: AccountController/Edit/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Edit(int id)
        {
            Account row = _AccountRepo.GetRow(id);
            //ViewBag.AccountID = GetAccountList();
            ViewBag.AccountTypeList = GetAccountTypeList();
            TempData.Keep();
            return View(row);
        }

        /// <summary>
        /// POST: AccountController/Edit/5
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Account row)
        {
            bool bolret = false;
            string errMessage = "";

            try
            {
                bolret = _AccountRepo.Edit(row);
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

                errMessage = errMessage + " " + _AccountRepo.GetErrors();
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
        /// GET: AccountController/Delete/5
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Delete(int id)
        {
            Account row = _AccountRepo.GetRow(id);
            //ViewBag.AccountID = GetAccountList();
            TempData.Keep();
            return View(row);
        }

        /// <summary>
        /// POST: AccountController/Delete/5
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Account row)
        {
            bool bolret = false;
            string errMessage = "";
            try
            {
                bolret = _AccountRepo.Delete(row);
            }
            catch (Exception ex)
            {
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
                errMessage = errMessage + " " + _AccountRepo.GetErrors();
                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            }
            else
            {
                TempData["SuccessMessage"] = row.AccountName + " Deleted Successfully";
                return RedirectToAction(nameof(Index), new { pg = currentPage });
            }
        }

        /// <summary>
        /// GetAccountTypes List
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> GetAccountTypeList()
        {
            var AccountTypeList = new List<SelectListItem>();

            PaginatedList<AccountType> accountTypes = _AccountTypeRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

            AccountTypeList = accountTypes.Select(sp => new SelectListItem()
            {
                Value = sp.AccountTypeID.ToString(),
                Text = sp.AccountTypeName
            }).ToList();

            var defRow = new SelectListItem()
            {
                Value = "",
                Text = "- Select AccountType -"
            };

            AccountTypeList.Insert(0, defRow);

            return AccountTypeList;
        }

        /// <summary>
        /// GET: AccountController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Grid()
        {
            Account row = new Account();

            //Foreign Key Fields
            ViewBag.AccountTypeList = GetAccountTypeList();

            return View(row);
        }

        /// <summary>
        /// GET: AccountController/Create
        /// </summary>
        /// <returns></returns>
        public IActionResult Dashboard()
        {
            Account row = new Account();

            //Foreign Key Fields
            ViewBag.AccountTypeList = GetAccountTypeList();

            return View(row);
        }

    }
}

using Bankopa.Interfaces;
using Bankopa.Models.Helper;

namespace Bankopa.Controllers;

[Authorize]
public class CurrencyController : Controller
{
    private readonly ICurrency _Repo;
    public CurrencyController(ICurrency repo) // here the repository will be passed by the dependency injection.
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

        PaginatedList<Currency> rows = _Repo.GetRows(sortModel.SortedProperty, sortModel.SortedOrder, SearchText, pg, pageSize);


        var pager = new PagerModel(rows.TotalRecords, pg, pageSize);
        pager.SortExpression = sortExpression;
        ViewBag.Pager = pager;


        TempData["CurrentPage"] = pg;
        return View(rows);
    }

    public IActionResult Create()
    {
        Currency row = new Currency();
        ViewBag.ExchangeCurrencyId = GetCurrencyList();

        return View(row);
    }

    [HttpPost]
    public IActionResult Create(Currency row)
    {
        bool bolret = false;
        string errMessage = "";
        try
        {
            bolret = _Repo.Create(row);
        }
        catch (Exception ex)
        {
            errMessage = errMessage + " " + ex.Message;
        }


        if (bolret == false)
        {
            errMessage = errMessage + " " + _Repo.GetErrors();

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
        Currency row = _Repo.GetRow(id);
        ViewBag.ExchangeCurrencyId = GetCurrencyList();
        return View(row);
    }

    public IActionResult Edit(int id)
    {
        Currency row = _Repo.GetRow(id);
        ViewBag.ExchangeCurrencyId = GetCurrencyList();
        TempData.Keep();
        return View(row);
    }

    [HttpPost]
    public IActionResult Edit(Currency row)
    {
        bool bolret = false;
        string errMessage = "";

        try
        {
            bolret = _Repo.Edit(row);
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
            errMessage = errMessage + " " + _Repo.GetErrors();
            TempData["ErrorMessage"] = errMessage;
            ModelState.AddModelError("", errMessage);
            return View(row);
        }
        else
            return RedirectToAction(nameof(Index), new { pg = currentPage });
    }

    public IActionResult Delete(int id)
    {
        Currency row = _Repo.GetRow(id);
        ViewBag.ExchangeCurrencyId = GetCurrencyList();
        TempData.Keep();
        return View(row);
    }

    [HttpPost]
    public IActionResult Delete(Currency row)
    {
        bool bolret = false;
        string errMessage = "";
        try
        {
            bolret = _Repo.Delete(row);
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
            errMessage = errMessage + " " + _Repo.GetErrors();
            TempData["ErrorMessage"] = errMessage;
            ModelState.AddModelError("", errMessage);
            return View(row);
        }
        else
        {
            TempData["SuccessMessage"] = row.Name + " Deleted Successfully";
            return RedirectToAction(nameof(Index), new { pg = currentPage });
        }
    }
    private List<SelectListItem> GetCurrencyList()
    {
        var lstRows = new List<SelectListItem>();

        PaginatedList<Currency> rows = _Repo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);
        lstRows = rows.Select(ut => new SelectListItem()
        {
            Value = ut.Id.ToString(),
            Text = ut.Name
        }).ToList();

        var defRow = new SelectListItem()
        {
            Value = "",
            Text = "----Select Exchange Currency ----"
        };

        lstRows.Insert(0, defRow);

        return lstRows;
    }

}



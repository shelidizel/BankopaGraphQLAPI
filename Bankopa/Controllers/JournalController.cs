using Bankopa.GraphQLService;
using Bankopa.Helpers;
using Bankopa.Interfaces;
using Bankopa.Models.Helper;
using Bankopa.Repositories;
using Elfie.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json;
using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;

namespace Bankopa.Controllers
{

    /// <summary>
    /// PurchaseOrder Controller
    /// </summary>
    [Authorize]
    public class JournalController : Controller
    {

        private readonly IHttpClientFactory _httpClient;
        private readonly IJournal _PORepo;
        private readonly IAccount _AccountRepo;
        private readonly ISupplier _SupplierRepo;
        private readonly ICurrency _CurrencyRepo;
        private readonly ITransType _TransTypeRepo;
        private readonly IProduct _ProductRepo;
        private readonly GraphQlService _graphQlService;

        /// <summary>
        /// PurchaseOrder Controller
        /// </summary>
        /// <param name="poRepo"></param>
        /// <param name="productRepo"></param>
        /// <param name="accountRepo"></param>
        /// <param name="supplierRepo"></param>
        /// <param name="currencyRepo"></param>
        /// <param name="transTypeRepo"></param>
        public JournalController(
            IJournal poRepo,
            IProduct productRepo,
            IAccount accountRepo,
            ISupplier supplierRepo,
            ICurrency currencyRepo,
            ITransType transTypeRepo,
            IHttpClientFactory httpClient,
            GraphQlService graphQlService

            )
        {
            _PORepo = poRepo;
            _ProductRepo = productRepo;
            _AccountRepo = accountRepo;
            _SupplierRepo = supplierRepo;
            _CurrencyRepo = currencyRepo;
            _TransTypeRepo = transTypeRepo;
            _httpClient = httpClient;
            _graphQlService = graphQlService;
        }

        /// <summary>
        /// IActionResult Index (List)
        /// </summary>
        /// <param name="sortExpression"></param>
        /// <param name="SearchText"></param>
        /// <param name="pg"></param>
        /// <param name="pageSize"></param>
        /// <returns>View(rows)</returns>
        public async Task<ActionResult> Index()
        {
            try
            {
                var response = await _graphQlService.getJournals();
                return View(response);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error getting journals");
            }

            return View();

        }

        /// <summary>
        /// IActionResult Create
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> CreateAsync()
        {
            Journal row = new Journal();

            row.PoDetails.Add(new PoDetail() { Id = 1 });
            row.PoNumber = _PORepo.GetNewPONumber();


            ViewBag.ProductList = null;
            ViewBag.SupplierList = null;
            ViewBag.CurrencyList = null;
            ViewBag.AccountList = null;
            ViewBag.TransTypeList = null;


            var products = await _graphQlService.getProducts();

            if (products.Any())
            {
                ViewBag.ProductList = BuildSelectList(
                            products,
                            p => p.Code,
                            p => p.Name
                            );
            }

            var suppliers = await _graphQlService.getSuppliers();

            if (suppliers.Any())
            {
                ViewBag.SupplierList = BuildSelectList(
                             suppliers,
                            p => p.Id,
                            p => p.Name
                              );
            }

            var transTypes = await _graphQlService.getTransTypes();

            if (transTypes.Any())
            {
                ViewBag.TransTypeList = BuildSelectList(
                             transTypes,
                            p => p.TransTypeID,
                            p => p.TransTypeName
                              );
            }

            var currencies = await _graphQlService.getCurrencies();

            if (currencies.Any())
            {
                ViewBag.CurrencyList = BuildSelectList(
                             currencies,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var accounts = await _graphQlService.getAccounts();
            Debug.WriteLine("=============");
            Debug.WriteLine(accounts.Count());
            Debug.WriteLine(accounts[0].AccountName);

            if (accounts.Any())
            {
                ViewBag.AccountList = BuildSelectList(
                           accounts,
                            a => a.AccountID,
                            a => a.AccountName
                            );
            }
            return View(row);
        }

        /// <summary>
        /// IActionResult Create
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Create(Journal journal)
        {

            //var client = _httpClient.CreateClient();
            
            //var data = System.Text.Json.JsonSerializer.Serialize(journal);

            //HttpContent content = new StringContent(
            //    data,
            //    System.Text.Encoding.UTF8,
            //    "application/json" // Crucial: sets the Content-Type header
            // );

            Debug.WriteLine("=========");
            //Debug.WriteLine(data);

            

           

            try
            {

                var response = await _graphQlService.addJournal(journal);

               

                    return RedirectToAction(nameof(Index));
               
            }
            catch (Exception ex)
            {

                ModelState.AddModelError(string.Empty, "An error occurred: " + ex.Message);
                Debug.WriteLine(ex.Source);
                Debug.WriteLine("++++");
                return View(journal);
            }
        }

        /// <summary>
        /// IActionResult Details by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Details(int id)
        {

            ViewBag.ProductList = null;
            ViewBag.SupplierList = null;
            ViewBag.CurrencyList = null;
            ViewBag.AccountList = null;


            var products = await _graphQlService.getProducts();

            if (products.Any())
            {
                ViewBag.ProductList = BuildSelectList(
                            products,
                            p => p.Code,
                            p => p.Name
                            );
            }

            var suppliers = await _graphQlService.getSuppliers();

            if (suppliers.Any())
            {
                ViewBag.SupplierList = BuildSelectList(
                             suppliers,
                            p => p.Id,
                            p => p.Name
                              );
            }

            var currencies = await _graphQlService.getCurrencies();

            if (currencies.Any())
            {
                ViewBag.CurrencyList = BuildSelectList(
                             currencies,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var accounts = await _graphQlService.getAccounts();

            if (accounts.Any())
            {
                ViewBag.AcountList = BuildSelectList(
                           accounts,
                            p => p.AccountID,
                            p => p.AccountName
                            );
            }

            Journal journal = await _graphQlService.GetJournalById(id);

            Debug.WriteLine("=========");
            Debug.WriteLine(journal.QuotationNo);

            return View(journal);

        }


        /// <summary>
        /// GetAccounts List
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<Account>>> GetAccounts()
        {

            var client = _httpClient.CreateClient();

            try
            {

                var response = await client.GetAsync("https://localhost:7053/account");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Account>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Account> accounts = apiResponse.Data;

                        if (accounts != null)
                        {
                            return Ok(accounts);
                        }
                    }
                }
                else
                {
                    return NotFound("No suppliers were found or deserialization failed.");
                }

            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the supplier service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing supplier data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }

        /// <summary>
        /// GetAccounts List
        /// </summary>
        /// <param name="AccountID"></param>
        /// <returns></returns>
        private List<SelectListItem> GetSupplierList(int AccountID = 0)
        {
            var SupplierList = new List<SelectListItem>();

            List<Supplier> suppliers = _SupplierRepo.GetRowsByFilter("Name", SortOrder.Ascending, AccountID);

            SupplierList = suppliers.Select(sp => new SelectListItem()
            {
                Value = sp.Id.ToString(),
                Text = sp.Name + ' ' + sp.Address + ' ' + sp.Code
            }).ToList();

            var selRow = new SelectListItem()
            {
                Value = "",
                Text = "- Select Supplier -"
            };

            SupplierList.Insert(0, selRow);

            return SupplierList;
        }


        /// <summary>
        /// GetSuppliersByFilter
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetSuppliersByFilter(int accountId)
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/supplier?accountId=" + accountId);

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Supplier>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Supplier> suppliers = apiResponse.Data;

                        if (suppliers != null)
                        {
                            return Json(suppliers);
                        }
                    }
                }
                else
                {
                    return Json(null);
                }
            }
            catch (Exception e) {
                return Json(null);
            }
            return Json(null);
        }



        /// <summary>
        /// GetAccounts List
        /// </summary>
        /// <returns></returns>
        //private List<SelectListItem> GetSuppliers()
        //{
        //    var SupplierList = new List<SelectListItem>();

        //    PaginatedList<Supplier> suppliers = _SupplierRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

        //        SupplierList = suppliers.Select(sp => new SelectListItem()
        //        {
        //            Value = sp.Id.ToString(),
        //            Text = sp.Name + ' ' + sp.Address + ' ' + sp.Code 
        //        }).ToList();

        //    var selRow = new SelectListItem()
        //    {
        //        Value = "",
        //        Text = "- Select Supplier -"
        //    };

        //    SupplierList.Insert(0, selRow);

        //    return SupplierList;
        //}



        /// <summary>
        /// GetSuppliers
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<Supplier>>> GetSuppliers()
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/supplier");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Supplier>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Supplier> suppliers = apiResponse.Data;

                        if (suppliers != null)
                        {
                            return Ok(suppliers);
                        }
                    }
                }
                else
                {
                    return NotFound("No suppliers were found or deserialization failed.");
                }

            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the supplier service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing supplier data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }



        /// <summary>
        /// GetAccounts List
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> GetSuppliersOld(int accountId = 0)
        {
            var SupplierList = new List<SelectListItem>();

            PaginatedList<Supplier> suppliers = _SupplierRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

            if (accountId == 0)
            {
                var rows = (from supplier in suppliers
                            where supplier.AccountId == accountId
                            select supplier).ToList();

                IEnumerable<SelectListItem> list = (from txt in rows
                                                    where txt.AccountId == accountId
                                                    select new SelectListItem()
                                                    {
                                                       Text = txt.Name,
                                                       Value = txt.Id.ToString(),
                                                    });
                SupplierList = list.ToList();

            }
            else
            {
                SupplierList = suppliers.Select(sp => new SelectListItem()
                {
                    Value = sp.Id.ToString(),
                    Text = sp.Name + ' ' + sp.Address + ' ' + sp.Code
                }).ToList();

            }

            var selRow = new SelectListItem()
            {
                Value = "",
                Text = "- Select Supplier -"
            };

            SupplierList.Insert(0, selRow);

            return SupplierList;
        }


        /// <summary>
        /// GetTransTypes
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<TransType>>> GetTransTypes()
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/transtype");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<TransType>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<TransType> transTypes = apiResponse.Data;

                        if (transTypes != null)
                        {
                            return Ok(transTypes);
                        }
                    }
                }
                else
                {
                    return NotFound("No transaction types were found or deserialization failed.");
                }


            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the transaction type service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing transaction type data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }



        /// <summary>
        /// GetCurrencies
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<Currency>>> GetCurrencies()
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/currency");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Currency>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Currency> currencies = apiResponse.Data;

                        if (currencies != null)
                        {
                            return Ok(currencies);
                        }
                    }
                }
                else
                {
                    return NotFound("No currencies were found or deserialization failed.");
                }


            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the currency service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing currencies data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }




        /// <summary>
        /// GetPoCurrencies List
        /// </summary>
        /// <returns>CurrencyList</returns>
        private List<SelectListItem> GetPoCurrencies()
        {
            var CurrencyList = new List<SelectListItem>();

            PaginatedList<Currency> currencies = _CurrencyRepo.GetRows("Name", SortOrder.Ascending, "AED", 1, 1000);

            CurrencyList = currencies.Select(sp => new SelectListItem()
            {
                Value = sp.Id.ToString(),
                Text = sp.Name
            }).ToList();

            return CurrencyList;
        }



        /// <summary>
        /// GetBaseCurrencies
        /// </summary>
        /// <returns>CurrencyList</returns>
        private List<SelectListItem> GetBaseCurrencies()
        {
            var CurrencyList = new List<SelectListItem>();

            PaginatedList<Currency> currencies = _CurrencyRepo.GetRows("Name", SortOrder.Ascending, "", 1,  1000);

            CurrencyList = currencies.Select(sp => new SelectListItem()
            {
                Value = sp.Id.ToString(),
                Text = sp.Name
            }).ToList();

            return CurrencyList;
        }



        /// <summary>
        /// GetExchangeRate
        /// </summary>
        /// <returns></returns>
        private List<SelectListItem> GetExchangeRate()
        {
            var CurrencyList = new List<SelectListItem>();

            PaginatedList<Currency> currencies = _CurrencyRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

            CurrencyList = currencies.Select(sp => new SelectListItem()
            {
                Value = sp.Id.ToString(),
                Text = sp.ExchangeRate.ToString()
            }).ToList();

            return CurrencyList;
        }



        /// <summary>
        /// GetProducts
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<Product>>> GetProducts()
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/product");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Product>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Product> products = apiResponse.Data;

                        if (products != null)
                        {
                            return Ok(products);
                        }
                    }
                }
                else
                {
                    return NotFound("No products were found or deserialization failed.");
                }


            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the products service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing products data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }



        /// <summary>
        /// GetUnitNames
        /// </summary>
        /// <returns></returns>
        private async Task<ActionResult<List<Unit>>> GetUnitNames()
        {

            var client = _httpClient.CreateClient();

            try
            {
                var response = await client.GetAsync("https://localhost:7053/unit");


                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();

                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse<List<Unit>>>(content);

                    if (apiResponse != null && apiResponse.Success)
                    {
                        // 3. Return the List<Supplier> from the Data property
                        List<Unit> units = apiResponse.Data;

                        if (units != null)
                        {
                            return Ok(units);
                        }
                    }
                }
                else
                {
                    return NotFound("No units were found or deserialization failed.");
                }


            }

            catch (HttpRequestException ex)
            {
                return StatusCode(503, "Could not connect to the units service.");
            }
            catch (JsonException ex)
            {
                return StatusCode(500, "Error processing products data.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An unexpected error occurred.");
            }

            return StatusCode(500, "An unexpected error occurred.");
        }




        ///// <summary>
        ///// GetRowDetail
        ///// </summary>
        ///// <returns>ProductList</returns>
        //private List<SelectListItem> GetRowDetail()
        //{
        //    var ProductList = new List<SelectListItem>();

        //    PaginatedList<Product> products = _ProductRepo.GetRows("Name", SortOrder.Ascending, "", 1, 1000);

        //    ProductList = products.Select(sp => new SelectListItem()
        //    {
        //        Value = sp.UnitId.ToString(),
        //        Text = sp.Name
        //    }).ToList();

        //    return ProductList;
        //}



        /// <summary>
        /// BuildSelectList
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="valueSelector"></param>
        /// <param name="textSelector"></param>
        /// <returns></returns>
        private static List<SelectListItem> BuildSelectList<T>(List<T> list, Func<T, object> valueSelector, Func<T, string> textSelector)
        {
            if (list == null)
            {
                return new List<SelectListItem>();
            }


            var listSelectList = list.Select(item => new SelectListItem()
            {

                Value = valueSelector(item)?.ToString() ?? "",


                Text = textSelector(item) ?? ""
            }).ToList();


            var defItem = new SelectListItem()
            {
                Value = "",
                Text = "------- Select ------"
            };

            listSelectList.Insert(0, defItem);

            return listSelectList;
        }



        /// <summary>
        /// Edit by ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>View(row)</returns>
        public async Task<IActionResult> Edit(int id)
        {
            Journal item = null;

            try
            {
                var journal = await _graphQlService.GetJournalById(id);

                item = journal;
            }
            catch (Exception ex)
            {

                return RedirectToAction("Index");
            }

            ViewBag.ProductList = null;
            ViewBag.SupplierList = null;
            ViewBag.CurrencyList = null;
            ViewBag.AccountList = null;
            ViewBag.UnitList = null;
            ViewBag.TransTypeList = null;

            var products = await _graphQlService.getProducts();

            if (products.Any())
            {
                ViewBag.ProductList = BuildSelectList(
                            products,
                            p => p.Code,
                            p => p.Name
                            );
            }

            var suppliers = await _graphQlService.getSuppliers();

            if (suppliers.Any())
            {
                ViewBag.SupplierList = BuildSelectList(
                             suppliers,
                            p => p.Id,
                            p => p.Name
                              );
            }

            var currencies = await _graphQlService.getCurrencies();

            if (currencies.Any())
            {
                ViewBag.CurrencyList = BuildSelectList(
                             currencies,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var accounts = await _graphQlService.getAccounts();

            if (accounts.Any())
            {
                ViewBag.AccountList = BuildSelectList(
                           accounts,
                            p => p.AccountID,
                            p => p.AccountName
                            );
            }

            var units = await _graphQlService.getUnits();

            if (units.Any())
            {
                ViewBag.UnitList = BuildSelectList(
                           units,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var transTypes = await _graphQlService.getTransTypes();

            if (transTypes.Any())
            {
                ViewBag.TransTypeList = BuildSelectList(
                           transTypes,
                            p => p.TransTypeID,
                            p => p.TransTypeName
                            );
            }


            //ViewBag.ExchangeRate = GetExchangeRate(); //does not use api




            //DateTime parsedDate = DateTime.ParseExact(row.PoDate.ToString(),
            //                                          "dd/MM/yyyy HH:mm:ss",
            //                                          CultureInfo.InvariantCulture);

            //DateTime dt = Convert.ToDateTime(row.PoDate.ToString("yyyy-MM-dd"));

            //DateTime dateTime;
            //DateTime.TryParseExact(row.PoDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            //                             DateTimeStyles.None, out dateTime);
            //row.PoDate = dateTime;

            return View(item);
        }


        /// <summary>
        /// Edit by row
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Edit(Journal row)
        {
            row.PoDetails.RemoveAll(a => a.Quantity == 0);

            bool result = false;
            string errMessage = "";
            try
            {
                var response = await _graphQlService.updateJournal(row);
                result = true;
            }
            catch (Exception ex)
            {

                errMessage = errMessage + " " + ex.Message;
            }

            if (result == false)
            {
                errMessage = errMessage + " " + _PORepo.GetErrors();

                TempData["ErrorMessage"] = errMessage;
                ModelState.AddModelError("", errMessage);
                return View(row);
            }
            else
            {
                TempData["SuccessMessage"] = "" + row.PoNumber + " Modified Successfully";
                return RedirectToAction(nameof(Index));
            }
        }


        /// <summary>
        /// Select PO Row to delete
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(int id)
        {
            Journal item = null;

            try
            {
                var journal = await _graphQlService.GetJournalById(id);

                item = journal;
            }
            catch (Exception ex)
            {

                return RedirectToAction("Index");
            }

            ViewBag.ProductList = null;
            ViewBag.SupplierList = null;
            ViewBag.CurrencyList = null;
            ViewBag.AccountList = null;
            ViewBag.UnitList = null;
            ViewBag.TransTypeList = null;

            var products = await _graphQlService.getProducts();

            if (products.Any())
            {
                ViewBag.ProductList = BuildSelectList(
                            products,
                            p => p.Code,
                            p => p.Name
                            );
            }

            var suppliers = await _graphQlService.getSuppliers();

            if (suppliers.Any())
            {
                ViewBag.SupplierList = BuildSelectList(
                             suppliers,
                            p => p.Id,
                            p => p.Name
                              );
            }

            var currencies = await _graphQlService.getCurrencies();

            if (currencies.Any())
            {
                ViewBag.CurrencyList = BuildSelectList(
                             currencies,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var accounts = await _graphQlService.getAccounts();

            if (accounts.Any())
            {
                ViewBag.AccountList = BuildSelectList(
                           accounts,
                            p => p.AccountID,
                            p => p.AccountName
                            );
            }

            var units = await _graphQlService.getUnits();

            if (units.Any())
            {
                ViewBag.UnitList = BuildSelectList(
                           units,
                            p => p.Id,
                            p => p.Name
                            );
            }

            var transTypes = await _graphQlService.getTransTypes();

            if (transTypes.Any())
            {
                ViewBag.TransTypeList = BuildSelectList(
                           transTypes,
                            p => p.TransTypeID,
                            p => p.TransTypeName
                            );
            }


            //ViewBag.ExchangeRate = GetExchangeRate(); //does not use api




            //DateTime parsedDate = DateTime.ParseExact(row.PoDate.ToString(),
            //                                          "dd/MM/yyyy HH:mm:ss",
            //                                          CultureInfo.InvariantCulture);

            //DateTime dt = Convert.ToDateTime(row.PoDate.ToString("yyyy-MM-dd"));

            //DateTime dateTime;
            //DateTime.TryParseExact(row.PoDate.ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            //                             DateTimeStyles.None, out dateTime);
            //row.PoDate = dateTime;

            return View(item);
        }


        /// <summary>
        /// DeleteConfirmed PO
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int Id)
        {
            Debug.WriteLine("====");
            try
            {
                var client = _httpClient.CreateClient();

                var response = await client.DeleteAsync("https://localhost:7053/journal/" + Id.ToString());

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                return RedirectToAction("Delete", new { id = Id });
            }

            return RedirectToAction("Delete", new { id = Id });
        }

    }
}

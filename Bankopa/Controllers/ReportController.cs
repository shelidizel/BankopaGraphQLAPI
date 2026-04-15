using AspNetCore.Reporting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System.Threading;
using System.Globalization;

namespace Bankopa.Controllers
{
    public class ReportController : Controller
    {
        private readonly ILogger _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        /// <summary>
        /// Inject WebHostEnvironment dependency
        /// </summary>
        /// <param name="webHostEnvironment"></param>
        //public ReportController(IWebHostEnvironment webHostEnvironment, ILogger logger)
        public ReportController(IWebHostEnvironment webHostEnvironment)
        {
            //_logger = logger;//what does this do?
            _webHostEnvironment = webHostEnvironment;
            //System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);//has been registered in Programs.cs

            CultureInfo ci = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
        }
        public IActionResult Print(int format) 
        {
            
            string mimetype = "";
            int extension = 1;
            string WebRoot = _webHostEnvironment.WebRootPath;
            var path = $"{WebRoot}\\Reports\\FirstReport.rdlc";
            //var path = $"{WebRoot}\\Reports\\JournalListReport.rdlc";//failing to get MyDataSet!
            //var path = $"{WebRoot}\\Reports\\Report1.rdlc";
            //var path = $"{WebRoot}\\Reports\\JournalReport.rdlc";
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            //parameters.Add("headerPara", "Header Text Here");
            LocalReport localReport = new LocalReport(path);

            var result = localReport.Execute(RenderType.Pdf, extension, parameters, mimetype);
            switch (format)
            {
                case 1:// "excel":
                    Debug.WriteLine("Old Excel report " + format);
                    result = localReport.Execute(RenderType.Excel, extension, parameters, mimetype);
                    return File(result.MainStream, "application/msexcel", $"{WebRoot}\\FirstReport.xls");
                case 2:// "excelxml":
                    Debug.WriteLine("New Excel report " + format);
                    result = localReport.Execute(RenderType.ExcelOpenXml, extension, parameters, mimetype);
                    return File(result.MainStream, "application/msexcelxml", $"{WebRoot}FirstReport.xlxs");
                case 3:// "word":
                    Debug.WriteLine("Word report " + format);
                    result = localReport.Execute(RenderType.ExcelOpenXml, extension, parameters, mimetype);
                    return File(result.MainStream, "application/msword", $"{WebRoot}FirstReport.docs");
                default:
                    Debug.WriteLine("Default PDF" + format);
                    return File(result.MainStream, "application/pdf");
            }
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}

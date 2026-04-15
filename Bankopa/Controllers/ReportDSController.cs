using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;

using System.Data;
using System.Configuration;
using System.Data.SqlClient;
namespace Bankopa.Controllers
{
    public class ReportDSController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            DataSet ds = new DataSet();
            string constr = ConfigurationManager.ConnectionStrings["mainConString"].ConnectionString;
            //string constr = ConfigurationManager.ConnectionStrings["DbConn"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = "SELECT * FROM Journal";
                using (SqlCommand cmd = new SqlCommand(query))
                {
                    cmd.Connection = con;
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(ds);
                    }
                }
            }

            return View(ds);
        }
    }
}
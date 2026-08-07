using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class CHROController : Controller
    {
       
        DashboardDAL dashboardDAL = new DashboardDAL();

        public ActionResult Index()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Executive");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            Dashboard obj = new Dashboard();

            obj.TotalEmployees = dashboardDAL.GetTotalEmployees(companyId);

            obj.TotalDepartments = dashboardDAL.GetTotalDepartments(companyId);

            obj.TotalExecutives = dashboardDAL.GetTotalExecutives(companyId);

            obj.ActiveEmployees = dashboardDAL.GetActiveEmployees(companyId);

            return View(obj);
        }
    }
}

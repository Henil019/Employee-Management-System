using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class CTOController : Controller
    {
        // GET: CTO
        public ActionResult Index()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (Session["ExecutiveType"].ToString() != "CTO")
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            EMS.DAL.EmployeeDAL employeeDAL = new EMS.DAL.EmployeeDAL();
            EMS.DAL.ProjectDAL projectDAL = new EMS.DAL.ProjectDAL();

            var itEmployees = employeeDAL.GetITEmployeesByCompanyId(companyId);
            var projects = projectDAL.GetProjectsByCompanyId(companyId);

            int activeProjects = 0;
            foreach (var p in projects)
            {
                if (p.Status == "Active") activeProjects++;
            }

            EMS.Models.CTODashboardViewModel model = new EMS.Models.CTODashboardViewModel
            {
                TotalITEmployees = itEmployees.Count,
                TotalProjects = projects.Count,
                ActiveProjects = activeProjects
            };

            return View(model);
        }
    }
}

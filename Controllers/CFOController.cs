using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class CFOController : Controller
    {
        // GET: CFO
        public ActionResult Index()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (Session["ExecutiveType"].ToString() != "CFO")
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            EMS.DAL.EmployeeDAL employeeDAL = new EMS.DAL.EmployeeDAL();
            EMS.DAL.PayrollDAL payrollDAL = new EMS.DAL.PayrollDAL();

            var employees = employeeDAL.GetEmployeesByCompanyId(companyId);
            var payrolls = payrollDAL.GetPayrollsByCompanyId(companyId);

            decimal totalPayroll = 0;
            decimal paidSalaries = 0;
            decimal pendingSalaries = 0;

            foreach (var p in payrolls)
            {
                totalPayroll += p.NetSalary;
                if (p.PaymentStatus == "Paid")
                {
                    paidSalaries += p.NetSalary;
                }
                else
                {
                    pendingSalaries += p.NetSalary;
                }
            }

            EMS.Models.CFODashboardViewModel model = new EMS.Models.CFODashboardViewModel
            {
                TotalEmployees = employees.Count,
                TotalPayrollAmount = totalPayroll,
                PaidSalariesAmount = paidSalaries,
                PendingSalariesAmount = pendingSalaries
            };

            return View(model);
        }
    }
}

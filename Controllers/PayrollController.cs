using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class PayrollController : Controller
    {
        PayrollDAL payrollDAL = new PayrollDAL();
        EmployeeDAL employeeDAL = new EmployeeDAL();

        private bool IsAuthorizedAny()
        {
            if (Session["ExecutiveId"] == null) return false;
            string type = Session["ExecutiveType"].ToString();
            return type == "CFO" || type == "CHRO";
        }

        private bool IsAuthorizedCHRO()
        {
            return Session["ExecutiveId"] != null && Session["ExecutiveType"].ToString() == "CHRO";
        }

        private bool IsAuthorizedCFO()
        {
            return Session["ExecutiveId"] != null && Session["ExecutiveType"].ToString() == "CFO";
        }

        public ActionResult Index()
        {
            if (!IsAuthorizedAny()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            List<Payroll> list = payrollDAL.GetPayrollsByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsAuthorizedCHRO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            return View();
        }

        [HttpPost]
        public ActionResult Create(Payroll obj)
        {
            if (!IsAuthorizedCHRO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                obj.CompanyId = companyId;

                bool check = payrollDAL.AddPayroll(obj);
                if (check)
                {
                    TempData["Success"] = "Payroll record created successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to create payroll record. (Ensure Payroll Code is unique).";
                }
            }
            return View(obj);
        }

        public ActionResult Details(int id)
        {
            if (!IsAuthorizedAny()) return RedirectToAction("Login", "Account");

            Payroll obj = payrollDAL.GetPayrollById(id);
            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (!IsAuthorizedCHRO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            Payroll obj = payrollDAL.GetPayrollById(id);
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Payroll obj)
        {
            if (!IsAuthorizedCHRO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                bool check = payrollDAL.UpdatePayroll(obj);
                if (check)
                {
                    TempData["Success"] = "Payroll record updated successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to update payroll record.";
                }
            }
            return View(obj);
        }

        public ActionResult Delete(int id)
        {
            if (!IsAuthorizedCHRO()) return RedirectToAction("Login", "Account");

            bool check = payrollDAL.DeletePayroll(id);
            if (check)
            {
                TempData["Success"] = "Payroll record deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete payroll record.";
            }
            return RedirectToAction("Index");
        }

        public ActionResult MarkPaid(int id)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            bool check = payrollDAL.MarkAsPaid(id);
            if (check)
            {
                TempData["Success"] = "Salary marked as paid successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to mark salary as paid.";
            }
            return RedirectToAction("Index");
        }
    }
}

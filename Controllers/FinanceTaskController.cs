using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class FinanceTaskController : Controller
    {
        FinanceTaskDAL financeTaskDAL = new FinanceTaskDAL();
        EmployeeDAL employeeDAL = new EmployeeDAL();

        private bool IsAuthorizedCFO()
        {
            return Session["ExecutiveId"] != null && Session["ExecutiveType"].ToString() == "CFO";
        }

        public ActionResult Index()
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            List<FinanceTask> list = financeTaskDAL.GetTasksByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyAndDepartmentName(companyId, "Finance");
            
            // Hardcoding roles as requested
            ViewBag.FinanceRoles = new List<string> { "Accountant", "Payroll Administrator" };

            return View();
        }

        [HttpPost]
        public ActionResult Create(FinanceTask obj)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyAndDepartmentName(companyId, "Finance");
            ViewBag.FinanceRoles = new List<string> { "Accountant", "Payroll Administrator" };

            if (ModelState.IsValid)
            {
                obj.CompanyId = companyId;

                bool check = financeTaskDAL.AddTask(obj);
                if (check)
                {
                    TempData["Success"] = "Finance Task assigned successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to assign task.";
                }
            }
            return View(obj);
        }

        public ActionResult Details(int id)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            FinanceTask obj = financeTaskDAL.GetTaskById(id);
            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyAndDepartmentName(companyId, "Finance");
            ViewBag.FinanceRoles = new List<string> { "Accountant", "Payroll Administrator" };

            FinanceTask obj = financeTaskDAL.GetTaskById(id);
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(FinanceTask obj)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyAndDepartmentName(companyId, "Finance");
            ViewBag.FinanceRoles = new List<string> { "Accountant", "Payroll Administrator" };

            if (ModelState.IsValid)
            {
                bool check = financeTaskDAL.UpdateTask(obj);
                if (check)
                {
                    TempData["Success"] = "Task updated successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to update task.";
                }
            }
            return View(obj);
        }

        public ActionResult Delete(int id)
        {
            if (!IsAuthorizedCFO()) return RedirectToAction("Login", "Account");

            bool check = financeTaskDAL.DeleteTask(id);
            if (check)
            {
                TempData["Success"] = "Task deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete task.";
            }
            return RedirectToAction("Index");
        }
    }
}

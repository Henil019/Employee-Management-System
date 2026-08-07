using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class LeaveController : Controller
    {
        LeaveDAL leaveDAL = new LeaveDAL();
        EmployeeDAL employeeDAL = new EmployeeDAL();

        public ActionResult Index()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            List<Leave> list = leaveDAL.GetLeavesByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            return View();
        }

        [HttpPost]
        public ActionResult Create(Leave obj)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                obj.Status = "Pending";
                obj.CreatedDate = DateTime.Now;
                obj.ModifiedDate = DateTime.Now;

                if (obj.ToDate >= obj.FromDate)
                {
                    obj.TotalDays = (obj.ToDate - obj.FromDate).Days + 1;
                }
                else
                {
                    ViewBag.Error = "To Date must be greater than or equal to From Date.";
                    return View(obj);
                }

                bool check = leaveDAL.AddLeave(obj);

                if (check)
                {
                    TempData["Success"] = "Leave requested successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to request leave.";
                    return View(obj);
                }
            }

            return View(obj);
        }

        public ActionResult Details(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Leave obj = leaveDAL.GetLeaveById(id);

            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            Leave obj = leaveDAL.GetLeaveById(id);

            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Leave obj)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.EmployeeList = employeeDAL.GetEmployeesByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                if (obj.ToDate >= obj.FromDate)
                {
                    obj.TotalDays = (obj.ToDate - obj.FromDate).Days + 1;
                }
                else
                {
                    ViewBag.Error = "To Date must be greater than or equal to From Date.";
                    return View(obj);
                }

                bool check = leaveDAL.UpdateLeave(obj);

                if (check)
                {
                    TempData["Success"] = "Leave updated successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Leave update failed.";
                    return View(obj);
                }
            }

            return View(obj);
        }

        public ActionResult Approve(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int executiveId = Convert.ToInt32(Session["ExecutiveId"]);
            bool check = leaveDAL.ApproveLeave(id, executiveId);

            if (check)
            {
                TempData["Success"] = "Leave approved successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to approve leave.";
            }

            return RedirectToAction("Index");
        }

        public ActionResult Reject(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int executiveId = Convert.ToInt32(Session["ExecutiveId"]);
            bool check = leaveDAL.RejectLeave(id, executiveId);

            if (check)
            {
                TempData["Success"] = "Leave rejected successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to reject leave.";
            }

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            bool check = leaveDAL.DeleteLeave(id);

            if (check)
            {
                TempData["Success"] = "Leave deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete leave.";
            }

            return RedirectToAction("Index");
        }
    }
}

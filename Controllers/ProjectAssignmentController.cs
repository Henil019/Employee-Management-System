using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class ProjectAssignmentController : Controller
    {
        ProjectAssignmentDAL assignmentDAL = new ProjectAssignmentDAL();
        ProjectDAL projectDAL = new ProjectDAL();
        EmployeeDAL employeeDAL = new EmployeeDAL();

        private bool IsAuthorizedCTO()
        {
            return Session["ExecutiveId"] != null && Session["ExecutiveType"].ToString() == "CTO";
        }

        public ActionResult Index()
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            List<ProjectAssignment> list = assignmentDAL.GetAssignmentsByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Assign()
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            
            ViewBag.ProjectList = projectDAL.GetProjectsByCompanyId(companyId);
            ViewBag.EmployeeList = employeeDAL.GetITEmployeesByCompanyId(companyId);

            return View();
        }

        [HttpPost]
        public ActionResult Assign(ProjectAssignment obj)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            ViewBag.ProjectList = projectDAL.GetProjectsByCompanyId(companyId);
            ViewBag.EmployeeList = employeeDAL.GetITEmployeesByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                bool check = assignmentDAL.AddAssignment(obj);
                if (check)
                {
                    TempData["Success"] = "Employee assigned successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to assign employee.";
                }
            }
            return View(obj);
        }

        public ActionResult Delete(int id)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            bool check = assignmentDAL.DeleteAssignment(id);
            if (check)
            {
                TempData["Success"] = "Assignment removed successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to remove assignment.";
            }
            return RedirectToAction("Index");
        }
    }
}

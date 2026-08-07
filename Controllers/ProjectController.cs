using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class ProjectController : Controller
    {
        ProjectDAL projectDAL = new ProjectDAL();

        private bool IsAuthorizedCTO()
        {
            return Session["ExecutiveId"] != null && Session["ExecutiveType"].ToString() == "CTO";
        }

        public ActionResult Index()
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            int companyId = Convert.ToInt32(Session["CompanyId"]);
            List<Project> list = projectDAL.GetProjectsByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Project obj)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                obj.CompanyId = Convert.ToInt32(Session["CompanyId"]);
                
                if (obj.EndDate < obj.StartDate)
                {
                    ViewBag.Error = "End Date cannot be earlier than Start Date.";
                    return View(obj);
                }

                bool check = projectDAL.AddProject(obj);
                if (check)
                {
                    TempData["Success"] = "Project created successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to create project.";
                }
            }
            return View(obj);
        }

        public ActionResult Details(int id)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");
            
            Project obj = projectDAL.GetProjectById(id);
            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            Project obj = projectDAL.GetProjectById(id);
            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Project obj)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                if (obj.EndDate < obj.StartDate)
                {
                    ViewBag.Error = "End Date cannot be earlier than Start Date.";
                    return View(obj);
                }

                bool check = projectDAL.UpdateProject(obj);
                if (check)
                {
                    TempData["Success"] = "Project updated successfully.";
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Failed to update project.";
                }
            }
            return View(obj);
        }

        public ActionResult Delete(int id)
        {
            if (!IsAuthorizedCTO()) return RedirectToAction("Login", "Account");

            bool check = projectDAL.DeleteProject(id);
            if (check)
            {
                TempData["Success"] = "Project deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete project.";
            }
            return RedirectToAction("Index");
        }
    }
}

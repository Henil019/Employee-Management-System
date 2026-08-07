using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
namespace EMS.Controllers
{
    public class ExecutiveController : Controller
    {
        ExecutiveDAL executiveDAL=new ExecutiveDAL();
        CompanyDAL companyDAL = new CompanyDAL();
        DepartmentDAL departmentDAL = new DepartmentDAL();


        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            int companyId = companyDAL.GetCompanyIdByUserId(userId);

            List<Executive> list = executiveDAL.GetExecutivesByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            int companyId = companyDAL.GetCompanyIdByUserId(userId);

            ViewBag.Departments = departmentDAL.GetDepartmentsByCompanyId(companyId);

            return View();
        }
        [HttpPost]
        public ActionResult Create(Executive obj)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            int companyId = companyDAL.GetCompanyIdByUserId(userId);

            ViewBag.Departments = departmentDAL.GetDepartmentsByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                obj.CompanyId = companyId;

                obj.ExecutiveCode = executiveDAL.GenerateExecutiveCode();

                obj.Status = true;

                obj.CreatedDate = DateTime.Now;

                obj.ModifiedDate = DateTime.Now;

                if (executiveDAL.IsExecutiveExists(obj.CompanyId, obj.DepartmentId))
                {
                    ViewBag.Error = "Executive already assigned to this department.";
                    return View(obj);
                }

                if (executiveDAL.IsUsernameExists(obj.Username))
                {
                    ViewBag.Error = "Username already exists.";
                    return View(obj);
                }

                if (executiveDAL.IsEmailExists(obj.Email))
                {
                    ViewBag.Error = "Email already exists.";
                    return View(obj);
                }

                if (executiveDAL.IsMobileExists(obj.MobileNo))
                {
                    ViewBag.Error = "Mobile Number already exists.";
                    return View(obj);
                }

                bool check = executiveDAL.AddExecutive(obj);

                if (check)
                {
                    TempData["Success"] = "Executive Added Successfully.";

                    return RedirectToAction("Index");
                }

                ViewBag.Error = "Unable to add executive.";
            }

            return View(obj);
        }

        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Executive obj = executiveDAL.GetExecutiveById(id);

            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            int companyId = companyDAL.GetCompanyIdByUserId(userId);

            ViewBag.Departments = departmentDAL.GetDepartmentsByCompanyId(companyId);

            Executive obj = executiveDAL.GetExecutiveById(id);

            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Executive obj)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            int companyId = companyDAL.GetCompanyIdByUserId(userId);

            ViewBag.Departments = departmentDAL.GetDepartmentsByCompanyId(companyId);

            if (ModelState.IsValid)
            {
                Executive oldExecutive = executiveDAL.GetExecutiveById(obj.ExecutiveId);
                
                obj.CompanyId = companyId;
                obj.ExecutiveCode = oldExecutive.ExecutiveCode;
                obj.CreatedDate = oldExecutive.CreatedDate;
                obj.ModifiedDate = DateTime.Now;

                bool check = executiveDAL.UpdateExecutive(obj);

                if (check)
                {
                    TempData["Success"] = "Executive Updated Successfully.";

                    return RedirectToAction("Index");
                }

                ViewBag.Error = "Update Failed.";
            }

            return View(obj);
        }


    }
}
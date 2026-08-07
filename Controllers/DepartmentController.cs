using System;
using System.Collections.Generic;
using System.Web.Mvc;
using EMS.DAL;
using EMS.Models;

namespace EMS.Controllers
{
    public class DepartmentController : Controller
    {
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

            List<Department> list = departmentDAL.GetDepartmentsByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

    
        [HttpPost]
        public ActionResult Create(Department department)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                department.CompanyId = companyDAL.GetCompanyIdByUserId(userId);

                department.DepartmentCode = departmentDAL.GenerateDepartmentCode();

                department.Status = true;

                department.CreatedDate = DateTime.Now;

                department.ModifiedDate = DateTime.Now;

                if (departmentDAL.IsDepartmentExists(department.CompanyId, department.DepartmentName))
                {
                    ViewBag.Error = "Department already exists.";

                    return View(department);
                }

                bool check = departmentDAL.AddDepartment(department);

                if (check)
                {
                    TempData["Success"] = "Department created successfully.";

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Department creation failed.";

                    return View(department);
                }
            }

            return View(department);
        }
        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Department obj = departmentDAL.GetDepartmentById(id);

            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            Department obj = departmentDAL.GetDepartmentById(id);

            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Department department)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                Department oldDepartment = departmentDAL.GetDepartmentById(department.DepartmentId);

                department.CompanyId = oldDepartment.CompanyId;

                department.DepartmentCode = oldDepartment.DepartmentCode;

                department.CreatedDate = oldDepartment.CreatedDate;

                department.ModifiedDate = DateTime.Now;

                bool check = departmentDAL.UpdateDepartment(department);

                if (check)
                {
                    TempData["Success"] = "Department updated successfully.";

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Department update failed.";

                    return View(department);
                }
            }

            return View(department);
        }

    }
}
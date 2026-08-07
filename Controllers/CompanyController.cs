using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMS.DAL;
using EMS.Models;

namespace EMS.Controllers
{
    public class CompanyController : Controller
    {
        CompanyDAL dal = new CompanyDAL();
        // GET: Company
        public ActionResult Index()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Register(Company obj)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                obj.UserId = Convert.ToInt32(Session["UserId"]);

                obj.Status = true;

                obj.CreatedDate = DateTime.Now;

                obj.ModifiedDate = DateTime.Now;

                obj.Logo =null;

                obj.CompanyCode = dal.GenerateCompanyCode();

                if (dal.IsCompanyExists(obj.UserId))
                {
                    ViewBag.Error = "Company already exists.";

                    return View(obj);
                }

                bool check = dal.RegisterCompany(obj);

                if (check)
                {
                    TempData["Success"] = "Company created successfully.";

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Company creation failed.";

                    return View(obj);
                }
            }

            return View(obj);
        }

        [HttpGet]
        public ActionResult Details()
        {
            if(Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId=Convert.ToInt32(Session["UserId"]);

            Company obj = dal.GetCompanyBYUserId(userId);

            return View(obj);
        }

        [HttpGet]
        public ActionResult Edit()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            Company obj = dal.GetCompanyBYUserId(userId);

            return View(obj);
        }

        [HttpPost]
        public ActionResult Edit(Company obj)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ModelState.Remove("CompanyCode");

            if (ModelState.IsValid) { 

            int Uid = Convert.ToInt32(Session["UserId"]);


            Company company = dal.GetCompanyBYUserId(Uid);

            obj.UserId = company.UserId;
            obj.CompanyCode = company.CompanyCode;
            obj.CreatedDate = company.CreatedDate;
            obj.Status = company.Status;


            obj.ModifiedDate = DateTime.Now;
            bool check = dal.UpdateCompany(obj);

            if (check)
            {
                TempData["Success"] = "Company updated successfully.";

                return RedirectToAction("Details");
            }
            else
            {
                ViewBag.Error = "Company update failed.";
                return View(obj);
            }
        }
            return View(obj);

        }
    }
}
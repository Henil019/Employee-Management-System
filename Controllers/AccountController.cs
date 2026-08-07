using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EMS.DAL;
using EMS.Models;

namespace EMS.Controllers
{
    public class AccountController : Controller
    {
        
        UserDAL dal = new UserDAL();
        ExecutiveDAL executiveDAL = new ExecutiveDAL();



        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(User obj)
        {
            if (ModelState.IsValid)
            {
                if (dal.IsEmailExists(obj.Email))
                {
                    ViewBag.EmailError = "Email already exists.";

                    return View(obj);
                }

                if (dal.IsUsernameExists(obj.Username))
                {
                    ViewBag.UsernameError = "Username already exists.";

                    return View(obj);
                }

                bool check = dal.RegisterUser(obj);

                if (check)
                {
                    TempData["Success"] = "Account created successfully.";

                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Registration failed.";

                    return View(obj);
                }
            }

            return View(obj);
        }

        [HttpGet]
        public ActionResult Login() 
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(Login obj)
        {
            if (ModelState.IsValid) 
            {
                User user = dal.Login(obj);
                if (user != null) 
                {
                    Session["UserId"] = user.UserId;
                    Session["FullName"] = user.FullName;
                    Session["UserName"] = user.Username;

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Executive executive = executiveDAL.ExecutiveLogin(obj);

                    if (executive != null)
                    {
                        Session["ExecutiveId"] = executive.ExecutiveId;
                        Session["CompanyId"] = executive.CompanyId;
                        Session["DepartmentId"] = executive.DepartmentId;
                        Session["ExecutiveType"] = executive.ExecutiveType;
                        Session["ExecutiveName"] = executive.FullName;

                        if (executive.ExecutiveType == "CHRO")
                        {
                            return RedirectToAction("Index", "CHRO");
                        }
                        else if (executive.ExecutiveType == "CTO")
                        {
                            return RedirectToAction("Index", "CTO");
                        }
                        else if (executive.ExecutiveType == "CFO")
                        {
                            return RedirectToAction("Index", "CFO");
                        }

                        ViewBag.Error = "Invalid Executive Type.";
                        return View(obj);
                    }

                    ViewBag.Error = "Invalid Username or password";
                }
            }
            return View(obj);
        }
        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction("Login");
        }

    }
}
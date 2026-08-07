using EMS.DAL;
using EMS.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EMS.Controllers
{
    public class EmployeeController : Controller
    {
        EmployeeDAL employeeDAL = new EmployeeDAL();
        CompanyDAL companyDAL = new CompanyDAL();
        DepartmentDAL departmentDAL = new DepartmentDAL();
        ExecutiveDAL executiveDAL = new ExecutiveDAL();


       

        public ActionResult Index()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            List<Employee> list = employeeDAL.GetEmployeesByCompanyId(companyId);

            return View(list);
        }

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["EmployeeId"] != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Login(Login obj)
        {
            if (ModelState.IsValid)
            {
                Employee loginAttempt = new Employee { Username = obj.Username, Password = obj.Password };
                Employee employee = employeeDAL.EmployeeLogin(loginAttempt);

                if (employee != null)
                {
                    Session["EmployeeId"] = employee.EmployeeId;
                    Session["CompanyId"] = employee.CompanyId;
                    Session["DepartmentId"] = employee.DepartmentId;
                    Session["ExecutiveId"] = employee.ExecutiveId;

                    Session["EmployeeCode"] = employee.EmployeeCode;
                    Session["EmployeeName"] = employee.FirstName;
                    Session["Username"] = employee.Username;

                    return RedirectToAction("Dashboard");
                }

                ViewBag.Error = "Invalid Username or Password";
            }

            return View(obj);
        }

        public ActionResult Dashboard()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }


        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            ViewBag.DepartmentList = departmentDAL.GetDepartmentsByCompanyId(companyId);

            ViewBag.ExecutiveList = executiveDAL.GetExecutivesByCompanyId(companyId).FindAll(e => e.ExecutiveType != "CEO");

            return View();
        }

        

        [HttpPost]
        public ActionResult Create(Employee obj)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            ViewBag.DepartmentList = departmentDAL.GetDepartmentsByCompanyId(companyId);

            ViewBag.ExecutiveList = executiveDAL.GetExecutivesByCompanyId(companyId).FindAll(e => e.ExecutiveType != "CEO");

            if (ModelState.IsValid)
            {
                obj.CompanyId = companyId;

                obj.ProfilePhoto = null;
                obj.EmployeeCode = employeeDAL.GenerateEmployeeCode();

                obj.Status = true;

                obj.CreatedDate = DateTime.Now;

                obj.ModifiedDate = DateTime.Now;

                if (employeeDAL.IsEmployeeExists(obj))
                {
                    ViewBag.Error = "Email or Mobile Number already exists.";

                    return View(obj);
                }

                if (employeeDAL.IsUsernameExists(obj.Username))
                {
                    ViewBag.Error = "Username already exists.";

                    return View(obj);
                }

                bool check = employeeDAL.AddEmployee(obj);

                if (check)
                {
                    TempData["Success"] = "Employee added successfully.";

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Employee could not be added.";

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

            Employee obj = employeeDAL.GetEmployeeById(id);

            return View(obj);
        }

        public ActionResult Profile()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }

            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            Employee obj = employeeDAL.GetEmployeeById(employeeId);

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

            Employee obj = employeeDAL.GetEmployeeById(id);

            ViewBag.DepartmentList = departmentDAL.GetDepartmentsByCompanyId(companyId);

            ViewBag.ExecutiveList = executiveDAL.GetExecutivesByDepartmentId(obj.DepartmentId);

            return View(obj);
        }


        [HttpPost]
        public ActionResult Edit(Employee obj)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int companyId = Convert.ToInt32(Session["CompanyId"]);

            ViewBag.DepartmentList = departmentDAL.GetDepartmentsByCompanyId(companyId);

            ViewBag.ExecutiveList = executiveDAL.GetExecutivesByDepartmentId(obj.DepartmentId);

            if (ModelState.IsValid)
            {
                obj.CompanyId = companyId;

                obj.ModifiedDate = DateTime.Now;

                bool check = employeeDAL.UpdateEmployee(obj);

                if (check)
                {
                    TempData["Success"] = "Employee updated successfully.";

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Error = "Employee could not be updated.";

                    return View(obj);
                }
            }

            return View(obj);
        }


        public ActionResult Delete(int id)
        {
            if (Session["ExecutiveId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            bool check = employeeDAL.DeleteEmployee(id);

            if (check)
            {
                TempData["Success"] = "Employee deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Employee could not be deleted.";
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult ApplyLeave()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult ApplyLeave(Leave obj)
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }

            // Remove EmployeeId from ModelState validation since it's hidden and bound manually
            ModelState.Remove("EmployeeId");

            if (ModelState.IsValid)
            {
                LeaveDAL leaveDAL = new LeaveDAL();
                obj.EmployeeId = Convert.ToInt32(Session["EmployeeId"]);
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
                    return RedirectToAction("MyLeaves");
                }
                else
                {
                    ViewBag.Error = "Failed to request leave.";
                    return View(obj);
                }
            }
            return View(obj);
        }

        public ActionResult MyLeaves()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }

            LeaveDAL leaveDAL = new LeaveDAL();
            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            List<Leave> list = leaveDAL.GetLeavesByEmployeeId(employeeId);

            return View(list);
        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login");
            }

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New Password and Confirm Password do not match.";
                return View();
            }

            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            Employee obj = employeeDAL.GetEmployeeById(employeeId);

            if (obj.Password != oldPassword)
            {
                ViewBag.Error = "Old Password is incorrect.";
                return View();
            }

            bool check = employeeDAL.ChangePassword(employeeId, newPassword);

            if (check)
            {
                TempData["Success"] = "Password changed successfully.";
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = "Failed to change password.";
                return View();
            }
        }
        public ActionResult MyProjects()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            EMS.DAL.ProjectAssignmentDAL assignmentDAL = new EMS.DAL.ProjectAssignmentDAL();
            var myProjects = assignmentDAL.GetAssignmentsByEmployeeId(employeeId);

            return View(myProjects);
        }
        public ActionResult MyPayslips()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            EMS.DAL.PayrollDAL payrollDAL = new EMS.DAL.PayrollDAL();
            var myPayslips = payrollDAL.GetPayrollsByEmployeeId(employeeId);

            return View(myPayslips);
        }

        public ActionResult MyFinanceTasks()
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int employeeId = Convert.ToInt32(Session["EmployeeId"]);
            EMS.DAL.FinanceTaskDAL financeTaskDAL = new EMS.DAL.FinanceTaskDAL();
            var myTasks = financeTaskDAL.GetTasksByEmployeeId(employeeId);

            return View(myTasks);
        }

        [HttpPost]
        public ActionResult UpdateFinanceTaskStatus(int TaskId, string Status)
        {
            if (Session["EmployeeId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            EMS.DAL.FinanceTaskDAL financeTaskDAL = new EMS.DAL.FinanceTaskDAL();
            bool check = financeTaskDAL.UpdateTaskStatus(TaskId, Status);
            
            if (check)
            {
                TempData["Success"] = "Task status updated.";
            }
            else
            {
                TempData["Error"] = "Failed to update task status.";
            }
            
            return RedirectToAction("MyFinanceTasks");
        }
    }
}

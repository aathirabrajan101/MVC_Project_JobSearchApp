using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;

namespace MVC_Project_JobSearchApp.Controllers
{
    public class LoginController : Controller
    {
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult EmployeeHome()
        {
            return View();
        }
        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult Login_Click(UserLogin objcls)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_CountLogId(objcls.Uname, objcls.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_GetRegId(objcls.Uname, objcls.password).FirstOrDefault();
                    Session["uid"] = uid;

                    var lt = dbobj.sp_LogType(objcls.Uname, objcls.password).FirstOrDefault();
                    if (lt == "Employee") //spelling must be correct
                    {
                        return RedirectToAction("EmployeeHomePage", "EmployeeHomePage");
                    }
                    else if (lt == "Company")
                    {
                        return RedirectToAction("CompanyHomePage", "CompanyHomePage");
                    }
                }
                else
                {
                    ModelState.Clear();
                    objcls.msg = "Invalid Username and Password";
                    return View("Login_Pageload", objcls);
                }
            }
            else
            {
                ModelState.Clear();
                objcls.msg = "Invalid Username and Password";
                return View("Login_Pageload", objcls);
            }
            return View("Login_Pageload", objcls);

        }
    }
}
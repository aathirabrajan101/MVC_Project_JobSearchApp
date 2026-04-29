using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_Project_JobSearchApp.Controllers
{
    public class LogoutController : Controller
    {
        // GET: Logout
        public ActionResult Logout()
        {
            Session.Clear();     // clears all session values
            Session.Abandon();   // ends session

            return RedirectToAction("HomePage", "Home");
            
        }
    }
}
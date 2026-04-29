using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;

namespace MVC_Project_JobSearchApp.Controllers
{
    public class CompanyInsertController : Controller
    {
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        // GET: CompanyInsert
        public ActionResult CompanyReg_Pageload()
        {
            return View();
        }
        public ActionResult CompanyReg_Click(CompanyInsert clsobj)
        {

            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_maxIdLogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                //get and inserting
                dbobj.sp_companyinsert(regid, clsobj.Cname, clsobj.Clocation, clsobj.CWebsite, clsobj.CMail, clsobj.CPhone);
                dbobj.sp_loginsert(regid, clsobj.CUsername, clsobj.Pass, "Company");
                clsobj.Msg = "Successfully Registered";
                return View("CompanyReg_Pageload", clsobj); 
            }
            return View("CompanyReg_Pageload", clsobj);

        }
    }
}
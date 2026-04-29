using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;
namespace MVC_Project_JobSearchApp.Controllers
{
    public class CompanyHomePageController : Controller
    {
        // GET: CompanyHomePage
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        public ActionResult CompanyHomePage()
        {
            return View();
        }

        public ActionResult JobPost_Pageload()                        //JOB PAGELOAD
        {
            JobInsert user = new JobInsert();
            //checkbox list for Skills
            user.ReqSkills = getReqSkills();
            return View(user);          
        }

        public ActionResult JobPost_Click(JobInsert clsobj)
        {
          
            if (ModelState.IsValid)
            {
                clsobj.ReqSkills = getReqSkills();

                var quidskills = string.Join(",", clsobj.SelectedQualSkills);
                clsobj.Skills = quidskills;//set

                //getting cid
                var cid = Convert.ToInt32(Session["uid"]);
                dbobj.sp_jobinsert(cid,clsobj.JobTitle,clsobj.JobDesc,clsobj.Skills,clsobj.Exp,clsobj.EndDate,"Active",clsobj.Salary,clsobj.JobLocation);
                clsobj.Msg = "Job Posted Successfully";
                return View("JobPost_Pageload", clsobj);
            }
            else
            {
                clsobj.ReqSkills = getReqSkills();
                return View("JobPost_Pageload", clsobj);
            }
        }
        public List<ReqSkills> getReqSkills()
        {
            List<ReqSkills> sts = new List<ReqSkills>()
            {
                new ReqSkills{Value="Basic Computer Skills",Text="Basic Computer Skills",IsChecked=false},
                new ReqSkills{Value="MS Office",Text="MS Office",IsChecked=false},
                new ReqSkills {Value="Excel",Text="Excel",IsChecked=false},
                new ReqSkills {Value="Data Entry",Text="Data Entry",IsChecked=false},
                new ReqSkills {Value="HTML and CSS",Text="HTML and CSS",IsChecked=false},
                new ReqSkills {Value="Bootstrap",Text="Bootstrap",IsChecked=false},
                new ReqSkills {Value="ASP.NET Core",Text="ASP.NET Core",IsChecked=false},
                new ReqSkills {Value="ASP.NET Core",Text="ASP.NET Core",IsChecked=false},
                new ReqSkills {Value="Python",Text="Python",IsChecked=false},
                new ReqSkills {Value="JavaScript",Text="JavaScript",IsChecked=false},
                new ReqSkills {Value="Angular",Text="Angular",IsChecked=false},
                new ReqSkills {Value="React",Text="React",IsChecked=false},
                new ReqSkills {Value="Express.js",Text="Express.js",IsChecked=false},
                new ReqSkills {Value="MySQL",Text="MySQL",IsChecked=false},
                new ReqSkills {Value="MongoDB",Text="MongoDB",IsChecked=false},
                new ReqSkills {Value="Data Analysis",Text="Data Analysis",IsChecked=false},
                new ReqSkills {Value="Power BI",Text="Power BI",IsChecked=false},
                new ReqSkills {Value="Machine Learning",Text="Machine Learning",IsChecked=false}

            };
            return sts;
        }

    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;
namespace MVC_Project_JobSearchApp.Controllers
{
    public class ApplicationController : Controller
    {
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        // GET: Application
        public ActionResult Application_Pageload(int jobId)
        {
            Application model = new Application();

                var job = dbobj.JobDetailsTabs.FirstOrDefault(j => j.JobId == jobId);

                if (job != null)
                {
                    model.JobId = job.JobId;
                    model.jobdetails = new JobList
                    {
                        JobTitle = job.JobTitle,
                        JobDesc = job.JobDesc,
                        ReqSkills = job.ReqSkills,
                        JobLocation = job.JobLocation
                    };
                }
                return View(model);           
        }

        [HttpPost]
        public ActionResult ApplyJob(Application model, HttpPostedFileBase resume)
        {
            string filepath = "";

            // Step 1: Save file
            if (resume != null && resume.ContentLength > 0)
            {
                string filename = Path.GetFileName(resume.FileName);
                filepath = "/Resumes/" + filename;
                resume.SaveAs(Server.MapPath(filepath));
            }

            int empId = Convert.ToInt32(Session["uid"]);

            // Step 2: Check Already Applied
            int count = dbobj.sp_ApplicationCheck(model.JobId, empId).FirstOrDefault() ?? 0;

            if (count == 0)
            {
                dbobj.sp_InsertApplication(model.JobId, empId, filepath, DateTime.Now, "Applied");

                ViewBag.Message = "Successfully Applied!";
            }
            else
            {
                ViewBag.Message = "Already Applied!";
            }

            // 🔥 IMPORTANT: Reload Job Details again
            var job = dbobj.JobDetailsTabs.FirstOrDefault(j => j.JobId == model.JobId);

            if (job != null)
            {
                model.jobdetails = new JobList
                {
                    JobTitle = job.JobTitle,
                    JobDesc = job.JobDesc,
                    ReqSkills = job.ReqSkills,
                    JobLocation = job.JobLocation
                };
            }

            return View("Application_Pageload", model);
        }
    }
}
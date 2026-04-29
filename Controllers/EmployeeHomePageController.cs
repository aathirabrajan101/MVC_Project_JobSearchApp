using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;
using System.Configuration;

namespace MVC_Project_JobSearchApp.Controllers
{
    public class EmployeeHomePageController : Controller
    {
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        // GET: EmployeeHomePage
        public ActionResult EmployeeHomePage(JobSearch clsobj)
        {
            string qry = "";   // empty → fetch all jobs

            JobSearch result = getdata(clsobj, qry);

            return View(result);
        }

        public ActionResult Search_Click(JobSearch clsobj)
        {
            string qry = "";
            if (clsobj.insertse.ReqExp >0)
            {
                qry += " and ReqExp = " + clsobj.insertse.ReqExp;
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.ReqSkills))
            {
                qry += " and ReqSkills like '%" + clsobj.insertse.ReqSkills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.JobLocation))
            {
                qry += " and JobLocation like '%" + clsobj.insertse.JobLocation + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.JobTitle))
            {
                qry += " and JobTitle like '%" + clsobj.insertse.JobTitle + "%'";
            }
            return View("EmployeeHomePage", getdata(clsobj,qry));
            
        }


        private JobSearch getdata(JobSearch clsobj, string qry)
        {
        
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_jobsearch", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Passing query
                cmd.Parameters.AddWithValue("@qry", qry);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new JobSearch();

                while (dr.Read())
                {
                    
                    var  jobcls = new JobList();

                    jobcls.JobId = Convert.ToInt32(dr["JobId"]);
                    jobcls.CId = Convert.ToInt32(dr["CId"]);
                    jobcls.JobTitle = dr["JobTitle"].ToString();
                    jobcls.JobDesc = dr["JobDesc"].ToString();
                    jobcls.ReqSkills = dr["ReqSkills"].ToString();
                    jobcls.ReqExp = Convert.ToInt32(dr["ReqExp"]);
                    jobcls.Salary = dr["Salary"].ToString();
                    jobcls.EndDate = Convert.ToDateTime(dr["EndDate"]);
                    jobcls.JobLocation = dr["JobLocation"].ToString();

                    joblist.selectjob.Add(jobcls);
                }

                con.Close();
                return joblist;
            }

           
        }
    }
}
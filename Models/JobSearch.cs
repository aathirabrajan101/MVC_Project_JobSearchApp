using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{

    public class JobSearch
    {
        public JobSearch()
        {
            selectjob = new List<JobList>();
            insertse = new JobList();
        }
      public JobList insertse { set; get; }
      public List<JobList> selectjob { set; get; }

    }

    public class JobList
    {
        public int JobId { set; get; }
        public int CId { set; get; }
        public string JobTitle { set; get; }
        public string JobDesc { set; get; }
        public string ReqSkills { set; get; }
        public int ReqExp { set; get; }
        public System.DateTime EndDate { set; get; }
        public string JobStatus { set; get; }
        public string Salary { set; get; }
        public string JobLocation { set; get; }



    }
}
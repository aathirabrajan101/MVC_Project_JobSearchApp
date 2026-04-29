using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{
    public class Application
    {
        public int JobId { get; set; }
        public int EmpId { get; set; }
        public string Resume { get; set; }   // file path

        public DateTime AppliedDate { get; set; }
        public string Status { get; set; }

        // 🔥 For displaying job details in same page
        public JobList jobdetails { get; set; }
    }
}
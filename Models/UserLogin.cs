using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{
    public class UserLogin
    {
        [Required(ErrorMessage = "Enter Username")]
        public string Uname { set; get; }
        [Required(ErrorMessage = "Enter Password")]
        public string password { set; get; }
        public string msg { set; get; }
    }
}
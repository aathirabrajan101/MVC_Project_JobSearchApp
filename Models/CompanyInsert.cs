using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{
    public class CompanyInsert
    {
        [Required(ErrorMessage = "*Required")]
        public string Cname { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string Clocation { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string CWebsite { set; get; }
        [Required(ErrorMessage = "*Required")]
        [EmailAddress(ErrorMessage = "Invalid")]
        public string CMail { set; get; }
        [Required(ErrorMessage = "*Required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid")]
        public long CPhone { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string CUsername { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string Pass { set; get; }
        [Required(ErrorMessage = "*Required")]
        [Compare("Pass", ErrorMessage = "Password mismatch")]
        public string CPass { set; get; }
        public string Msg { set; get; }
    }
}
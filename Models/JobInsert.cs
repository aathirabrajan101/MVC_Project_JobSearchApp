using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{
    public class JobInsert
    {
        [Required(ErrorMessage = "*Required")]
        public int CId { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string JobTitle { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string JobDesc { set; get; }
        public List<ReqSkills> ReqSkills { set; get; }   //checkbox for skills
        public string[] SelectedQualSkills { set; get; } //array property
        public string Skills { set; get; }
        [Required(ErrorMessage = "*Required")]
        public int Exp { set; get; }
        [DataType(DataType.Date)]
        [Required(ErrorMessage = "*Required")]
        public DateTime EndDate { set; get; }
        public string JobStatus { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string Salary { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string JobLocation { set; get; }
        public string Msg { set; get; }





    }
    public class ReqSkills
    {
        public string Value { set; get; }
        public string Text { set; get; }
        public bool IsChecked { set; get; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_Project_JobSearchApp.Models
{
    public class EmployeeInsert
    {
        [Required(ErrorMessage = "*Required")]
        public string EName { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string EAddress { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string EGender { set; get; }
        public string EPhoto { set; get; }
        [Required(ErrorMessage = "*Required")]
        [EmailAddress(ErrorMessage = "Invalid")]
        public string EMail { set; get; }
        [Required(ErrorMessage = "*Required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid")]
        public long EPhone { set; get; }
        public List<CheckBoxListHelper> MyFavQual { set; get; }  //checkbox for qualification
        public string[] SelectedQual { set; get; } //array property
        public string Qual { set; get; }

        public List<CheckBoxListHelperSkills> MyFavQualSkills { set; get; }  //checkbox for skills
        public string[] SelectedQualSkills { set; get; } //array property
        public string QualSkills { set; get; }

        [Required(ErrorMessage = "*Required")]
        public int EExp { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string EUsername { set; get; }
        [Required(ErrorMessage = "*Required")]
        public string Pass { set; get; }
        [Required(ErrorMessage = "*Required")]
        [Compare("Pass", ErrorMessage = "Password mismatch")]
        public string CPass { set; get; }
        public string Msg { set; get; }
    }
    public class CheckBoxListHelper
    {
        public string Value { set; get; }
        public string Text { set; get; }
        public bool IsChecked { set; get; }
    }

    public class CheckBoxListHelperSkills
    {
        public string Value { set; get; }
        public string Text { set; get; }
        public bool IsChecked { set; get; }
    }
}
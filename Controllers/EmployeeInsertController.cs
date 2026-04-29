using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_Project_JobSearchApp.Models;

namespace MVC_Project_JobSearchApp.Controllers
{
    public class EmployeeInsertController : Controller
    {
        ASP_MVC_PROJECTEntities dbobj = new ASP_MVC_PROJECTEntities();
        // GET: EmployeeInsert
        public ActionResult EmployeeReg_Pageload()
        {
            //checkboxlist for education
            EmployeeInsert user = new EmployeeInsert();
            user.MyFavQual = getQualificationData(); //value set to property
            
            //checkbox list for Skills
            user.MyFavQualSkills = getQualificationDataSkills();

            return View(user);
        }

        public List<CheckBoxListHelper> getQualificationData()  //wrote as a separate fn for checkboxlist
        {
            List<CheckBoxListHelper> sts = new List<CheckBoxListHelper>()
            {
                new CheckBoxListHelper{Value="B.Tech Computer Science",Text="B.Tech Computer Science",IsChecked=false},
                new CheckBoxListHelper{Value="M.Tech Computer Science",Text="M.Tech Computer Science",IsChecked=false},
                new CheckBoxListHelper{Value="B.Sc Computer Science",Text="B.Sc Computer Science",IsChecked=false},
                new CheckBoxListHelper{Value="M.Sc Computer Science",Text="M.Sc Computer Science",IsChecked=false},
                new CheckBoxListHelper{Value="Bachelor of Computer Applications",Text="Bachelor of Computer Applications",IsChecked=false},
                new CheckBoxListHelper{Value="Master of Computer Applications",Text="Master of Computer Applications",IsChecked=false},
                new CheckBoxListHelper{Value="Full Stack Development Course",Text="Full Stack Development Course",IsChecked=false},
                new CheckBoxListHelper{Value="Diploma in Computer Engineering",Text="Diploma in Computer Engineering",IsChecked=false},
                new CheckBoxListHelper{Value="Other Degree",Text="Other Degree",IsChecked=false}
            };
            return sts;
        }
        public List<CheckBoxListHelperSkills> getQualificationDataSkills()  //wrote as a separate fn for checkboxlist for skills
        {
            List<CheckBoxListHelperSkills> sts = new List<CheckBoxListHelperSkills>()
            {            
                new CheckBoxListHelperSkills{Value="Basic Computer Skills",Text="Basic Computer Skills",IsChecked=false},
                new CheckBoxListHelperSkills{Value="MS Office",Text="MS Office",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Excel",Text="Excel",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Data Entry",Text="Data Entry",IsChecked=false},
                new CheckBoxListHelperSkills{Value="HTML and CSS",Text="HTML and CSS",IsChecked=false},
                 new CheckBoxListHelperSkills{Value="Bootstrap",Text="Bootstrap",IsChecked=false},
                new CheckBoxListHelperSkills{Value="ASP.NET Core",Text="ASP.NET Core",IsChecked=false},
                new CheckBoxListHelperSkills{Value="ASP.NET Core",Text="ASP.NET Core",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Python",Text="Python",IsChecked=false},
                new CheckBoxListHelperSkills{Value="JavaScript",Text="JavaScript",IsChecked=false},            
                new CheckBoxListHelperSkills{Value="Angular",Text="Angular",IsChecked=false},
                new CheckBoxListHelperSkills{Value="React",Text="React",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Express.js",Text="Express.js",IsChecked=false},
                new CheckBoxListHelperSkills{Value="MySQL",Text="MySQL",IsChecked=false},
                new CheckBoxListHelperSkills{Value="MongoDB",Text="MongoDB",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Data Analysis",Text="Data Analysis",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Power BI",Text="Power BI",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Machine Learning",Text="Machine Learning",IsChecked=false}

            };
            return sts;
        }
        public ActionResult EmployeeReg_Click(EmployeeInsert clsobj, HttpPostedFileBase file, FormCollection form)
        {

            if (ModelState.IsValid)
            {
                clsobj.MyFavQual = getQualificationData();
                clsobj.MyFavQualSkills = getQualificationDataSkills();

                if (file.ContentLength > 0)  //fileupload
                {
                    string fname = Path.GetFileName(file.FileName); 
                    var s = Server.MapPath("~/PHS/"); 
                    string pa = Path.Combine(s, fname); 
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~\\PHS", fname); 
                    clsobj.EPhoto = fullpath;
                }
                

                //get and set checkbox value
                var quid = string.Join(",", clsobj.SelectedQual);
                clsobj.Qual = quid;//set

                var quidskills = string.Join(",", clsobj.SelectedQualSkills);
                clsobj.QualSkills = quidskills;//set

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
                dbobj.sp_userinsert(regid, clsobj.EName, clsobj.EAddress, clsobj.EGender, clsobj.EPhoto, clsobj.EMail,clsobj.EPhone, clsobj.Qual, clsobj.QualSkills, clsobj.EExp);
                dbobj.sp_loginsert(regid, clsobj.EUsername, clsobj.Pass, "Employee");
                clsobj.Msg = "Successfully Registered";
                return View("EmployeeReg_Pageload", clsobj); 
            }
            else
            {
                clsobj.MyFavQual = getQualificationData();
                clsobj.MyFavQualSkills = getQualificationDataSkills();
                return View("EmployeeReg_Pageload", clsobj);
            }
            

        }
    }
}
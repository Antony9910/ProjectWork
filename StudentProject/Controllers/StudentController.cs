using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using StudentProject.Models;
using System.Web.Mvc;

namespace StudentProject.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        StudentProjectEntities5 obj = new StudentProjectEntities5();
        public ActionResult User_pageload()
        {
           
            return View();
        }
        public ActionResult InsertClick(InsertStudent objcls)
        {
            if (ModelState.IsValid)
            {
               
                obj.db_students(objcls.userid,objcls.name,objcls.Gender,objcls.Phone, objcls.Email,objcls.Address);
  
                objcls.studentmessage = "Student Data Inserted Successfully";
                return View("User_pageload", objcls);
            }
            else
            {
               
               
                return View("User_pageload", objcls);
            }

        }
        public ActionResult UserHome()
        {
            return View();
        }
    }
}
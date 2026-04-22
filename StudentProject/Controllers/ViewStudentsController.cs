using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using StudentProject.Models;
using System.Web.Mvc;

namespace StudentProject.Controllers
{
    public class ViewStudentsController : Controller
    {
      
        StudentProjectEntities5 obj = new StudentProjectEntities5();
        public ActionResult Student_pageload(string searchName,string searchPhone)
        {
            var data = obj.db_selectStudents(null, null, null, null, null,null)
                  .Select(x => new ViewStudents
                  {
                      student_id=x.student_id,
                      name = x.student_Name,
                      Gender = x.Gender,
                      Phone = x.Phone_Number,
                      Email = x.Email,
                      Address = x.Address
                  }).ToList();

            if (!string.IsNullOrEmpty(searchName))
            {
                data = data.Where(x => x.name.ToLower().Contains(searchName.ToLower())).ToList();
            }
            if (!string.IsNullOrEmpty(searchPhone))
            {
                data = data.Where(x => x.Phone!=null && x.Phone.Contains(searchPhone)).ToList();
            }

            return View(data.ToList());
        }
    }
}
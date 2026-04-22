using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using StudentProject.Models;
using System.Web.Mvc;

namespace StudentProject.Controllers
{
    public class UserLoginController : Controller
    {
        // GET: UserLogin
        StudentProjectEntities5 obj = new StudentProjectEntities5();
        public ActionResult UserLogin_pageload()
        {
            return View();
        }
        public ActionResult Login_click(UserLoginClass obj1)
        {
            if (ModelState.IsValid)
            {
                var countid = obj.db_logincountid(obj1.username, obj1.password).First();
                int Countid = Convert.ToInt32(countid);
                if (Countid == 1)
                {
                    var uid = obj.db_loginid(obj1.username, obj1.password).First();
                    //Session["userid"] = uid;
                    return RedirectToAction("UserHome");
                  
                }
                else
                {
                    ModelState.Clear();
                    obj1.msg = "Invalid Credientials";
                    return View("UserLogin_pageload", obj1);
                }
            }
            return View("UserLogin_pageload", obj1);
        }
        public ActionResult UserHome()
        {
            return View();
        }
    }
}
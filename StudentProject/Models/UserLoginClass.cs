using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentProject.Models
{
    public class UserLoginClass
    {
        public int user_id { set; get; }
        public string username { set; get; }
        public string password { set; get; }

        public string msg { set; get; }

     
    }
}
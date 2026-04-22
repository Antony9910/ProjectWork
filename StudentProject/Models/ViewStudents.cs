using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentProject.Models
{
    public class ViewStudents
    {
        public int student_id { set; get; }
        public string name { set; get; }
        public string Gender { get; set; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public string Address { set; get; }
       
    }
}
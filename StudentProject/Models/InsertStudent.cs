using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace StudentProject.Models
{
    public class InsertStudent
    {
        public int userid { set; get; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string name { set; get; }

        [Required(ErrorMessage = "Please select Gender")]
        public string Gender { get; set; }
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter valid 10-digit phone number")]
        public string Phone { set; get; }
        [Required(ErrorMessage = "Mail is Required!")]
        public string Email { set; get; }
        [Required(ErrorMessage = "Please Enter Correct Address;")]
        public string Address { set; get; }
        [EmailAddress(ErrorMessage = "Enter Correct email")]
        

        public string studentmessage { set; get; }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SC.Feature.Models
{
    public class CareerFormViewModel
    {
        
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
        
        public string MobileNumber { get; set; }
        
        public string Email { get; set; }
        
        public string Experience { get; set; }
        public string Description { get; set; }
        
        public HttpPostedFileBase cv { get; set; }
    }
}
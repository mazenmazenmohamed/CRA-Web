using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class WorkshopsRegisterViewModel
    {
        public Item WorkshopDetail { get; set; }

        public bool SuccessfullyRegistered { get; set; }
        public string WorkshopID { get; set; }
        [Required (ErrorMessage = "First name is required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Email address is required")]
        public string EmailAddress { get; set; }
        [Required(ErrorMessage = "Email Address is required")]
        public string CardNumber { get; set; }
        [Required(ErrorMessage = "Expiration month is required")]
        public int ExpirationMonth { get; set; }
        [Required(ErrorMessage = "Expiration year is required")]
        public int ExpirationYear { get; set; }
        [Required(ErrorMessage = "CV code is required")]
        public string CvCode { get; set; }
        [Required(ErrorMessage = "Name on card is required")]
        public string NameOnCard { get; set; }
        public List<SelectListItem> MonthList { get; set; }
        public List<SelectListItem> YearList { get; set; }
    }
}
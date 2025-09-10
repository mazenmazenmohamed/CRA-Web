using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Models
{
    public class ICTBusiness
    {
    }
    public class CompanyListing : PagedList
    {
        public List<Sitecore.Data.Items.Item> CompaniesListing { get; set; }
        public int Count { get; set; }
        public int Page { get; set; }
    }
    public class ICTRegistrationform
    {
        public HttpPostedFileBase logo { get; set; }
        public string anotherRoleInput { get; set; }
        /// <summary>
        /// name: companyname1
        /// </summary>
        public string companyname1 { get; set; }

        /// <summary>
        /// name: companyname2
        /// dir: rtl
        /// placeholder: Optional
        /// </summary>
        public string companyname2 { get; set; }

        /// <summary>
        /// name: companyregistration
        /// </summary>
        public string companyregistration { get; set; }

        /// <summary>
        /// name: companypermit
        /// </summary>
        public string companypermit { get; set; }

        /// <summary>
        /// name: companywebsite
        /// placeholder: optional
        /// </summary>
        public string companywebsite { get; set; }

        /// <summary>
        /// name: company-email
        /// </summary>
        public string companyemail { get; set; }

        /// <summary>
        /// name: company-phone
        /// </summary>
        public string companyphone { get; set; }

        /// <summary>
        /// name: zone-number
        /// </summary>
        public string zonenumber { get; set; }

        /// <summary>
        /// name: street-name
        /// placeholder: Optional
        /// </summary>
        public string streetname { get; set; }

        /// <summary>
        /// name: street-number
        /// </summary>
        public string streetnumber { get; set; }

        /// <summary>
        /// name: buildingName
        /// placeholder: Optional
        /// </summary>
        public string buildingName { get; set; }

        /// <summary>
        /// name: buildingNumber
        /// </summary>
        public string buildingNumber { get; set; }

        /// <summary>
        /// name: fn
        /// </summary>
        public string fn { get; set; }

        /// <summary>
        /// name: mn
        /// </summary>
        public string mn { get; set; }

        /// <summary>
        /// name: ln
        /// </summary>
        public string ln { get; set; }

        /// <summary>
        /// name: positionOrg
        /// </summary>
        public string positionOrg { get; set; }

        /// <summary>
        /// name: phoneNumOff
        /// placeholder: Optional
        /// </summary>
        public string phoneNumOff { get; set; }

        /// <summary>
        /// name: phoneNumMo
        /// placeholder: Optional
        /// </summary>
        public string phoneNumMo { get; set; }

        /// <summary>
        /// name: phoneNumint
        /// placeholder: Optional
        /// </summary>
        public string phoneNumint { get; set; }
        public string busEmAd { get; set; }
        public bool chkRoleTopManagement { get; set; }
        public bool chkRoleCompanyManagement { get; set; }
        public bool chkRoleICTExecutive { get; set; }
        public bool chkRoleAnotherRelevantRole { get; set; }
        public string[] rdBusinessActivities { get; set; }
        public string[] rdCompanyTypeBasedOnActivities { get; set; }
        public string[] rdFulltimeEmployees { get; set; }
        public string[] rdTypeOfCompany { get; set; }
        public string[] MainCat { get; set; }
        public string[] Category2 { get; set; }
        public string[] Category3 { get; set; }
        public string[] ValueChain { get; set; }
        public string PhysicalAddress { get; set; }

    }
}

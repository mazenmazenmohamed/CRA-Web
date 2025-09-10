using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Models;
using SC.Feature.Repositories;
using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Controllers;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class CareerController : SitecoreController
    {
        public ActionResult CareerForm()
        {
            CareerFormViewModel model = new CareerFormViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult CareerForm(CareerFormViewModel model)
        {
            bool result = false;
            try
            {
                var rootitem = SiteContext.Current.GetRootItem();
                string SendToEmail = rootitem.Fields[Templates.Identity.Fields.SendCareerEmail].Value;
                string SmtpServer = rootitem.Fields[Templates.Identity.Fields.SMTPServer].Value;
                string SmtpPort = rootitem.Fields[Templates.Identity.Fields.SMTPPort].Value;
                bool smtpIsSSL = rootitem.Fields[Templates.Identity.Fields.SMTPIsSSL].IsChecked();
                string smtpuser = rootitem.Fields[Templates.Identity.Fields.SMTPUser].Value;
                string SmtpPassword = rootitem.Fields[Templates.Identity.Fields.SMTPPassword].Value;
                string SendEmailSubject = "Application From" + model.FirstName + " " + model.LastName;

                string SendEmailBody = "<table>";
                SendEmailBody += "<tr><th>First Name</th><td>" + model.FirstName + "</td></tr>";
                SendEmailBody += "<tr><th>Last Name</th><td>" + model.LastName + "</td></tr>";
                SendEmailBody += "<tr><th>Mobile Number</th><td>" + model.MobileNumber + "</td></tr>";
                SendEmailBody += "<tr><th>Email Address</th><td>" + model.Email+ "</td></tr>";
                SendEmailBody += "<tr><th>Experience</th><td>" + model.Experience+ "</td></tr>";
                SendEmailBody += "<tr><th>Description</th><td>" + model.Description + "</td></tr>";
                SendEmailBody += "</table>";
                WebMail.SmtpServer = SmtpServer;

                int smptpostnumber = 0;
                int.TryParse(SmtpPort, out smptpostnumber);
                WebMail.SmtpPort = smptpostnumber;
                WebMail.EnableSsl = smtpIsSSL;
                WebMail.UserName = smtpuser;
                WebMail.Password = SmtpPassword;

                WebMail.Send(to: SendToEmail, subject: SendEmailSubject, body: SendEmailBody, from: model.Email, isBodyHtml: true);
                result = true;
            }
            catch (Exception ex)
            {
               
            }


            return Json(new { status=result.ToString(),Message="Thank You" });
        }

    }
}
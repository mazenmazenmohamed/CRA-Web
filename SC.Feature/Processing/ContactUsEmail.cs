using SC.Common.Extensions;
using SC.Common.Infrastructure;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.Sites;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using System.Reflection;
using System.Web.Helpers;

namespace SC.Feature.Processing
{
    public class ContactUsEmail : Sitecore.ExperienceForms.Processing.Actions.SubmitActionBase<string>
    {
        public ContactUsEmail(ISubmitActionData submitActionData) : base(submitActionData)
        {
        }
        protected override bool TryParse(string value, out string target)
        {
            target = string.Empty;
            return true;
        }
        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            bool result = false;

            try
            {
                var emailTemplate = Sitecore.Context.Database.GetItem(Templates.EmailTemplate.Contact_Us_TemplateId);
                if (emailTemplate != null)
                {
                    var rootitem = SiteContext.Current.GetRootItem();
                    string SendToEmail = rootitem.Fields[Templates.Identity.Fields.AdminEmail].Value;
                    string SmtpServer = rootitem.Fields[Templates.Identity.Fields.SMTPServer].Value;
                    int SmtpPort = (rootitem.Fields[Templates.Identity.Fields.SMTPPort] != null &&!string.IsNullOrWhiteSpace(rootitem.Fields[Templates.Identity.Fields.SMTPPort].Value))  ? System.Convert.ToInt32(rootitem.Fields[Templates.Identity.Fields.SMTPPort].Value) : 0;
                    bool smtpIsSSL = rootitem.Fields[Templates.Identity.Fields.SMTPIsSSL].IsChecked();
                    string smtpuser = rootitem.Fields[Templates.Identity.Fields.SMTPUser].Value;
                    string SmtpPassword = rootitem.Fields[Templates.Identity.Fields.SMTPPassword].Value;
                    string EmailBody = emailTemplate.Fields[Templates.EmailTemplate.Fields.EmailBody].Value;
                    string FromEmail = "";
                    string SendEmailSubject = emailTemplate.Fields[Templates.EmailTemplate.Fields.EmailSubject].Value;
                    foreach (var filed in formSubmitContext.Fields)
                    {
                        EmailBody = EmailBody.Replace("$" + filed.Name + "$", GetValue(filed));
                        SendEmailSubject = SendEmailSubject.Replace("$" + filed.Name + "$", GetValue(filed));
                    }
                    if (string.IsNullOrWhiteSpace(FromEmail))
                    {
                        FromEmail = smtpuser;
                    }

                    //var fromAddress = new MailAddress(smtpuser, smtpuser);

                    //MailAddress toAddress = new MailAddress(SendToEmail, SendToEmail);
                    //var smtp = new SmtpClient
                    //{
                    //    Host = SmtpServer,
                    //    Port = SmtpPort,
                    //    EnableSsl = smtpIsSSL,
                    //    DeliveryMethod = SmtpDeliveryMethod.Network,
                    //    UseDefaultCredentials = false,
                    //    Credentials = new System.Net.NetworkCredential(fromAddress.Address, SmtpPassword)
                    //};
                    //using (var Sendmessage = new MailMessage(fromAddress, toAddress)
                    //{
                    //    Subject = SendEmailSubject,
                    //    Body = EmailBody,
                    //    IsBodyHtml = true
                    //}) smtp.Send(Sendmessage);
                    //result = true;
                    using (MailMessage mail = new MailMessage())
                    {
                        mail.To.Add(SendToEmail);
                        mail.Subject = SendEmailSubject;
                        mail.Body = EmailBody;
                        mail.IsBodyHtml = true;
                        if(!string.IsNullOrWhiteSpace(smtpuser))
                        mail.From = new MailAddress(smtpuser);
                        using (SmtpClient smtp = new SmtpClient())
                        {
                            smtp.Host = SmtpServer;
                            if(SmtpPort!=0)
                            smtp.Port = SmtpPort;
                            try
                            {
                                smtp.Send(mail);
                                result = true;
                            }
                            catch(Exception ex)
                            {
                                Log.Error("Send Email Error", ex);
                                result = false;
                            }
                        }
                       
                    }
                }

            }
            catch (Exception ex)
            {
                result = false;
            }

            return result;
        }
        protected string GetValue(IViewModel postedField)
        {
            Assert.ArgumentNotNull((object)postedField, "postedField");
            IValueField valueField = postedField as IValueField;
            PropertyInfo property = postedField.GetType().GetProperty("Value");
            object obj;
            if (property == null)
            {
                obj = (object)null;
            }
            else
            {
                IViewModel viewModel = postedField;
                obj = property.GetValue((object)viewModel);
            }
            object postedValue = obj;
            if (postedValue == null)
                return string.Empty;
            string parsedValue = ParseFieldValue(postedValue);

            return parsedValue;
        }

        protected static string ParseFieldValue(object postedValue)
        {
            Assert.ArgumentNotNull(postedValue, "postedValue");
            List<string> list = new List<string>();
            IList secondList = postedValue as IList;
            if (secondList != null)
            {
                foreach (object obj in (IEnumerable)secondList)
                    list.Add(obj.ToString());
            }
            else
                list.Add(postedValue.ToString());
            return string.Join(",", (IEnumerable<string>)list);
        }


    }
}
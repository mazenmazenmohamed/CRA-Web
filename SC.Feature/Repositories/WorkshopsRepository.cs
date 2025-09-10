using SC.Common;
using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace SC.Feature.Repositories
{
    [Service(typeof(IWorkshopsRepository))]
    public class WorkshopsRepository : IWorkshopsRepository
    {
        public List<Item> GetTopWorkshopSession(Item root)
        {
            List<Item> result = new List<Item>();

            var getworkshopfilter = root.Children.Where(x => x.Fields[Templates.WorkshopsSession.Fields.ShowInHome].IsChecked() && x.Fields[Templates.WorkshopsSession.Fields.WorkshopFromDate].HasValue).OrderByDescending(o => o.Fields[Templates.WorkshopsSession.Fields.WorkshopFromDate].GetDateTime());
            if (getworkshopfilter != null)
                result = getworkshopfilter.ToList();
            return result;
        }

        public List<Item> GetActiveWorkshopSession(Item root)
        {
            List<Item> result = new List<Item>();
            DateTime today = DateTime.Today;
            var getworkshopfilter = root.Children.Where(x => x.Fields[Templates.WorkshopsSession.Fields.WorkshopToDate].GetDateTime() >= today).OrderByDescending(o => o.Fields[Templates.WorkshopsSession.Fields.WorkshopFromDate].GetDateTime());
            if (getworkshopfilter != null)
                result = getworkshopfilter.ToList();
            return result;
        }
        public WorkshopsRegisterViewModel GetworkshopsRegisterModel(string workshopId)
        {
            WorkshopsRegisterViewModel model = new WorkshopsRegisterViewModel();
            Sitecore.Data.Database webDB = Sitecore.Configuration.Factory.GetDatabase("web");
            model.WorkshopDetail = webDB.GetItem(new ID(workshopId));
            model.WorkshopID = workshopId;
            model.MonthList = new List<System.Web.Mvc.SelectListItem>();
            model.MonthList.Add(new System.Web.Mvc.SelectListItem() { Text = "Month", Value = "0" });
            for (int i = 1; i <= 12; i++)
            {
                model.MonthList.Add(new System.Web.Mvc.SelectListItem() { Text = i.ToString().Length <= 1 ? "0" + i.ToString() : i.ToString(), Value = i.ToString() });
            }
            model.YearList = new List<System.Web.Mvc.SelectListItem>();
            int startYear = DateTime.Now.Year;
            int endYear = DateTime.Now.Year + 5;
            model.YearList.Add(new System.Web.Mvc.SelectListItem() { Text = "Year", Value = "0" });
            for (int i = startYear; i <= endYear; i++)
            {
                model.YearList.Add(new System.Web.Mvc.SelectListItem() { Text = i.ToString(), Value = i.ToString() });
            }
            return model;

        }

        public WorkshopsRegisterViewModel WorkshopsRegister(WorkshopsRegisterViewModel model)
        {
            Sitecore.Data.Database webDB = Sitecore.Configuration.Factory.GetDatabase("web");
            model.WorkshopDetail = webDB.GetItem(new ID(model.WorkshopID));
            if (paynow(model))
            {

                model = this.GetworkshopsRegisterModel(model.WorkshopID);
                model.SuccessfullyRegistered = true;

            }
            else
            {
                model = this.GetworkshopsRegisterModel(model.WorkshopID);
                model.SuccessfullyRegistered = false;
            }
            return model;
        }

        private bool paynow(WorkshopsRegisterViewModel model)
        {
            try
            {
                String post_url = "https://test.authorize.net/gateway/transact.dll";
                Dictionary<string, string> post_values = new Dictionary<string, string>();
                post_values.Add("x_login", "48sM8H6z9");
                post_values.Add("x_tran_key", "72aDd9h4Q45RvECj");
                post_values.Add("x_delim_data", "TRUE");
                post_values.Add("x_delim_char", "|");
                post_values.Add("x_relay_response", "FALSE");
                post_values.Add("x_test_request", "FALSE");

                post_values.Add("x_type", "AUTH_CAPTURE");
                post_values.Add("x_method", "CC");
                post_values.Add("x_card_num", model.CardNumber); //"4007000000027"

                post_values.Add("x_card_code", model.CvCode); //"027"
                string data = model.ExpirationMonth.ToString() + model.ExpirationYear.ToString(); //"0115"
                post_values.Add("x_exp_date", data);

                post_values.Add("x_amount", model.WorkshopDetail.Fields[Templates.WorkshopsSession.Fields.WorkshopFees].Value);
                post_values.Add("x_description", "00001");


                post_values.Add("x_first_name", model.FirstName);
                post_values.Add("x_last_name", model.LastName);



                String post_string = "";
                foreach (KeyValuePair<string, string> post_value in post_values)
                {
                    post_string += post_value.Key + "=" + HttpUtility.UrlEncode(post_value.Value);
                }
                post_string = post_string.TrimEnd('&');


                HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(post_url);
                objRequest.Method = "POST";
                objRequest.ContentLength = post_string.Length;
                objRequest.ContentType = post_url;

                StreamWriter myWriter = null;
                myWriter = new StreamWriter(objRequest.GetRequestStream());
                myWriter.Write(post_string);
                myWriter.Close();
                String post_response;
                HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
                using (StreamReader responseStream = new StreamReader(objResponse.GetResponseStream()))
                {
                    post_response = responseStream.ReadToEnd();
                    responseStream.Close();
                }
                string[] details = post_response.Split('|');

                bool isvalid = false;
                try
                {
                    if (details.Count() < 30)
                    {
                        if (details[3].Contains("This transaction has been approved"))
                        {
                            isvalid = true;

                        }
                        else
                        {
                            isvalid = false;
                        }
                    }
                }catch(Exception ex)
                {

                }

                if (isvalid)
                {
                    SaveWorkShopRegisterInSitecore(model, "Credit", post_response);
                    return true;
                }
                else
                {
                    SaveWorkShopRegisterInSitecore(model, "error", post_response);
                    return false;
                }
            }
            catch (Exception ex)
            {

                SaveWorkShopRegisterInSitecore(model, "error", ex.Message);
                return false;
            }
        }

        private bool SaveWorkShopRegisterInSitecore(WorkshopsRegisterViewModel model, string status, string PaymentGetwayMessage)
        {
            bool result = false;
            try
            {
                using (new Sitecore.SecurityModel.SecurityDisabler())
                {
                    Sitecore.Data.Database masterDB = Sitecore.Configuration.Factory.GetDatabase("web");
                    Sitecore.Data.Items.Item MessageFolder = masterDB.GetItem("/sitecore/content/EDI/Global/Workshop Registation");
                    Sitecore.Data.Items.TemplateItem MessageTemplate = masterDB.GetTemplate(Templates.WorkshopsSessionRegistration.ID);
                    string itemname = model.WorkshopDetail.Name + "_" + DateTime.Now.ToShortTimeString().Replace("/", "").Replace("-", "").Replace(" ", "").Replace(":", "");
                    Sitecore.Data.Items.Item NewRegister = MessageFolder.Add(itemname, MessageTemplate);
                    NewRegister.Editing.BeginEdit();
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.Firstname] = model.FirstName;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.Lastname] = model.LastName;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.SessionName] = model.WorkshopDetail.Fields[Templates.WorkshopsSession.Fields.WorkshopTitle].Value;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.SessionAmount] = model.WorkshopDetail.Fields[Templates.WorkshopsSession.Fields.WorkshopFees].Value;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.Emailaddress] = model.EmailAddress;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.PaymentStatus] = status;
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.RegisterDate] = DateUtil.ToIsoDate(DateTime.Now);
                    NewRegister[Templates.WorkshopsSessionRegistration.Fields.PaymentGatewayMessage] = PaymentGetwayMessage;
                    NewRegister.Editing.EndEdit();
                }
                result = true;
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }
    }
}
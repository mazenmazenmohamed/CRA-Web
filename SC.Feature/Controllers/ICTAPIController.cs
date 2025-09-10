using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.IO;
using Sitecore.Diagnostics;
using Sitecore.Sites;
using System.Net.Mail;
using SC.Common.Infrastructure;
using SC.Common.Extensions;

namespace SC.Feature.Controllers
{
    public class ICTAPIController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _tenantId;
        private static string _accessToken;
        private static DateTime _tokenExpiration;

        public ICTAPIController()
        {
            _httpClient = new HttpClient();
            _apiUrl = ConfigurationManager.AppSettings["ApiUrl"];
            _clientId = ConfigurationManager.AppSettings["AzureAd:ClientId"];
            _clientSecret = ConfigurationManager.AppSettings["AzureAd:ClientSecret"];
            _tenantId = ConfigurationManager.AppSettings["AzureAd:TenantId"];
        }

        private async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiration > DateTime.UtcNow)
            {
                return _accessToken; // Use cached token if it's still valid
            }

            var requestBody = new Dictionary<string, string>
        {
            { "grant_type", "client_credentials" },
            { "client_id", _clientId },
            { "client_secret", _clientSecret },
            { "resource", _apiUrl }
        };

            var content = new FormUrlEncodedContent(requestBody);
            var response = await _httpClient.PostAsync($"https://login.microsoftonline.com/{_tenantId}/oauth2/token", content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to retrieve access token.");
            }

            var result = await response.Content.ReadAsStringAsync();
            dynamic tokenResponse = JsonConvert.DeserializeObject(result);
            _accessToken = tokenResponse.access_token;
            _tokenExpiration = DateTime.UtcNow.AddSeconds((int)tokenResponse.expires_in - 60); // Subtracting 60 seconds as buffer

            return _accessToken;
        }

        public async Task<ActionResult> GetAllRequestsByCrQid(string crNumber, string qid)
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations?$filter=(cra_commercialregistrationnumber eq '{crNumber}' and cra_qid eq '{qid}')";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to retrieve company registration requests.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        [HttpPost]
        public async Task<ActionResult> CreateCompanyRegistration(object requestPayload)
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations";
            var content = new StringContent(JsonConvert.SerializeObject(requestPayload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to create company registration.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        [HttpPatch]
        public async Task<ActionResult> EditCompanyRegistration(string id, object requestPayload)
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations({id})";
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), url)
            {
                Content = new StringContent(JsonConvert.SerializeObject(requestPayload), Encoding.UTF8, "application/json")
            };

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to update company registration.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
        //[HttpPost]
        //public async Task<ActionResult> SubmitCompanyRegistration(CompanyRegistrationRequest registrationData)
        //{
        //    try
        //    {
        //        var token = await GetAccessTokenAsync();
        //        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //        _httpClient.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
        //        _httpClient.DefaultRequestHeaders.Add("OData-Version", "4.0");
        //        _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

        //        var payload = new Dictionary<string, object>();

        //        // Static CRM Identifiers
        //        payload["cra_source"] = 769940001;
        //        if (Request.QueryString["registrationId"] != "")
        //            payload["cra_requesttype"] = 769940001;
        //        else
        //            payload["cra_requesttype"] = 769940000;

        //        // Company Details
        //        payload["cra_companynameen"] = registrationData.companyName;
        //        payload["cra_companynamear"] = registrationData.companyNameAr;
        //        payload["cra_commercialregistrationnumber"] = registrationData.crNumber;
        //        payload["cra_commercialpermitnumber"] = registrationData.commercialPermitNumber;
        //        payload["cra_companyemailaddress"] = registrationData.email;
        //        payload["cra_companyphonenumber"] = registrationData.mobile;
        //        payload["cra_companywebsite"] = registrationData.website;
        //        payload["cra_officeaddress"] = registrationData.address;
        //        payload["cra_buildingname"] = registrationData.buildingName;
        //        payload["cra_buildingnumber"] = registrationData.buildingNumber;
        //        payload["cra_streetname"] = registrationData.streetName;
        //        payload["cra_streetnumber"] = registrationData.streetNumber;
        //        payload["cra_zonenumber"] = registrationData.zoneNumber;

        //        // Respondent Contact Details
        //        payload["cra_firstname"] = registrationData.fn;
        //        payload["cra_middlename"] = registrationData.mn;
        //        payload["cra_lastname"] = registrationData.ln;
        //        payload["cra_qid"] = registrationData.qid;
        //        payload["cra_designation"] = registrationData.designation;
        //        payload["cra_mobilephonenumber"] = registrationData.respondentMobile;
        //        payload["cra_officephonenumber"] = registrationData.respondentOfficePhone;
        //        payload["cra_internationalphonenumber"] = registrationData.respondentInternationalPhone;
        //        payload["cra_businessemail"] = registrationData.respondentEmail;

        //        // Business Roles
        //        if (registrationData.businessRoles != null)
        //        {
        //            payload["cra_ictbusinessrole"] = string.Join(",", registrationData.businessRoles);
        //        }

        //        payload["cra_otherictbusinessrole"] = registrationData.otherBusinessRole;

        //        // Company Profile
        //        payload["cra_scopeofbusinessactivities"] = registrationData.scopeOfBusinessActivity;
        //        payload["cra_companytype"] = registrationData.companyTypeId;
        //        payload["cra_fteinqatar"] = registrationData.numberOfEmployees;

        //        if (registrationData.companyTechnologyIds != null)
        //        {
        //            payload["cra_technologycategory"] = string.Join(",", registrationData.companyTechnologyIds);
        //        }

        //        // Segments
        //        if (registrationData.segmentIds != null)
        //        {
        //            var formattedSegments = registrationData.segmentIds.Select(x => "'{" + x + "}'");
        //            payload["cra_zz_devictsegmentfiltering"] = string.Join(",", formattedSegments);
        //        }

        //        // Business Service Categories
        //        if (registrationData.category2Ids != null)
        //        {
        //            var formattedCategories = registrationData.category2Ids.Select(x => "'{" + x + "}'");
        //            payload["cra_zz_devictbusinessservicecategoryfiltering"] = string.Join(",", formattedCategories);
        //        }

        //        // Business Activities
        //        if (registrationData.businessActivityIds != null)
        //        {
        //            var formattedActivities = registrationData.businessActivityIds.Select(x => "'{" + x + "}'");
        //            payload["cra_zz_devictbusinessactivity"] = string.Join(",", formattedActivities);
        //        }

        //        var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations";
        //        var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
        //        var response = await _httpClient.PostAsync(url, content);

        //        var resultContent = await response.Content.ReadAsStringAsync();

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            // Try to read error message from CRM response
        //            string errorMessage = "Failed to create company registration.";

        //            try
        //            {
        //                dynamic errorResponse = JsonConvert.DeserializeObject(resultContent);
        //                if (errorResponse != null && errorResponse.error != null && errorResponse.error.message != null)
        //                {
        //                    errorMessage = errorResponse.error.message;
        //                }
        //            }
        //            catch
        //            {
        //                // fallback if parsing error happens
        //            }

        //            // Return 400 + the error message
        //            return Content(errorMessage, "application/json");

        //        }

        //        return Content(resultContent, "application/json");
        //    }
        //    catch (Exception ex)
        //    {
        //        return new HttpStatusCodeResult(500, ex.Message);
        //    }
        //}

        [HttpPost]
        public async Task<ActionResult> SubmitCompanyRegistration(CompanyRegistrationRequest registrationData)
        {
            try
            {
                var token = await GetAccessTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
                _httpClient.DefaultRequestHeaders.Add("OData-Version", "4.0");
                _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

                var payload = new Dictionary<string, object>();
                string registrationId = Request.QueryString["registrationId"];
                if (registrationId == "null")
                    payload["cra_source"] = 769940001;

                if (registrationId == "null")
                    payload["cra_requesttype"] = 769940000; // New
        

                // Company Details
                payload["cra_companynameen"] = registrationData.companyName;
                payload["cra_companynamear"] = registrationData.companyNameAr;
                payload["cra_commercialregistrationnumber"] = registrationData.crNumber;
                payload["cra_commercialpermitnumber"] = registrationData.commercialPermitNumber;
                payload["cra_companyemailaddress"] = registrationData.email;
                payload["cra_companyphonenumber"] = registrationData.mobile;
                payload["cra_companywebsite"] = registrationData.website;
                payload["cra_officeaddress"] = registrationData.address;
                payload["cra_buildingname"] = registrationData.buildingName;
                payload["cra_buildingnumber"] = registrationData.buildingNumber;
                payload["cra_streetname"] = registrationData.streetName;
                payload["cra_streetnumber"] = registrationData.streetNumber;
                payload["cra_zonenumber"] = registrationData.zoneNumber;

                // Respondent Contact Details
                payload["cra_firstname"] = registrationData.fn;
                payload["cra_middlename"] = registrationData.mn;
                payload["cra_lastname"] = registrationData.ln;
                payload["cra_qid"] = registrationData.qid;
                payload["cra_designation"] = registrationData.designation;
                payload["cra_mobilephonenumber"] = registrationData.respondentMobile;
                payload["cra_officephonenumber"] = registrationData.respondentOfficePhone;
                payload["cra_internationalphonenumber"] = registrationData.respondentInternationalPhone;
                payload["cra_businessemail"] = registrationData.respondentEmail;

                // Business Roles
                if (registrationData.businessRoles != null)
                    payload["cra_ictbusinessrole"] = string.Join(",", registrationData.businessRoles);

                payload["cra_otherictbusinessrole"] = registrationData.otherBusinessRole;

                // Company Profile
                payload["cra_scopeofbusinessactivities"] = registrationData.scopeOfBusinessActivity;
                payload["cra_companytype"] = registrationData.companyTypeId;
                payload["cra_fteinqatar"] = registrationData.numberOfEmployees;

                if (registrationData.companyTechnologyIds != null)
                    payload["cra_technologycategory"] = string.Join(",", registrationData.companyTechnologyIds);

                if (registrationData.segmentIds != null)
                {
                    var formattedSegments = registrationData.segmentIds.Select(x => $"'{{{x}}}'");
                    payload["cra_zz_devictsegmentfiltering"] = string.Join(",", formattedSegments);
                }

                if (registrationData.category2Ids != null)
                {
                    var formattedCategories = registrationData.category2Ids.Select(x => $"'{{{x}}}'");
                    payload["cra_zz_devictbusinessservicecategoryfiltering"] = string.Join(",", formattedCategories);
                }

                if (registrationData.businessActivityIds != null)
                {
                    var formattedActivities = registrationData.businessActivityIds.Select(x => $"'{{{x}}}'");
                    payload["cra_zz_devictbusinessactivity"] = string.Join(",", formattedActivities);
                }

                // Determine if this is Create or Update
                var jsonContent = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                HttpResponseMessage response;
                string url;

                if (registrationId != "null")
                {
                    url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations({registrationId})";
                    var request = new HttpRequestMessage(new HttpMethod("PATCH"), url) { Content = jsonContent };
                    response = await _httpClient.SendAsync(request);
                }
                else
                {
                    url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations";
                    response = await _httpClient.PostAsync(url, jsonContent);
                }

                var resultContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage = "Failed to save company registration.";
                    try
                    {
                        dynamic error = JsonConvert.DeserializeObject(resultContent);
                        if (error?.error?.message != null)
                            errorMessage = error.error.message;
                    }
                    catch { }

                    return Content(errorMessage, "application/json");
                }

                return Content(resultContent, "application/json");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateValueChain()
        {
            try
            {
                // Read raw JSON body
                Request.InputStream.Position = 0;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    string body = await reader.ReadToEndAsync();
                    var valueChains = JsonConvert.DeserializeObject<JArray>(body);

                    var token = await GetAccessTokenAsync();
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    _httpClient.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
                    _httpClient.DefaultRequestHeaders.Add("OData-Version", "4.0");
                    _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

                    var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrationvaluechains";

                    // Store all successfully created records
                    var createdValueChains = new JArray();

                    foreach (var item in valueChains)
                    {
                        var json = item.ToString(Formatting.None);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var response = await _httpClient.PostAsync(url, content);
                        var result = await response.Content.ReadAsStringAsync();

                        if (!response.IsSuccessStatusCode)
                        {
                            string errorMessage = "Failed to create a value chain.";

                            try
                            {
                                dynamic errorResponse = JsonConvert.DeserializeObject(result);
                                if (errorResponse?.error?.message != null)
                                    errorMessage = errorResponse.error.message;
                            }
                            catch { }

                            return Json(new { success = false, message = errorMessage }, JsonRequestBehavior.AllowGet);
                        }

                        // Add the created record's response to the list
                        createdValueChains.Add(JObject.Parse(result));
                    }

                    // Return the full list of created value chains as JSON
                    return Content(createdValueChains.ToString(), "application/json");
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> UpdateValueChain(string id, string valueChain, string registrationId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(valueChain) || string.IsNullOrWhiteSpace(registrationId))
                return new HttpStatusCodeResult(400, "Value chain ID, registration ID, and data are required.");

            try
            {
                var token = await GetAccessTokenAsync();
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
                _httpClient.DefaultRequestHeaders.Add("OData-Version", "4.0");
                _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

                // 1. Update the value chain record
                var valueChainPayload = new JObject
        {
            { "cra_valuechain", valueChain }
        };

                var valueChainUrl = $"{_apiUrl}/api/data/v9.2/cra_companyregistrationvaluechains({id})";
                var valueChainContent = new StringContent(valueChainPayload.ToString(), Encoding.UTF8, "application/json");
                var valueChainRequest = new HttpRequestMessage(new HttpMethod("PATCH"), valueChainUrl) { Content = valueChainContent };
                var valueChainResponse = await _httpClient.SendAsync(valueChainRequest);
                var valueChainResult = await valueChainResponse.Content.ReadAsStringAsync();

                if (!valueChainResponse.IsSuccessStatusCode)
                {
                    string errorMessage = "Failed to update value chain.";

                    try
                    {
                        dynamic error = JsonConvert.DeserializeObject(valueChainResult);
                        if (error?.error?.message != null)
                            errorMessage = error.error.message;
                    }
                    catch { }

                    return Json(new { success = false, message = errorMessage }, JsonRequestBehavior.AllowGet);
                }

                // 2. Mark the related registration as submitted
                var registrationPayload = new JObject
        {
            { "cra_issubmitted", true }
        };

                var registrationUrl = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations({registrationId})";
                var registrationContent = new StringContent(registrationPayload.ToString(), Encoding.UTF8, "application/json");
                var registrationRequest = new HttpRequestMessage(new HttpMethod("PATCH"), registrationUrl) { Content = registrationContent };
                var registrationResponse = await _httpClient.SendAsync(registrationRequest);
                var registrationResult = await registrationResponse.Content.ReadAsStringAsync();

                if (!registrationResponse.IsSuccessStatusCode)
                {
                    string errorMessage = "Failed to mark registration as submitted.";

                    try
                    {
                        dynamic error = JsonConvert.DeserializeObject(registrationResult);
                        if (error?.error?.message != null)
                            errorMessage = error.error.message;
                    }
                    catch { }

                    return Json(new { success = false, message = errorMessage }, JsonRequestBehavior.AllowGet);
                }

                // 3. Final redirect
                string referenceNumber = "REF-" + new Random().Next(100000).ToString("D5");
                return Json(new { success = true, message = "/Services/ICT-Business/ICT-Business-Registration-Form?success=true&refnumber=" + referenceNumber }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ListRegistrationsByQid(string qid)
        {
            if (string.IsNullOrWhiteSpace(qid))
                return Json(new { success = false, message = "Missing QID." }, JsonRequestBehavior.AllowGet);

            try
            {
                var token = await GetAccessTokenAsync();

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                _httpClient.DefaultRequestHeaders.Add("OData-MaxVersion", "4.0");
                _httpClient.DefaultRequestHeaders.Add("OData-Version", "4.0");
                _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

                string url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations" +
                             $"?$select=cra_companynameen,cra_firstname,cra_lastname,cra_companyregistrationid,statuscode" +
                             $"&$filter=cra_qid eq '{qid}' and statuscode ne 769940004" +
                             $"&$count=true";

                var response = await _httpClient.GetAsync(url);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    dynamic error = JsonConvert.DeserializeObject(result);
                    return Json(new { success = false, message = error?.error?.message ?? "CRM error." }, JsonRequestBehavior.AllowGet);
                }

                return Content(result, "application/json");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }
        public async Task<ActionResult> GetRegistrationById(string registrationId)
        {
            if (string.IsNullOrWhiteSpace(registrationId))
                return new HttpStatusCodeResult(400, "Missing registration ID.");

            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=*,return=representation");

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrations?$select=cra_referenceid,cra_submittedon,cra_source,cra_requesttype,cra_companynameen,cra_companynamear,cra_commercialregistrationnumber,cra_commercialpermitnumber,cra_companyemailaddress,cra_companyphonenumber,cra_companywebsite,cra_officeaddress,cra_buildingname,cra_buildingnumber,cra_streetname,cra_streetnumber,cra_zonenumber,cra_firstname,cra_middlename,cra_lastname,cra_qid,cra_designation,cra_mobilephonenumber,cra_officephonenumber,cra_internationalphonenumber,cra_businessemail,cra_ictbusinessrole,cra_otherictbusinessrole,cra_scopeofbusinessactivities,cra_companytype,cra_fteinqatar,cra_technologycategory,cra_zz_devictsegmentfiltering,cra_zz_devictbusinessservicecategoryfiltering,cra_zz_devictbusinessactivity&$orderby=modifiedon desc&$filter=(cra_companyregistrationid eq {registrationId})&$top=1";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return new HttpStatusCodeResult(400, "Failed to retrieve registration.");

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        public bool SendEmail(string CompanyName, string RefNumber)
        {
            bool result = false;

            try
            {
                var emailTemplate = Sitecore.Context.Database.GetItem("{F4A0AAB9-7734-4FC0-86DF-4F3CCA2E737B}");
                if (emailTemplate != null)
                {
                    var rootitem = SiteContext.Current.GetRootItem();
                    string SendToEmail = emailTemplate.Fields[Templates.EmailTemplate.Fields.SendEmailTo].Value;
                    string SmtpServer = rootitem.Fields[Templates.Identity.Fields.SMTPServer].Value;
                    int SmtpPort = (rootitem.Fields[Templates.Identity.Fields.SMTPPort] != null && !string.IsNullOrWhiteSpace(rootitem.Fields[Templates.Identity.Fields.SMTPPort].Value)) ? System.Convert.ToInt32(rootitem.Fields[Templates.Identity.Fields.SMTPPort].Value) : 0;
                    bool smtpIsSSL = rootitem.Fields[Templates.Identity.Fields.SMTPIsSSL].IsChecked();
                    string smtpuser = rootitem.Fields[Templates.Identity.Fields.SMTPUser].Value;
                    string SmtpPassword = rootitem.Fields[Templates.Identity.Fields.SMTPPassword].Value;
                    string EmailBody = emailTemplate.Fields[Templates.EmailTemplate.Fields.EmailBody].Value;
                    string FromEmail = "";
                    string SendEmailSubject = emailTemplate.Fields[Templates.EmailTemplate.Fields.EmailSubject].Value;
                    EmailBody = EmailBody.Replace("$CompanyName$", CompanyName).Replace("$ReferenceNumber$", RefNumber);
                    if (string.IsNullOrWhiteSpace(FromEmail))
                    {
                        FromEmail = smtpuser;
                    }


                    using (MailMessage mail = new MailMessage())
                    {
                        mail.To.Add(SendToEmail);
                        mail.Subject = SendEmailSubject;
                        mail.Body = EmailBody;
                        mail.IsBodyHtml = true;
                        if (!string.IsNullOrWhiteSpace(smtpuser))
                            mail.From = new MailAddress(smtpuser);
                        using (SmtpClient smtp = new SmtpClient())
                        {
                            if (SmtpPassword != "")
                            {
                                smtp.Credentials = new System.Net.NetworkCredential(smtpuser, SmtpPassword);
                            }
                            smtp.Host = SmtpServer;
                            smtp.EnableSsl = smtpIsSSL;
                            if (SmtpPort != 0)
                                smtp.Port = SmtpPort;
                            try
                            {
                                smtp.Send(mail);
                                result = true;
                            }
                            catch (Exception ex)
                            {
                                Log.Error("Send Email Error", ex);
                                result = false;
                                Response.Redirect("~/Services/ICT-Business/ICT-Business-Registration-Form?success=true&refnumber=" + RefNumber + "&ex=" + ex.Message);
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


        public async Task<ActionResult> GetGeneralMasterData()
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_ictvaluemasters";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to retrieve master data.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
        public async Task<ActionResult> GetCategoryMasterData()
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_ictbusinessactivities?$select=cra_ictbusinessactivityid,cra_activitynameen,cra_activitynamear,cra_technologycategory,cra_activitydescriptionen,cra_activitydescriptionar&$expand=cra_ICTBusinessServiceCategoryId($select=cra_ictbusinessservicecategoryid,cra_servicenameen,cra_servicenamear,cra_servicedescriptionen,cra_servicedescriptionar,cra_technologycategory),cra_ICTSegmentId($select=cra_ictsegmentid,cra_segmentnameen,cra_segmentnamear,cra_segmentdescriptionen,cra_segmentdescriptionar,cra_technologycategory)&$count=true";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to retrieve category master data.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
        public async Task<ActionResult> GetValueChainMasterData()
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            _httpClient.DefaultRequestHeaders.Add("Prefer", "odata.include-annotations=\"OData.Community.Display.V1.FormattedValue\"");

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrationvaluechains?$select=_cra_companyregistrationid_value,_cra_ictbusinessactivityid_value,_cra_ictbusinessservicecategoryid_value,_cra_ictsegmentid_value,cra_valuechain&$filter=_cra_companyregistrationid_value eq 634c5eee-fa1a-47fc-8b9e-853defb8a153&$count=true";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to retrieve category master data.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }

        public async Task<ActionResult> GetAllValueChains()
        {
            var token = await GetAccessTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var url = $"{_apiUrl}/api/data/v9.2/cra_companyregistrationvaluechains";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                return new HttpStatusCodeResult(400, "Failed to retrieve value chain data.");
            }

            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
    }
    public class CompanyRegistrationRequest
    {
        // Company Details
        public string companyName { get; set; }
        public string companyNameAr { get; set; }
        public string crNumber { get; set; }
        public string commercialPermitNumber { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
        public string website { get; set; }
        public string address { get; set; }
        public string buildingName { get; set; }
        public string buildingNumber { get; set; }
        public string streetName { get; set; }
        public string streetNumber { get; set; }
        public string zoneNumber { get; set; }

        // Respondent Contact Details
        public string fn { get; set; }
        public string mn { get; set; }
        public string ln { get; set; }
        public string qid { get; set; }
        public string designation { get; set; }
        public string respondentMobile { get; set; }
        public string respondentOfficePhone { get; set; }
        public string respondentInternationalPhone { get; set; }
        public string respondentEmail { get; set; }

        // Business Roles
        public List<string> businessRoles { get; set; }
        public string otherBusinessRole { get; set; }

        // Company Profile
        public int? scopeOfBusinessActivity { get; set; }
        public int? companyTypeId { get; set; }
        public int? numberOfEmployees { get; set; }
        public List<string> companyTechnologyIds { get; set; }

        // Segments / Categories / Activities
        public List<string> segmentIds { get; set; }
        public List<string> category2Ids { get; set; }
        public List<string> businessActivityIds { get; set; }
    }
    public class ValueChainRequest
    {
        [JsonProperty("cra_CompanyRegistrationId@odata.bind")]
        public string CompanyRegistrationBind { get; set; }

        [JsonProperty("cra_ICTSegmentId@odata.bind")]
        public string SegmentBind { get; set; }

        [JsonProperty("cra_ICTBusinessServiceCategoryId@odata.bind")]
        public string ServiceCategoryBind { get; set; }

        [JsonProperty("cra_ICTBusinessActivityId@odata.bind")]
        public string ActivityBind { get; set; }

        [JsonProperty("cra_valuechain")]
        public string ValueChain { get; set; }
    }


}
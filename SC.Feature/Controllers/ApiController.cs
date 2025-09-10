using SC.Feature.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.Helpers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Sitecore.ContentSearch.Linq.Nodes;
using System.Web.UI.WebControls.WebParts;
using Sitecore.Diagnostics;
using Sitecore.Configuration;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Data;
using Sitecore.Globalization;
using Sitecore.Resources.Media;
using Sitecore.SecurityModel;
using Sitecore.ExperienceForms.Processing;
using Sitecore.Sites;
using System.Net.Mail;
using SC.Common.Infrastructure;
using SC.Common.Extensions;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace SC.Feature.Controllers
{
    public class Complaint
    {
        public int? callerChannel { get; set; }
        public int? serviceAccountType { get; set; }
        public string customerId { get; set; }
        public int? origin { get; set; }
        public int? customerType { get; set; }
        public int? ticketType { get; set; }
        public int? telecomServiceType { get; set; }
        public int? serviceStatus { get; set; }
        public string problemType { get; set; }
        public int? serviceProvider { get; set; }
        public string affectedNumber { get; set; }
        public int? spComplaintStatus { get; set; }
        public string spDateOfComplaint { get; set; }
        public string dateOfApplicationSubmission { get; set; }
        public string spComplaintReferenceNumber { get; set; }
        public int? spComplaintChannel { get; set; }
        public string problemSummary { get; set; }
        public string contactNumber { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string crNumber { get; set; }
        public string specialNeedsRegistrationNumber { get; set; }
        public int? didTheCustomerComplaintToTheServiceProvider { get; set; }
        public string corporateName { get; set; }
        public string email { get; set; }
        public bool specialNeedsCustomer { get; set; }
        public string callerNumber { get; set; }
    }
    public class DomainComplaint
    {
        public int? serviceAccountType { get; set; }
        public string customerId { get; set; }
        public int? origin { get; set; }
        public int? customerType { get; set; }
        public int? ticketType { get; set; }
        public string problemType { get; set; }
        public string problemSummary { get; set; }
        public string contactNumber { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string crNumber { get; set; }
        public string corporateName { get; set; }

        public string email { get; set; }
        public int? callerChannel { get; set; }

    }
    public class PostalComplaint
    {
        public string crNumber { get; set; }
        public string corporateName { get; set; }
        public int? customerType { get; set; }
        public int? didTheCustomerComplaintToTheServiceProvider { get; set; }
        public int? callerChannel { get; set; }
        public string callerNumber { get; set; }
        public string postalServiceProviderCode { get; set; }
        public string issueCode { get; set; }
        public int? specialNeedsRegistrationNumber { get; set; }
        public string shipmentSourceCountryCode { get; set; }
        public string shipmentTrackingNumber { get; set; }
        public bool specialNeedsCustomer { get; set; }
        public int? spComplaintStatus { get; set; }
        public string spDateOfComplaint { get; set; }
        public int? spComplaintChannel { get; set; }
        public string spComplaintReferenceNumber { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int? serviceAccountType { get; set; }
        public int? ticketType { get; set; }
        public string problemType { get; set; }
        public string contactNumber { get; set; }
        public string email { get; set; }
        public string customerId { get; set; }
        public string problemSummary { get; set; }
    }

    public class Ticket
    {
        public string TicketNumber { get; set; }
        public string ticketNumber { get; set; }
        public string subject { get; set; }
        public string body { get; set; }
        public int source { get; set; }

        public string Message { get; set; }
        public string file { get; set; }
        public string RequiredDocumentId { get; set; }
        public Attachment Attachment { get; set; }
    }
    public class Attachment
    {
        public string TicketID { get; set; }
        public string FileName { get; set; }
        public string FileDescription { get; set; }

        public string FileBase64 { get; set; }
        public string FileExtension { get; set; }
        public int[] file { get; set; }
        public string type { get; set; }
    }
    public class Customer
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string ContactNumber { get; set; }
        public int? CustomerType { get; set; }
        public int? CustomerIdType { get; set; }
        public string CustomerId { get; set; }
        public bool? IsSpecialNeedsCustomer { get; set; }
        public string SpecialNeedsRegistrationNumber { get; set; }
        public int? PreferredLanguage { get; set; }
    }
    public class ApiController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly cra_WebEntities _dbContext = new cra_WebEntities();

        HttpClient client = new HttpClient();
        public JsonResult GetProblemTypeFromWebservice()
        {
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;

            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, ConfigurationManager.AppSettings["APIServiceURL"] + "problem-type/get-all"))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", "ar-SA");
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }



            //return response;
            //string oauthHeader;
            //string data = "username=testuser&password=testuser";
            //string oResult;
            //using (WebClient client = new WebClient())
            //{
            //    client.Headers[HttpRequestHeader.ContentType] = "application/json";
            //    dynamic result = JsonConvert.DeserializeObject(client.UploadString("https://crmwebapp-stg-001.azurewebsites.net/api/v1/auth/login", data));
            //    oauthHeader = result.data.access_token;
            //}

            //using (WebClient client = new WebClient())
            //{

            //    client.Headers[HttpRequestHeader.Authorization] = "Bearer " + oauthHeader;
            //    oResult = client.DownloadString("https://crmwebapp-stg-001.azurewebsites.net/api/v1/problem-type/get-all");

            //}
            //return Json(new { oComplaints = oResult }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetProblemType(string lng = "en-US", int serviceAccountType = 1, bool mobile = false, bool fixedLine = true)
        {
            if (lng == "ar-QA")
                lng = "ar-SA";
            else
                lng = "en-US";
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;
            string url = ConfigurationManager.AppSettings["APIServiceURL"] + "problem-type/get-all?serviceAccountType=" + serviceAccountType;

            if (serviceAccountType == 1)
                url = ConfigurationManager.AppSettings["APIServiceURL"] + "problem-type/get-all?serviceAccountType=" + serviceAccountType + "&mobile=" + mobile + "&fixedLine=" + fixedLine;
            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, url))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", lng);
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }

            //dynamic json = JsonConvert.DeserializeObject(content);
            //dynamic result = json.RetrieveProblemTypesResult;
            //string result2 = result;
            //return Json(new { oComplaints = content }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetPostalServiceProvider(string lng = "en-US", int serviceAccountType = 1, bool mobile = false, bool fixedLine = true)
        {
            if (lng == "ar-QA")
                lng = "ar-SA";
            else
                lng = "en-US";
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;
            string url = ConfigurationManager.AppSettings["APIServiceURL"] + "codeable-concept/list-postal-service-providers";

            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, url))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", lng);
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult MyTickets(string CustomerId, string lng)
        {
            if (lng == "ar-QA")
                lng = "ar-SA";
            else
                lng = "en-US";
            //if (language == "en")
            //    language = "1033";
            //else
            //    language = "1025";
            ////System.Net.WebClient wc = new System.Net.WebClient();
            ////byte[] raw = wc.DownloadData(ConfigurationManager.AppSettings["CRMServiceURL"] + "json/RetrieveProblemTypes?strProblemCategory=" + ProblemCategory + "&language=" + lng);

            ////string webData = System.Text.Encoding.UTF8.GetString(raw);
            //AffectedNumber = AffectedNumber.Replace("+974", "");
            ////var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["CRMServiceURL"] + "json/RetrieveTickets?AffectedServiceNumber=" + AffectedNumber + "&CustomerId=" + CustomerId + "&CustomerType=" + CustomerType + "&language=" + language);
            //var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["CRMServiceURL"] + "json/RetrieveTickets?AffectedServiceNumber=&CustomerId=" + CustomerId + "&CustomerType=" + CustomerType + "&language=" + language);

            //request.Method = "GET";
            //request.AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip;
            //var content = string.Empty;
            //using (var response = (HttpWebResponse)request.GetResponse())
            //{
            //    using (var stream = response.GetResponseStream())
            //    {
            //        using (var sr = new StreamReader(stream))
            //        {
            //            content = sr.ReadToEnd();
            //        }
            //    }
            //}
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;

            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/get-tickets-by-customerid/" + CustomerId))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", lng);
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }
            //dynamic json = JsonConvert.DeserializeObject(content);
            //dynamic result = json.RetrieveProblemTypesResult;
            //string result2 = result;
        }
        public ActionResult GetIssue(string ProblemType, string lng)
        {
            if (lng == "ar-QA")
                lng = "ar-SA";
            else
                lng = "en-US";
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;
            string url = ConfigurationManager.AppSettings["APIServiceURL"] + "codeable-concept/list-issues?problemTypeCode=" + ProblemType;

            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, url))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", lng);
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetCountries(string lng)
        {
            if (lng == "ar-QA")
                lng = "ar-SA";
            else
                lng = "en-US";
            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;
            string url = ConfigurationManager.AppSettings["APIServiceURL"] + "codeable-concept/list-shipment-source-countries";

            using (var requestMessage =
            new HttpRequestMessage(HttpMethod.Get, url))
            {
                requestMessage.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", oauthHeader);
                requestMessage.Headers.Add("Accept-Language", lng);
                var responseMessage = client.SendAsync(requestMessage).Result.Content.ReadAsStringAsync();
                return Json(new { oComplaints = responseMessage }, JsonRequestBehavior.AllowGet);
            }
        }
        public static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        [HttpPost]
        public ActionResult UpdateTicket(HttpPostedFileBase file, string ticketNumber, string body)
        {
            try
            {
                string oauthHeader;
                var data1 = new
                {
                    username = ConfigurationManager.AppSettings["APIUsername"],
                    password = ConfigurationManager.AppSettings["APIPassword"],

                };
                var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
       new JavaScriptSerializer().Serialize(data1), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
                dynamic result1 = JsonConvert.DeserializeObject(response.Result.ToString());
                oauthHeader = result1.data.token;


                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", oauthHeader);
                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Path.GetFileName(file.FileName);
                        var path = Path.Combine(Server.MapPath("~/App_Data/uploads"), fileName);
                        file.SaveAs(path);
                        using (var content = new MultipartFormDataContent())
                        {
                            // Add the file to the content
                            var fileContent = new ByteArrayContent(System.IO.File.ReadAllBytes(path));
                            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
                            content.Add(fileContent, "file", fileName);
                            content.Add(new StringContent(ticketNumber), "ticketNumber");
                            // Send the request to webservice1
                            var result = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/add-file", content).Result;
                            string resultContent = result.Content.ReadAsStringAsync().Result;
                            if (result.IsSuccessStatusCode)
                            {
                                //return Json(new { success = true, responseText = "File uploaded successfully to webservice1!" }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                //return Json(new { success = false, responseText = "Error uploading file to webservice1" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                    if (body != "")
                    {
                        int source = 769940001;
                        var data = new { ticketNumber, body, source };
                        var jsonData = JsonConvert.SerializeObject(data);
                        var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                        // Send the request to webservice2
                        var result = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/add-comment", content).Result;
                        string resultContent = result.Content.ReadAsStringAsync().Result;
                        if (result.IsSuccessStatusCode)
                        {
                            return Json(new { success = true, responseText = "Data uploaded successfully." }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { success = false, responseText = "Error uploading data." }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return Json("");

        }
        //[HttpPost]
//        public async Task<ActionResult> Authorise(string code)
//        {
//            HttpClient _httpClient = new HttpClient();
//            if (string.IsNullOrEmpty(code))
//            {
//                return new HttpStatusCodeResult(400, "Authorization code is required.");
//            }

//            try
//            {
//                // Read configurations from web.config or appsettings.json
//                string NASEndpoint = ConfigurationManager.AppSettings["NASEndpoint"];
//                string redirectUri = ConfigurationManager.AppSettings["RedirectUri"];
//                string clientId = ConfigurationManager.AppSettings["ClientId"];
//                string username = ConfigurationManager.AppSettings["AuthUsername"];
//                string password = ConfigurationManager.AppSettings["AuthPassword"];

//                if (string.IsNullOrEmpty(redirectUri) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
//                {
//                    return new HttpStatusCodeResult(500, "Missing configuration settings.");
//                }

//                // Encode Basic Authentication
//                string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
//                string basicAuthHeader = $"Basic {credentials}";

//                var request = new HttpRequestMessage(HttpMethod.Post, NASEndpoint + "idp/public/oidc/core/token");

//                // Set Authorization header using Basic Authentication
//                request.Headers.Add("Authorization", basicAuthHeader);

//                var formData = new List<KeyValuePair<string, string>>
//{
//    new KeyValuePair<string, string>("grant_type", "authorization_code"),
//    new KeyValuePair<string, string>("code", code),
//    new KeyValuePair<string, string>("redirect_uri", redirectUri),
//    new KeyValuePair<string, string>("client_id", clientId),
//    new KeyValuePair<string, string>("scope", "openid profile"),
//    new KeyValuePair<string, string>("state", "df31bef9-b50e-4370-b42e-13db8905d259")
//};


//                request.Content = new FormUrlEncodedContent(formData);

//                HttpResponseMessage response = await _httpClient.SendAsync(request);

//                if (!response.IsSuccessStatusCode)
//                {
//                    return new HttpStatusCodeResult((int)response.StatusCode, await response.Content.ReadAsStringAsync());
//                }

//                string responseContent = await response.Content.ReadAsStringAsync();

//                // Parse JSON response
//                var jsonResponse = JObject.Parse(responseContent);
//                string idToken = jsonResponse["id_token"]?.ToString();

//                if (string.IsNullOrEmpty(idToken))
//                {
//                    return new HttpStatusCodeResult(500, "ID Token not received.");
//                }

//                return Json(new { id_token = idToken });
//            }
//            catch (Exception ex)
//            {
//                return new HttpStatusCodeResult(500, ex.Message);
//            }
//        }
        [HttpPost]
        public async Task<ActionResult> GetUserInfo(string code)
        {
            string NASEndpoint = ConfigurationManager.AppSettings["NASEndpoint"];
            if (string.IsNullOrEmpty(code))
            {
                return new HttpStatusCodeResult(400, "Authorization code is required.");
            }

            try
            {
                // Step 1: Call Authorise to Get ID Token
                string accessToken = await AuthoriseAndGetToken(code);
                if (string.IsNullOrEmpty(accessToken))
                {
                    return new HttpStatusCodeResult(500, "Failed to retrieve ID Token.");
                }

                // Step 2: Request User Info using ID Token
                var request = new HttpRequestMessage(HttpMethod.Post, NASEndpoint + "idp/public/oidc/core/userinfo");
                request.Headers.Add("Expect", "100-continue");
                request.Headers.Add("Authorization", $"Bearer {accessToken}");

                HttpResponseMessage response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    return new HttpStatusCodeResult((int)response.StatusCode, await response.Content.ReadAsStringAsync());
                }

                string userInfoResponse = await response.Content.ReadAsStringAsync();
                Session["UserLoggedIn"] = true;
                return Content(userInfoResponse, "application/json"); // Return JSON Response
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, ex.Message);
            }
        }

        /// <summary>
        /// Calls the Authorise method and retrieves the ID Token.
        /// </summary>
        private async Task<string> AuthoriseAndGetToken(string code)
        {
            try
            {
                string NASEndpoint = ConfigurationManager.AppSettings["NASEndpoint"];
                string redirectUri = ConfigurationManager.AppSettings["RedirectUri"];
                string clientId = ConfigurationManager.AppSettings["ClientId"];
                string username = ConfigurationManager.AppSettings["AuthUsername"];
                string password = ConfigurationManager.AppSettings["AuthPassword"];

                if (string.IsNullOrEmpty(redirectUri) || string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    return null;
                }

                // Encode Basic Authentication
                string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
                string basicAuthHeader = $"Basic {credentials}";

                var request = new HttpRequestMessage(HttpMethod.Post, NASEndpoint + "idp/public/oidc/core/token");
                request.Headers.Add("Authorization", basicAuthHeader);

                var formData = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("redirect_uri", redirectUri),
                new KeyValuePair<string, string>("client_id", clientId),
                new KeyValuePair<string, string>("scope", "openid profile"),
                new KeyValuePair<string, string>("state", "df31bef9-b50e-4370-b42e-13db8905d259")
            };

                request.Content = new FormUrlEncodedContent(formData);

                HttpResponseMessage response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string responseContent = await response.Content.ReadAsStringAsync();
                var jsonResponse = JObject.Parse(responseContent);
                return jsonResponse["access_token"]?.ToString(); // Return ID Token
            }
            catch
            {
                return null;
            }
        }
        [HttpPost]
        public ActionResult CreateTicket(Complaint formData)
        {

            string oauthHeader;
            string responseString = "";
            try
            {
                var data = new
                {
                    username = ConfigurationManager.AppSettings["APIUsername"],
                    password = ConfigurationManager.AppSettings["APIPassword"],

                };
                var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
       new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
                oauthHeader = result.data.token;

                string stringJson = JsonConvert.SerializeObject(formData);


                var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/create");
                request.Method = "POST";
                //request.AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip;
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + oauthHeader);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    //string json = formData;

                    streamWriter.Write(stringJson);
                }
                var httpResponse = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                }

            }
            catch (WebException webEx)
            {
                // Capture the response body from the error
                if (webEx.Response != null)
                {
                    using (var errorStream = webEx.Response.GetResponseStream())
                    using (var reader = new StreamReader(errorStream))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }
                else
                {
                    responseString = "No response from server: " + webEx.Message;
                }
            }
            catch (Exception ex)
            {
                responseString = "An error occurred: " + ex.Message;

            }

            return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);
     
        }
        [HttpPost]
        public ActionResult CreateTicketDomain(DomainComplaint formData)
        {

            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;

            string stringJson = JsonConvert.SerializeObject(formData);

            var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/create");
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", "Bearer " + oauthHeader);

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(stringJson);
            }
            string responseString = "";
            try
            {
                var httpResponse = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);

            }

            return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CreateTicketPostal(PostalComplaint formData)
        {
            string oauthHeader;
            string responseString = "";
            try
            {
                // Step 1: Authenticate and get the token
                var data = new
                {
                    username = ConfigurationManager.AppSettings["APIUsername"],
                    password = ConfigurationManager.AppSettings["APIPassword"],
                };

                var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
                    new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();

                dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
                oauthHeader = result.data.token;

                // Step 2: Serialize formData to JSON
                string stringJson = JsonConvert.SerializeObject(formData);

                // Step 3: Make the ticket creation request
                var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/create");
                request.Method = "POST";
                request.ContentType = "application/json";
                request.Headers.Add("Authorization", "Bearer " + oauthHeader);

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(stringJson);
                }

                var httpResponse = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                }
            }
            catch (WebException webEx)
            {
                // Capture the response body from the error
                if (webEx.Response != null)
                {
                    using (var errorStream = webEx.Response.GetResponseStream())
                    using (var reader = new StreamReader(errorStream))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }
                else
                {
                    responseString = "No response from server: " + webEx.Message;
                }
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                responseString = "An error occurred: " + ex.Message;
            }

            return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CreateTicketSpectrum(DomainComplaint formData)
        {

            string oauthHeader;
            var data = new
            {
                username = ConfigurationManager.AppSettings["APIUsername"],
                password = ConfigurationManager.AppSettings["APIPassword"],

            };
            var response = client.PostAsync(ConfigurationManager.AppSettings["APIServiceURL"] + "auth/login", new StringContent(
   new JavaScriptSerializer().Serialize(data), Encoding.UTF8, "application/json")).Result.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(response.Result.ToString());
            oauthHeader = result.data.token;

            string stringJson = JsonConvert.SerializeObject(formData);

            var request = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["APIServiceURL"] + "ticket/create");
            request.Method = "POST";
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", "Bearer " + oauthHeader);

            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(stringJson);
            }
            string responseString = "";
            try
            {
                var httpResponse = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    responseString = streamReader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);

            }

            return Json(new { oComplaints = responseString }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SubmitForm(ICTRegistrationform model)
        {
            if (ModelState.IsValid)
            {
                string referenceNumber = "";
                Database _database = Factory.GetDatabase("master");
                Item parentItem = _database.GetItem("{A9F29930-9B0C-4B7F-96C9-445C59414D2C}");
                Random random = new Random();
                int randomNumber = random.Next(100000); // Generate a random number between 0 and 99999
                referenceNumber = "REF-" + randomNumber.ToString("D5"); // Format the number with leading zeros
                if (parentItem == null)
                {
                    throw new Exception("Parent item not found.");
                }

                Item newItem;
                using (new SecurityDisabler())
                {
                    TemplateID templateId = new TemplateID(new ID("{BD85EF70-90BA-4833-B1BD-BDC978C86442}"));
                    newItem = parentItem.Add(model.companyname1, templateId);

                    newItem.Editing.BeginEdit();

                    // Set the values for the fields
                    newItem["Name"] = model.companyname1;
                    newItem["Name in Arabic"] = model.companyname2;
                    newItem["Another role description"] = model.anotherRoleInput;
                    newItem["Registration Number"] = model.companyregistration;
                    try
                    {
                        LinkField linkField = newItem.Fields["Website"];
                        linkField.LinkType = "external"; // For internal links to Sitecore items
                        linkField.Text = string.IsNullOrEmpty(model.companywebsite) ? linkField.TargetItem.Name : model.companywebsite;
                        linkField.Url = model.companywebsite;
                    }
                    catch (Exception ex)
                    {

                    }
                    newItem["Phone"] = model.companyphone;
                    try
                    {
                        LinkField linkFieldEmail = newItem.Fields["Email"];
                        linkFieldEmail.LinkType = "mailto";
                        linkFieldEmail.Url = model.companyemail;
                        linkFieldEmail.Text = string.IsNullOrEmpty(model.companyemail) ? model.companyemail : model.companyemail;
                    }
                    catch (Exception ex)
                    {

                    }
                    newItem["Physical address in Qatar"] = model.PhysicalAddress;
                    newItem["Zone number"] = model.zonenumber;
                    newItem["Street name"] = model.streetname;
                    newItem["Street number"] = model.streetnumber;
                    if (model.logo != null && model.logo.ContentLength > 0)
                    {
                        string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(model.logo.FileName);
                        string sanitizedFileName = Regex.Replace(fileNameWithoutExtension, @"[^\w]", "");
                        string uniqueSuffix = DateTime.Now.Ticks.ToString();
                        string destinationFileName = $"{sanitizedFileName}_{uniqueSuffix}";
                        // Create a media item for the uploaded file
                        MediaCreatorOptions options = new MediaCreatorOptions
                        {
                            FileBased = false,
                            IncludeExtensionInItemName = false,
                            OverwriteExisting = true,
                            Versioned = false,
                            Destination = $"/sitecore/media library/Feature/ICT Business/Companies/{destinationFileName}",
                            Database = _database
                        };

                        MediaCreator creator = new MediaCreator();
                        MediaItem mediaItem = creator.CreateFromStream(model.logo.InputStream, model.logo.FileName, options);
                        newItem.Fields["Logo"].Value = $"<image mediaid=\"{mediaItem.ID}\" />";
                    }
                    newItem["Company Commercial Permit"] = model.companypermit;
                    newItem["Building name"] = model.buildingName;
                    newItem["Building number"] = model.buildingNumber;
                    newItem["First name"] = model.fn;
                    newItem["Middle name"] = model.mn;
                    newItem["Last name"] = model.ln;
                    newItem["Position in the organization"] = model.positionOrg;
                    newItem["Phone number"] = model.phoneNumOff;
                    newItem["Mobile number"] = model.phoneNumMo;
                    newItem["Phone number international"] = model.phoneNumint;
                    newItem["Business email address"] = model.busEmAd;


                    CheckboxField chkTopManagement = newItem.Fields["Top management"];
                    chkTopManagement.Checked = model.chkRoleTopManagement;
                    CheckboxField chkRoleCompanyManagement = newItem.Fields["Involved in the company management"];
                    chkRoleCompanyManagement.Checked = model.chkRoleCompanyManagement;
                    CheckboxField chkRoleICTExecutive = newItem.Fields["ICT executive"];
                    chkRoleICTExecutive.Checked = model.chkRoleICTExecutive;
                    CheckboxField chkRoleAnotherRelevantRole = newItem.Fields["Another relevant role"];
                    chkRoleAnotherRelevantRole.Checked = model.chkRoleAnotherRelevantRole;


                    foreach (var item in model.rdBusinessActivities)
                    {
                        newItem["Scope of business activities"] = string.Join("|", GetCreateItem(item, "{F8695346-FE87-4908-9BFE-6A3A05BDFA08}", "{47F16041-E72E-4B2C-A510-26E82A3FBDA4}"));
                    }
                    foreach (var item in model.rdCompanyTypeBasedOnActivities)
                    {
                        newItem["Company type based on activities"] = string.Join("|", GetCreateItem(item, "{F01FBA47-091A-4B6A-A10D-09280F974FA5}", "{66F272B8-9C9B-4E12-8926-C403BF51E37C}"));
                    }
                    foreach (var item in model.rdFulltimeEmployees)
                    {
                        newItem["Fulltime employees"] = string.Join("|", GetCreateItem(item.Replace("–", "").Replace("+", ""), "{965765C8-A95E-4518-BAA5-A0AF2439DF75}", "{B9A957D2-B701-4786-9AAE-82AD016E3659}", item));
                    }
                    string mainCats = "";
                    foreach (var item in model.rdTypeOfCompany)
                    {
                        if (item != "false" && item != "true")
                        {
                            mainCats += GetCreateItem(RemoveSpecialCharacters(item), "{425B57F5-0709-4F1A-9B7C-32CEEEC6E74A}", "{BFD1EA4E-C90C-4D8B-9E66-9F3F125F7A5A}", item) + "|";
                        }
                    }
                    newItem["Main Category"] = mainCats.TrimEnd('|');
                    string cat1 = "";
                    foreach (var item in model.MainCat)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat1 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[1]), "{CEA767ED-AC70-428F-9144-5B25AA23ECDA}", "{02E188F5-352F-4A76-BF43-EA7E324D9203}", item.Split(new string[] { "##" }, StringSplitOptions.None)[1], item.Split(new string[] { "##" }, StringSplitOptions.None)[0], "Category1") + "|";
                        }
                    }
                    newItem["Category 1"] = cat1.TrimEnd('|');
                    string cat2 = "";
                    foreach (var item in model.Category2)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat2 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[2]), "{11875EC9-7FEC-4161-A158-897ADB081DBE}", "{A476B56D-C091-402C-AAB6-739CC6CF142D}", item.Split(new string[] { "##" }, StringSplitOptions.None)[2], item.Split(new string[] { "##" }, StringSplitOptions.None)[1], "Category2") + "|";
                        }
                    }
                    newItem["Category 2"] = cat2.TrimEnd('|');
                    string cat3 = "";
                    foreach (var item in model.Category3)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat3 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[3]), "{42EB3101-1648-4294-8F80-F2220ECB48DA}", "{2B00F988-B061-4B61-ACED-6F4D9595357C}", item.Split(new string[] { "##" }, StringSplitOptions.None)[3], item.Split(new string[] { "##" }, StringSplitOptions.None)[2], "Category3") + "|";
                        }
                    }
                    newItem["Category 3"] = cat3.TrimEnd('|');
                    string valueChains = "";
                    foreach (var item in model.ValueChain)
                    {
                        if (item != "false" && item != "true")
                        {
                            valueChains += item + "|";
                        }
                    }
                    newItem["Value Chain"] = valueChains.TrimEnd('|');
                    CheckboxField chkApproved = newItem.Fields["Approved"];
                    chkApproved.Checked = false;
                    referenceNumber = "REF-" + randomNumber.ToString("D5"); // Format the number with leading zeros
                    newItem["Ref Number"] = referenceNumber;
                    newItem.Editing.EndEdit();
                }
                Item parentItemArabic = _database.GetItem("{A9F29930-9B0C-4B7F-96C9-445C59414D2C}", Sitecore.Globalization.Language.Parse("ar-QA"));
                if (parentItemArabic == null)
                {
                    throw new Exception("Parent item not found.");
                }


                using (new SecurityDisabler())
                {
                    //Item newItemArabic;
                    Item newItemArabic = newItem.Database.GetItem(newItem.ID, Language.Parse("ar-QA"));
                    if (newItemArabic.Versions.Count == 0)
                    {
                        newItemArabic = newItemArabic.Versions.AddVersion();
                    }
                    TemplateID templateId = new TemplateID(new ID("{BD85EF70-90BA-4833-B1BD-BDC978C86442}"));

                    //newItemArabic = parentItemArabic.Add(model.companyname1, templateId);

                    newItemArabic.Editing.BeginEdit();

                    // Set the values for the fields
                    newItemArabic["Name"] = model.companyname2;
                    newItemArabic["Name in Arabic"] = model.companyname2;
                    newItemArabic["Another role description"] = model.anotherRoleInput;
                    newItemArabic["Registration Number"] = model.companyregistration;
                    try
                    {
                        LinkField linkField = newItemArabic.Fields["Website"];
                        linkField.LinkType = "external"; // For internal links to Sitecore items
                        linkField.Text = string.IsNullOrEmpty(model.companywebsite) ? linkField.TargetItem.Name : model.companywebsite;
                        linkField.Url = model.companywebsite;
                    }
                    catch (Exception ex)
                    {

                    }
                    newItemArabic["Phone"] = model.companyphone;
                    try
                    {
                        LinkField linkFieldEmail = newItemArabic.Fields["Email"];
                        linkFieldEmail.LinkType = "mailto";
                        linkFieldEmail.Url = model.companyemail;
                        linkFieldEmail.Text = string.IsNullOrEmpty(model.companyemail) ? model.companyemail : model.companyemail;
                    }
                    catch (Exception ex)
                    {

                    }
                    newItemArabic["Physical address in Qatar"] = model.PhysicalAddress;
                    newItemArabic["Zone number"] = model.zonenumber;
                    newItemArabic["Street name"] = model.streetname;
                    newItemArabic["Street number"] = model.streetnumber;
                    if (model.logo != null && model.logo.ContentLength > 0)
                    {
                        string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(model.logo.FileName);
                        string sanitizedFileName = Regex.Replace(fileNameWithoutExtension, @"[^\w]", "");
                        string uniqueSuffix = DateTime.Now.Ticks.ToString();
                        string destinationFileName = $"{sanitizedFileName}_{uniqueSuffix}";
                        // Create a media item for the uploaded file
                        MediaCreatorOptions options = new MediaCreatorOptions
                        {
                            FileBased = false,
                            IncludeExtensionInItemName = false,
                            OverwriteExisting = true,
                            Versioned = false,
                            Destination = $"/sitecore/media library/Feature/ICT Business/Companies/{destinationFileName}",
                            Database = _database
                        };

                        MediaCreator creator = new MediaCreator();
                        MediaItem mediaItem = creator.CreateFromStream(model.logo.InputStream, model.logo.FileName, options);
                        newItemArabic.Fields["Logo"].Value = $"<image mediaid=\"{mediaItem.ID}\" />";
                    }
                    newItemArabic["Company Commercial Permit"] = model.companypermit;
                    newItemArabic["Building name"] = model.buildingName;
                    newItemArabic["Building number"] = model.buildingNumber;
                    newItemArabic["First name"] = model.fn;
                    newItemArabic["Middle name"] = model.mn;
                    newItemArabic["Last name"] = model.ln;
                    newItemArabic["Position in the organization"] = model.positionOrg;
                    newItemArabic["Phone number"] = model.phoneNumOff;
                    newItemArabic["Mobile number"] = model.phoneNumMo;
                    newItemArabic["Phone number international"] = model.phoneNumint;
                    newItemArabic["Business email address"] = model.busEmAd;


                    CheckboxField chkTopManagement = newItemArabic.Fields["Top management"];
                    chkTopManagement.Checked = model.chkRoleTopManagement;
                    CheckboxField chkRoleCompanyManagement = newItemArabic.Fields["Involved in the company management"];
                    chkRoleCompanyManagement.Checked = model.chkRoleCompanyManagement;
                    CheckboxField chkRoleICTExecutive = newItemArabic.Fields["ICT executive"];
                    chkRoleICTExecutive.Checked = model.chkRoleICTExecutive;
                    CheckboxField chkRoleAnotherRelevantRole = newItemArabic.Fields["Another relevant role"];
                    chkRoleAnotherRelevantRole.Checked = model.chkRoleAnotherRelevantRole;


                    foreach (var item in model.rdBusinessActivities)
                    {
                        newItemArabic["Scope of business activities"] = string.Join("|", GetCreateItem(item, "{F8695346-FE87-4908-9BFE-6A3A05BDFA08}", "{47F16041-E72E-4B2C-A510-26E82A3FBDA4}"));
                    }
                    foreach (var item in model.rdCompanyTypeBasedOnActivities)
                    {
                        newItemArabic["Company type based on activities"] = string.Join("|", GetCreateItem(item, "{F01FBA47-091A-4B6A-A10D-09280F974FA5}", "{66F272B8-9C9B-4E12-8926-C403BF51E37C}"));
                    }
                    foreach (var item in model.rdFulltimeEmployees)
                    {
                        newItemArabic["Fulltime employees"] = string.Join("|", GetCreateItem(item.Replace("–", "").Replace("+", ""), "{965765C8-A95E-4518-BAA5-A0AF2439DF75}", "{B9A957D2-B701-4786-9AAE-82AD016E3659}", item));
                    }
                    string mainCats = "";
                    foreach (var item in model.rdTypeOfCompany)
                    {
                        if (item != "false" && item != "true")
                        {
                            mainCats += GetCreateItem(RemoveSpecialCharacters(item), "{425B57F5-0709-4F1A-9B7C-32CEEEC6E74A}", "{BFD1EA4E-C90C-4D8B-9E66-9F3F125F7A5A}", item) + "|";
                        }
                    }
                    newItemArabic["Main Category"] = mainCats.TrimEnd('|');
                    string cat1 = "";
                    foreach (var item in model.MainCat)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat1 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[1]), "{CEA767ED-AC70-428F-9144-5B25AA23ECDA}", "{02E188F5-352F-4A76-BF43-EA7E324D9203}", item.Split(new string[] { "##" }, StringSplitOptions.None)[1], item.Split(new string[] { "##" }, StringSplitOptions.None)[0], "Category1") + "|";
                        }
                    }
                    newItemArabic["Category 1"] = cat1.TrimEnd('|');
                    string cat2 = "";
                    foreach (var item in model.Category2)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat2 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[2]), "{11875EC9-7FEC-4161-A158-897ADB081DBE}", "{A476B56D-C091-402C-AAB6-739CC6CF142D}", item.Split(new string[] { "##" }, StringSplitOptions.None)[2], item.Split(new string[] { "##" }, StringSplitOptions.None)[1], "Category2") + "|";
                        }
                    }
                    newItemArabic["Category 2"] = cat2.TrimEnd('|');
                    string cat3 = "";
                    foreach (var item in model.Category3)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat3 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[3]), "{42EB3101-1648-4294-8F80-F2220ECB48DA}", "{2B00F988-B061-4B61-ACED-6F4D9595357C}", item.Split(new string[] { "##" }, StringSplitOptions.None)[3], item.Split(new string[] { "##" }, StringSplitOptions.None)[2], "Category3") + "|";
                        }
                    }
                    newItemArabic["Category 3"] = cat3.TrimEnd('|');
                    string valueChains = "";
                    foreach (var item in model.ValueChain)
                    {
                        if (item != "false" && item != "true")
                        {
                            valueChains += item + "|";
                        }
                    }
                    newItemArabic["Value Chain"] = valueChains.TrimEnd('|');
                    CheckboxField chkApproved = newItemArabic.Fields["Approved"];
                    chkApproved.Checked = false;

                    newItemArabic["Ref Number"] = referenceNumber;
                    newItemArabic.Editing.EndEdit();
                }

                SendEmail(model.companyname2, referenceNumber);
                // Filter out inputs that aren't displayed (display:block)
                // Note: This requires JavaScript on the client-side to include only display:block inputs during submission.

                // Map the model properties to a Sitecore item
                // ... Your Sitecore mapping logic here ...

                // Return a view or redirect as needed
                return Redirect("~/Services/ICT-Business/ICT-Business-Registration-Form?success=true&refnumber=" + referenceNumber);
            }
            return View(model);
        }
        public ID GetCreateItem(string itemName, string parentFolderId, string templateId, string itemFieldName = "", string parentCat = "", string type = "")
        {
            Database _database = Factory.GetDatabase("master");
            string parentID = "";
            if (type != "")
            {
                switch (type)
                {
                    case "Category1":
                        Item mainCat = _database.GetItem("{425B57F5-0709-4F1A-9B7C-32CEEEC6E74A}");

                        if (mainCat == null)
                        {
                            throw new Exception("Parent folder not found.");
                        }

                        foreach (Item child in mainCat.Children)
                        {
                            if (child["Name"] == parentCat)
                            {
                                parentID = child.ID.ToString();  // Return the ID of the item with the matching field value
                            }
                        }
                        break;
                    case "Category2":
                        Item category1 = _database.GetItem("{CEA767ED-AC70-428F-9144-5B25AA23ECDA}");

                        if (category1 == null)
                        {
                            throw new Exception("Parent folder not found.");
                        }

                        foreach (Item child in category1.Children)
                        {
                            if (child["Name"] == parentCat)
                            {
                                parentID = child.ID.ToString();  // Return the ID of the item with the matching field value
                            }
                        }
                        break;
                    case "Category3":
                        Item category2 = _database.GetItem("{11875EC9-7FEC-4161-A158-897ADB081DBE}");

                        if (category2 == null)
                        {
                            throw new Exception("Parent folder not found.");
                        }

                        foreach (Item child in category2.Children)
                        {
                            if (child["Name"] == parentCat)
                            {
                                parentID = child.ID.ToString();  // Return the ID of the item with the matching field value
                            }
                        }
                        break;
                }
            }
            ID _parentFolderId = new ID(parentFolderId);
            // Fetch parent folder item
            Item parentFolder = _database.GetItem(_parentFolderId);

            if (parentFolder == null)
            {
                throw new Exception("Parent folder not found.");
            }

            // Try to get the child item by name
            Item childItem = parentFolder.Axes.GetChild(itemName);

            if (childItem == null)
            {
                // If the child item doesn't exist, create it
                using (new SecurityDisabler())
                {
                    TemplateID TemplateId = new TemplateID(new ID(templateId));
                    childItem = parentFolder.Add(itemName, TemplateId);
                    childItem.Editing.BeginEdit();
                    if (itemFieldName != "")
                        childItem["Name"] = itemFieldName;
                    if (parentCat != "")
                    {
                        childItem["Parent Category"] = parentID;

                    }
                    childItem.Editing.EndEdit();
                }
            }

            return childItem.ID;
        }
        
        public static string RemoveSpecialCharacters(string input)
        {
            // This regex pattern matches any character that's NOT a letter, digit, or space.
            string pattern = @"[^a-zA-Z0-9\s]";
            return Regex.Replace(input, pattern, string.Empty);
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
    }
}
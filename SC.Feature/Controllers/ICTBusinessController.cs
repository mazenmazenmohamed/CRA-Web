using SC.Feature.Models;
using Sitecore.Data;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text.RegularExpressions;
using Sitecore.Data.Fields;
using Sitecore.Data.Templates;
using Sitecore.Data.Masters;
using SC.Common.Extensions;
using Sitecore.SecurityModel;
using Sitecore.Data.Items;
using Sitecore.Configuration;
using OfficeOpenXml;
using Sitecore.Resources.Media;
using Sitecore.Globalization;
using Newtonsoft.Json.Linq;
using System.Configuration;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text;

namespace SC.Feature.Controllers
{
    public class ICTBusinessController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        // GET: ICTBusiness
        public ActionResult Index()
        {
            var item = Sitecore.Context.Database.GetItem("{0CD435B1-BD0A-43ED-8B28-354F7A1826A4}");
            Response.Redirect(item.Url());
            return View();
        }
        public ActionResult ICTBusinessLandingPage()
        {
            return View();
        }
        public ActionResult ICTClassification()
        {
            return View();
        }
        public ActionResult ICTRegistrationFormLanding()
        {
            return View();
        }
        public ActionResult FAQ()
        {
            return View();
        }
        public ActionResult ICTRegistrationForm()
        {
            ICTRegistrationform oICTRegistrationForm = new ICTRegistrationform();
            return View(oICTRegistrationForm);
        }
        public ActionResult ICTRegistrationList()
        {
            return View();
        }
        private string AuthoriseAndGetToken(string code)
        {
            try
            {
                string NASEndpoint = ConfigurationManager.AppSettings["NASEndpoint"];
                string redirectUri = ConfigurationManager.AppSettings["RedirectUri"];
                string clientId = ConfigurationManager.AppSettings["ClientId"];
                string username = ConfigurationManager.AppSettings["AuthUsername"];
                string password = ConfigurationManager.AppSettings["AuthPassword"];

                if (string.IsNullOrEmpty(redirectUri) || string.IsNullOrEmpty(clientId) ||
                    string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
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

                // Make synchronous request
                HttpResponseMessage response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string responseContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                var jsonResponse = JObject.Parse(responseContent);
                return jsonResponse["access_token"]?.ToString(); // Return ID Token
            }
            catch
            {
                return null;
            }
        }

        public ActionResult MainPage(string code)
        {
            if (Session["UserLoggedIn"]?.ToString() != "true")
            {
                if (!string.IsNullOrEmpty(code))
                {
                    string NASEndpoint = ConfigurationManager.AppSettings["NASEndpoint"];
                    try
                    {
                        string accessToken = AuthoriseAndGetToken(code);
                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            var request = new HttpRequestMessage(HttpMethod.Post, NASEndpoint + "idp/public/oidc/core/userinfo");
                            request.Headers.Add("Authorization", $"Bearer {accessToken}");

                            HttpResponseMessage response = _httpClient.SendAsync(request).GetAwaiter().GetResult();
                            if (response.IsSuccessStatusCode)
                            {
                                string userInfoJson = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                                var json = JObject.Parse(userInfoJson);

                                Session["UserLoggedIn"] = "true";
                                Session["QID"] = json["UserQID"]?.ToString();
                                Session["FirstNameEN"] = json["UserFirstNameEN"]?.ToString();
                                Session["LastNameEN"] = json["UserLastNameEN"]?.ToString();
                                Session["FirstNameAR"] = json["UserFirstNameAR"]?.ToString();
                                Session["LastNameAR"] = json["UserLastNameAR"]?.ToString();
                                Session["Email"] = json["UserEmail"]?.ToString();
                            }
                            else
                            {
                                ViewBag.Error = "Failed to retrieve user info.";
                            }
                        }
                        else
                        {
                            ViewBag.Error = "Failed to retrieve token.";
                        }
                    }
                    catch (Exception ex)
                    {
                        ViewBag.Error = "Error: " + ex.Message;
                    }
                }
                else
                {
                    ViewBag.Error = "Authorization code is missing.";
                }
            }

            return View();
        }


        public ActionResult CompanyDetails()
        {
            return View();
        }
        public ActionResult CompanyListing(int page = 1, string mainCategory="", string subCategory1 = "", string subCategory2 = "", string subCategory3 = "", string company="")
        {


            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            List<Sitecore.Data.Items.Item> beforfiler2  = null;
            Sitecore.Data.Items.Item beforfiler = Sitecore.Context.Database.Items.GetItem(RenderingContext.Current.Rendering.DataSource);
            CompanyListing oListing = new CompanyListing();

            if (company != "")
            {
                beforfiler2 = beforfiler.Children.Where(x => x.Fields["Name"].Value != "" && (x.Fields["Name"].Value.ToLower().Contains(company.ToLower()))).ToList();
                if (beforfiler2 != null && beforfiler2.Count > 0)
                {
                    oListing.Count = beforfiler2.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();

                }

            }
            if (mainCategory != "")
            {
                beforfiler2 = beforfiler.Children.Where(x => x.Fields["Main Category"].Value != "" && (mainCategory.Contains(x.Fields["Main Category"].Value.ToLower()) || x.Fields["Main Category"].Value.Contains(mainCategory))).ToList();
                if (beforfiler2 != null && beforfiler2.Count > 0)
                {
                    oListing.Count = beforfiler2.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();

                }

            }
            if (subCategory1 != "")
            {
                beforfiler2 = beforfiler.Children.Where(x => x.Fields["Category 1"].Value != "" && (subCategory1.Contains(x.Fields["Category 1"].Value.ToLower()) || x.Fields["Category 1"].Value.Contains(subCategory1))).ToList();
                if (beforfiler2 != null && beforfiler2.Count > 0)
                {
                    oListing.Count = beforfiler2.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();

                }

            }
            if (subCategory2 != "")
            {
                beforfiler2 = beforfiler.Children.Where(x => x.Fields["Category 2"].Value!="" && ( subCategory2.Contains(x.Fields["Category 2"].Value.ToLower()) || x.Fields["Category 2"].Value.Contains(subCategory2))).ToList();
                if (beforfiler2 != null && beforfiler2.Count > 0)
                {
                    oListing.Count = beforfiler2.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();

                }

            }
            if (subCategory3 != "")
            {
                beforfiler2 = beforfiler.Children.Where(x => x.Fields["Category 3"].Value != "" && (subCategory3.Contains(x.Fields["Category 3"].Value.ToLower()) || x.Fields["Category 3"].Value.Contains(subCategory3))).ToList();
                if (beforfiler2 != null && beforfiler2.Count > 0)
                {
                    oListing.Count = beforfiler2.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();

                }

            }
            else
            {
                if (company != "" || subCategory1 != "" || subCategory2 != "" || subCategory3 != "" || mainCategory != "")
                {
                        oListing.Count = beforfiler2.Count();
                        //page = page - 1;
                        //oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler2.Count() / pagesize);
                        //var skipPage = pagesize * page;
                        //oListing.CurrentPage = page + 1;
                        //  model.totalpageing = model.totalpageing + 1;
                        //oListing.CompaniesListing = beforfiler2.Skip(skipPage).Take(pagesize).ToList();
                }
                else
                if (beforfiler != null && beforfiler.Children.Count > 0)
                {
                    oListing.Count = beforfiler.Children.Count();
                    page = page - 1;
                    oListing.TotlaPage = (int)Math.Ceiling((double)beforfiler.Children.Count() / pagesize);
                    var skipPage = pagesize * page;
                    oListing.CurrentPage = page + 1;
                    //  model.totalpageing = model.totalpageing + 1;
                    oListing.CompaniesListing = beforfiler.Children.Skip(skipPage).Take(pagesize).ToList();

                }
            }
            return View(oListing);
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
                        newItem["Fulltime employees"] = string.Join("|", GetCreateItem(item.Replace("–", "").Replace("+",""), "{965765C8-A95E-4518-BAA5-A0AF2439DF75}", "{B9A957D2-B701-4786-9AAE-82AD016E3659}", item));
                    }
                    string mainCats="";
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
                            cat1 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[1]), "{CEA767ED-AC70-428F-9144-5B25AA23ECDA}", "{02E188F5-352F-4A76-BF43-EA7E324D9203}", item.Split(new string[] { "##" }, StringSplitOptions.None)[1], item.Split(new string[] { "##" }, StringSplitOptions.None)[0],"Category1") + "|";
                        }
                    }
                    newItem["Category 1"] = cat1.TrimEnd('|');
                    string cat2 = "";
                    foreach (var item in model.Category2)
                    {
                        if (item != "false" && item != "true")
                        {
                            cat2 += GetCreateItem(RemoveSpecialCharacters(item.Split(new string[] { "##" }, StringSplitOptions.None)[2]), "{11875EC9-7FEC-4161-A158-897ADB081DBE}", "{A476B56D-C091-402C-AAB6-739CC6CF142D}", item.Split(new string[] { "##" }, StringSplitOptions.None)[2], item.Split(new string[] { "##" }, StringSplitOptions.None)[1],"Category2") + "|";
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


                // Filter out inputs that aren't displayed (display:block)
                // Note: This requires JavaScript on the client-side to include only display:block inputs during submission.

                // Map the model properties to a Sitecore item
                // ... Your Sitecore mapping logic here ...

                // Return a view or redirect as needed
                return Redirect("~/Services/ICT-Business/ICT-Business-Registration-Form?success=true&refnumber=" + referenceNumber);
            }
            return View(model);
        }
        public ActionResult ExportToExcel()
        {
            // Get the parent item using the ID
            var database = Sitecore.Data.Database.GetDatabase("web");
            Item parentItem = database.GetItem("{A9F29930-9B0C-4B7F-96C9-445C59414D2C}");

            if (parentItem == null)
            {
                return HttpNotFound("Parent item not found");
            }

            // Get all child items
            Item[] childItems = parentItem.Children.ToArray();

            // Create a new Excel package
            using (var package = new ExcelPackage())
            {
                // Add a new worksheet
                var worksheet = package.Workbook.Worksheets.Add("Items");

                // Add the headers
                worksheet.Cells[1, 1].Value = "Name";
                worksheet.Cells[1, 2].Value = "Registration Number";
                worksheet.Cells[1, 3].Value = "Website";
                worksheet.Cells[1, 4].Value = "Phone number";
                worksheet.Cells[1, 5].Value = "Email";
                worksheet.Cells[1, 6].Value = "Main Category";
                worksheet.Cells[1, 7].Value = "Category 1";
                worksheet.Cells[1, 8].Value = "Category 2";
                worksheet.Cells[1, 9].Value = "Category 3";
                //worksheet.Cells[1, 10].Value = "Logo";

                // Add the data
                for (int i = 0; i < childItems.Length; i++)
                {
                    Item childItem = childItems[i];
                    worksheet.Cells[i + 2, 1].Value = childItem["Name"];
                    worksheet.Cells[i + 2, 2].Value = childItem["Registration Number"];
                    worksheet.Cells[i + 2, 3].Value = GetLinkFieldValue(childItem, "Website");
                    worksheet.Cells[i + 2, 4].Value = childItem["Phone number"];
                    worksheet.Cells[i + 2, 5].Value = GetLinkFieldValue(childItem, "Email");
                    worksheet.Cells[i + 2, 6].Value = GetMultilistValues(database, childItem, "Main Category");
                    worksheet.Cells[i + 2, 7].Value = GetMultilistValues(database, childItem, "Category 1");
                    worksheet.Cells[i + 2, 8].Value = GetMultilistValues(database, childItem, "Category 2");
                    worksheet.Cells[i + 2, 9].Value = GetMultilistValues(database, childItem, "Category 3");
                    // Get the ImageField from the current child item
                    //try
                    //{
                    //    Sitecore.Data.Fields.ImageField logoField = childItem.Fields["Logo"];
                    //    if (logoField?.MediaItem != null)
                    //    {
                    //        // Get the URL of the image from the ImageField
                    //        string logoUrl = Sitecore.Resources.Media.MediaManager.GetMediaUrl(logoField.MediaItem);

                    //        // Populate the URL in the respective column in the worksheet
                    //        worksheet.Cells[i + 2, 10].Value = logoUrl;
                    //    }
                    //}
                    //catch (Exception ex)
                    //{

                    //}
                }

                // Return the Excel package as a byte array
                byte[] fileBytes = package.GetAsByteArray();
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "items.xlsx");
            }
        }
        private string GetLinkFieldValue(Item item, string fieldName)
        {
            try
            {
                LinkField linkField = item.Fields[fieldName];
                if (linkField != null)
                {
                    if (linkField.IsInternal)
                    {
                        return linkField.TargetItem?.Paths.FullPath ?? string.Empty;
                    }
                    else
                    {
                        return linkField.Url ?? string.Empty;
                    }
                }
            }
            catch(Exception ex)
            {
                return "";
            }

            return string.Empty;
        }
        private string GetMultilistValues(Database database, Item item, string fieldName)
        {
            try
            {
                var field = item.Fields[fieldName];
                if (field == null)
                {
                    return string.Empty;
                }

                var values = field.Value.Split('|');
                var names = values.Select(id => database.GetItem(new Sitecore.Data.ID(id))?.Name).Where(name => !string.IsNullOrEmpty(name));
                return string.Join(", ", names);
            }
            catch(Exception ex)
            {
                return "";
            }
        }
        public static string RemoveSpecialCharacters(string input)
        {
            // This regex pattern matches any character that's NOT a letter, digit, or space.
            string pattern = @"[^a-zA-Z0-9\s]";
            return Regex.Replace(input, pattern, string.Empty);
        }

        public ActionResult Success()
        {
            return View();
        }
        [HttpPost]
        public ActionResult GetSubCategory1(string MainCategory)
        {
            var mainCategory = Sitecore.Context.Database.Items.GetItem("{1EAAE953-C597-4E4D-A729-343BC2640C91}");
            var subCategory1 = ((Sitecore.Data.Fields.MultilistField)mainCategory.Fields["Category 1"]).GetItems();

            List<string> oList = new List<string>();
            for (int i = 0; i < subCategory1.Length; i++)
            {
                oList.Add(subCategory1[i].Fields["Name"].Value);
            }
            return Json(oList, JsonRequestBehavior.AllowGet);
        }
        //public ActionResult ImportCompanies()
        //{
        //    // Load the Excel data using a third-party library like EPPlus
        //    var excelFile = new FileInfo(@"C:\CRA_Companies.xlsx");
        //    using (var package = new ExcelPackage(excelFile)) {
        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        //    var worksheet = package.Workbook.Worksheets.First();

        //        // Get the Master database
        //        var masterDb = Sitecore.Configuration.Factory.GetDatabase("master");

        //        // Get the Sitecore parent item where new items will be created
        //        var parentItem = masterDb.GetItem("/sitecore/content/CRA/Home/ICT Business/Company Listing", Sitecore.Globalization.Language.Current);
        //    var subCategory1 = masterDb.GetItem("{CEA767ED-AC70-428F-9144-5B25AA23ECDA}");

        //        // Loop through the Excel rows and create a new Sitecore item for each row
        //        for (var row = worksheet.Dimension.Start.Row + 1; row <= worksheet.Dimension.End.Row; row++)
        //        {
        //            // Get the values from the Excel columns
        //            var column1 = worksheet.Cells[row, 1].Value != null ? worksheet.Cells[row, 1].Value.ToString() : "";
        //            var column2 = worksheet.Cells[row, 2].Value != null ? worksheet.Cells[row, 2].Value.ToString() : "";
        //            var column3 = worksheet.Cells[row, 3].Value != null ? worksheet.Cells[row, 3].Value.ToString() : "";
        //            var column4 = worksheet.Cells[row, 4].Value != null ? worksheet.Cells[row, 4].Value.ToString() : "";
        //            var column5 = worksheet.Cells[row, 5].Value != null ? worksheet.Cells[row, 5].Value.ToString() : "";
        //            var column6 = worksheet.Cells[row, 6].Value != null ? worksheet.Cells[row, 6].Value.ToString() : "";

        //            var column7 = worksheet.Cells[row, 7].Value != null ? worksheet.Cells[row, 7].Value.ToString() : "";
        //            var column8 = worksheet.Cells[row, 8].Value != null ? worksheet.Cells[row, 8].Value.ToString() : "";
        //            var column9 = worksheet.Cells[row, 9].Value != null ? worksheet.Cells[row, 9].Value.ToString() : "";
        //            var column10 = worksheet.Cells[row, 10].Value != null ? worksheet.Cells[row, 10].Value.ToString() : "";
        //            var column11 = worksheet.Cells[row, 11].Value != null? worksheet.Cells[row, 11].Value.ToString() : "";

        //            // Create a new Sitecore item with the values from the Excel row
        //            Regex reg = new Regex("[(|.*'\",_&#^@)]");
        //            var str1 = reg.Replace(column1, string.Empty);

        //            Regex reg1 = new Regex("[ ]");
        //            str1 = reg.Replace(str1, " ");
        //            //var newItem = parentItem.Add(str1, new TemplateID(new ID("{BD85EF70-90BA-4833-B1BD-BDC978C86442}")));
        //            var template = masterDb.GetTemplate(new Sitecore.Data.ID("{BD85EF70-90BA-4833-B1BD-BDC978C86442}"));

        //            var newItem = parentItem.Children.Where(x => x.Name == str1).FirstOrDefault();

        //            if (newItem == null)
        //            {
        //                newItem = parentItem.Add(str1, template);
        //            }
        //            newItem.Editing.BeginEdit();
        //            newItem.Fields["Name"].Value = Sitecore.Context.Language.Name == "en" ? column1 : column2;
        //            newItem.Fields["Registration Number"].Value = column3 + (column4 != "" ? " / " + column4 : "");

        //            try
        //            {
        //                var website = new Sitecore.Data.Fields.LinkField(newItem.Fields["Website"]);
        //                website.Url = column5;
        //                website.Text = column5;
        //                website.LinkType = "external";
        //            }
        //            catch(Exception ex)
        //            {

        //            }


        //            newItem.Fields["Phone"].Value = column7;

        //            try
        //            {
        //                var email = new Sitecore.Data.Fields.LinkField(newItem.Fields["Email"]);
        //                email.Url = column6;
        //                email.Text = column6;
        //                email.LinkType = "mailto";
        //            }
        //            catch(Exception ex)
        //            {

        //            }

        //            Sitecore.Text.ListString referencesValue = new Sitecore.Text.ListString();
        //            if (column8.ToLower() == "yes")
        //            {
        //                var services = subCategory1.Children.Where(x => x.Name.ToLower().Equals("services")).FirstOrDefault();
        //                referencesValue.Add(services.ID.ToString());
        //            }
        //            if (column9.ToLower() == "yes")
        //            {
        //                var software = subCategory1.Children.Where(x => x.Name.ToLower().Equals("software")).FirstOrDefault();
        //                referencesValue.Add(software.ID.ToString());
        //            }
        //            if (column10.ToLower() == "yes")
        //            {
        //                var hardware = subCategory1.Children.Where(x => x.Name.ToLower().Equals("hardware")).FirstOrDefault();
        //                referencesValue.Add(hardware.ID.ToString());
        //            }
        //            if (column11.ToLower() == "yes")
        //            {
        //                var telecom = subCategory1.Children.Where(x => x.Name.ToLower().Equals("telecommunications")).FirstOrDefault();
        //                referencesValue.Add(telecom.ID.ToString());
        //            }
        //            newItem["Category 1"] = referencesValue.ToString();
        //            newItem.Editing.EndEdit();
        //        }
        //    }
        //    return Json("Success", JsonRequestBehavior.AllowGet);
        //}

        public ID GetCreateItem(string itemName, string parentFolderId, string templateId, string itemFieldName="", string parentCat="", string type="")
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

    }

}
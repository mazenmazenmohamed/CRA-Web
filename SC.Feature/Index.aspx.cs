/*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
(c) Copyright Gemalto Inc., 2018.                                     
ALL RIGHTS RESERVED UNDER COPYRIGHT LAWS.                              
CONTAINS CONFIDENTIAL AND TRADE SECRET INFORMATION.                    
                                                                       
GEMALTO MAKES NO REPRESENTATIONS OR WARRANTIES ABOUT THE SUITABILITY OF
THE SOFTWARE, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED     
TO THE IMPLIED WARRANTIES OF MERCHANTABILITY, FITNESS FOR A            
PARTICULAR PURPOSE, OR NON-INFRINGEMENT. GEMALTO SHALL NOT BE          
LIABLE FOR ANY DAMAGES SUFFERED BY LICENSEE AS A RESULT OF USING,      
MODIFYING OR DISTRIBUTING THIS SOFTWARE OR ITS DERIVATIVES.            
THIS SOFTWARE IS NOT DESIGNED OR INTENDED FOR USE OR RESALE AS ON-LINE 
CONTROL EQUIPMENT IN HAZARDOUS ENVIRONMENTS REQUIRING FAIL-SAFE        
PERFORMANCE, SUCH AS IN THE OPERATION OF NUCLEAR FACILITIES, AIRCRAFT  
NAVIGATION OR COMMUNICATION SYSTEMS, AIR TRAFFIC CONTROL, DIRECT LIFE  
SUPPORT MACHINES, OR WEAPONS SYSTEMS, IN WHICH THE FAILURE OF THE      
SOFTWARE COULD LEAD DIRECTLY TO DEATH, PERSONAL INJURY, OR SEVERE      
PHYSICAL OR ENVIRONMENTAL DAMAGE ("HIGH RISK ACTIVITIES"). GEMALTO     
SPECIFICALLY DISCLAIMS ANY EXPRESS OR IMPLIED WARRANTY OF FITNESS FOR  
HIGH RISK ACTIVITIES.                                                  
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using Gemalto.PnS.DotNet.Saml;
using Gemalto.PnS.DotNet.Saml.Exceptions;
using Gemalto.PnS.DotNet.Saml.Protocol;
using Gemalto.PnS.DotNet.Saml.SamlModule;

namespace Sample35
{
    /// <summary>
    /// Class Index.
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class Index : Page
    {
        /// <summary>
        /// Handles the OnClick event of the AtqBtn control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs" /> instance containing the event data.</param>
        protected void AtqBtn_OnClick(object sender, EventArgs e)
        {
            string resultString;
            try
            {
                //Get credentials in this instance it is from session
                var credential = (SamlCredential)Session[SessionConstants.SessionCredential];
                //Initialize new attribute query context
                var atqContext =
                    new AttributeQueryProfileContext(credential.NameId, AttributeToQueryTxtBox.Text,
                        credential.AuthenticationAssertion.Subject.FirstOrDefault().NameIDList.ToList().FirstOrDefault()
                            .Format);
                //set session identification
                atqContext.SetSessionIdentification(credential);
                //and query the attributes
                var result = AttributeQueryClient.QueryAttributes(atqContext);
                resultString = "Attribute Query was successful.";
                Session[WebConstants.AtqResult] = result;
            }
            catch (UnsuccessfulActionException uaException)
            {
                resultString = "ERROR. Unsuccessful action." + uaException + "</p>";
            }
            catch (Exception exception)
            {
                resultString = "<p>ERROR. Exception:" + exception;
            }

            Session["result"] = resultString;

            Response.Redirect("/Index.aspx");
        }

        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptPanel.Controls.Add(new LiteralControl(SingleSignOnClient.GetScRemovalScript(HttpContext.Current)));

            result.Text = GetResultText();

            var samlCredential = (SamlCredential)Session[SessionConstants.SessionCredential];
            if (samlCredential != null)
            {
                atq.Visible = true;
                Credentials.Controls.Add(new LiteralControl(FromObjectToTable<SamlCredential>(SessionConstants.SessionCredential, samlCredential)));

                RenderAttributeQueryResultIfPresent();
            }

            SwitchLoginLogoutMode();
        }

        /// <summary>
        /// Creates the result text.
        /// </summary>
        /// <returns>HTML of the result</returns>
        private string GetResultText()
        {
            if (!((string)Session["result"]).IsNullOrWhiteSpace())
            {
                if (Session["result"].ToString().Contains("was successful"))
                {
                    return "<div class=\"alert alert-success\">" + Session["result"].ToString() + "</div>";
                }
                else
                {
                    return "<div class=\"alert alert-danger\">" + Session["result"].ToString() + "</div>";
                }
            }

            return "<div class=\"alert alert-info\">Please login ...</div>";
        }

        /// <summary>
        /// Switch login / logout modes (buttons).
        /// </summary>
        private void SwitchLoginLogoutMode()
        {
            if (Session[SessionConstants.SessionCredential] == null)
            {
                loginBtnEn.Visible = true;
                loginBtnAr.Visible = true;
                logoutBtnEn.Visible = false;
                logoutBtnAr.Visible = false;
            }
            else
            {
                loginBtnEn.Visible = false;
                loginBtnAr.Visible = false;
                logoutBtnEn.Visible = true;
                logoutBtnAr.Visible = true;
            }
        }

        /// <summary>
        /// From object to table.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="constant">The constant.</param>
        /// <param name="samlCredential">The saml credential.</param>
        /// <returns>System.String.</returns>
        private string FromObjectToTable<T>(string constant, SamlCredential samlCredential)
        {
            var buffer = new StringBuilder();
            if (Session[constant] is T)
            {
                var token = (T)Session[constant];
                buffer.AppendLine("<h3>Authentication Details and Attributes</h3>");
                buffer.AppendLine("<table class=\"table\"><tbody>");
                foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties(token))
                {
                    var name = descriptor.Name;

                    var value = descriptor.GetValue(token);

                    if (value != null && descriptor.GetValue(token) is IEnumerable<string>)
                    {
                        value = string.Join(",", ((List<string>)value).ToArray());
                    }

                    if (!string.IsNullOrEmpty(value.ToString()))
                    {
                        if (name == "AuthenticationAssertion")
                        {
                            continue;
                        }

                        buffer.AppendLine("<tr><th>" + name + "</th><td>" + value + "</td></tr>");
                    }
                }

                if (samlCredential != null && samlCredential.AuthenticationAssertion != null && samlCredential.AuthenticationAssertion.AttributeStatement != null && samlCredential.AuthenticationAssertion.AttributeStatement.Attributes != null)
                {
                    foreach (SamlAttribute attribute in samlCredential.AuthenticationAssertion.AttributeStatement.Attributes)
                    {
                        buffer.AppendLine("<tr><th>" + attribute.FriendlyName + "</th><td>" + attribute.AttributeValue[0] + "</td></tr>");
                    }
                }

                buffer.AppendLine("</tbody></table>");
            }
            return buffer.ToString();
        }

        private void RenderAttributeQueryResultIfPresent()
        {
            if (Session[WebConstants.AtqResult] != null)
            {
                var buffer = new StringBuilder();
                buffer.AppendLine("<h3>AttributeQuery Attributes</h3>");
                buffer.AppendLine("<table class=\"table\"><tbody>");
                var atqResult = (List<SamlAttribute>)Session[WebConstants.AtqResult];
                foreach (var key in atqResult)
                {
                    if (!key.Name.IsNullOrWhiteSpace())
                    {
                        buffer.AppendLine("<tr> <th>" + key.Name + "</th><td>" + key.AttributeValue[0] + "</td></tr>");
                    }
                }

                buffer.AppendLine("</tbody></table>");
                AtqResult.Controls.Add(new LiteralControl(buffer.ToString()));
            }
        }

        /// <summary>
        /// Handles the Click event of the LogoutBtn control (english).
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void LogoutBtnEn_Click(object sender, EventArgs e)
        {
            if (Session[SessionConstants.SessionCredential] == null)
            {
                Session.Add("result", "No active session detected. Please log in first.");
            }
            else
            {
                //Get SAML credentials
                var credential = Session[SessionConstants.SessionCredential] as SamlCredential;
                if (credential != null)
                {
                    //initialize new SingleLogoutContext
                    var sloContext = new SloProfileContext(credential);
                    sloContext.Language = "en";
                    this.InitializeSloAndRedirect(sloContext);
                }
            }
        }

        /// <summary>
        /// Handles the Click event of the LogoutBtn control (Arabic).
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void LogoutBtnAr_Click(object sender, EventArgs e)
        {
            if (Session[SessionConstants.SessionCredential] == null)
            {
                Session.Add("result", "No active session detected. Please log in first.");
            }
            else
            {
                //Get SAML credentials
                var credential = Session[SessionConstants.SessionCredential] as SamlCredential;
                if (credential != null)
                {
                    //initialize new SingleLogoutContext
                    var sloContext = new SloProfileContext(credential);
                    sloContext.Language = "ar";
                    this.InitializeSloAndRedirect(sloContext);
                }
            }
        }

        private void InitializeSloAndRedirect(SloProfileContext sloContext)
        {
            try
            {
                //logout by calling InitializeSlo on SingleLogoutClient class
                SingleLogoutClient.InitializeSlo(sloContext, Session, Response);
            }
            catch (UnsuccessfulActionException uaException)
            {
                Session.Add("result", "Unsuccessful action." + uaException);
            }
            catch (Exception exception)
            {
                Session.Add("result", "Exception:" + exception);
            }
        }
    }

}
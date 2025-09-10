/*~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
(c) Copyright Gemalto Inc., 2015.                                      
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
using System.Web;
using System.Web.UI;
using Gemalto.PnS.DotNet.Saml;
using Gemalto.PnS.DotNet.Saml.SamlModule;

namespace Sample35
{
    /// <summary>
    /// Class AssertionConsumerQuery.
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class AssertionConsumerQuery : Page
    {
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                var credential = SingleSignOnClient.ProcessSso(HttpContext.Current);
                Session[SessionConstants.SessionCredential] = credential;
                Session[WebConstants.SessionLanguage] = credential.IdPLanguage;
                Session["result"] = "Login was successful";
            }
            catch (Exception ex)
            {
                //Response.Write(ex.ToString());
                //Response.Write(ex.Message.());

                Session["result"] = "Login was not successful: " + ex.Message;
            }
            finally
            {
                Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["NASRedirectURL"]);
            }
        }
    }
}
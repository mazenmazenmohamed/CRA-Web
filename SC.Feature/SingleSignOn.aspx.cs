using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gemalto.PnS.DotNet.Saml;
using Gemalto.PnS.DotNet.Saml.Exceptions;
using Gemalto.PnS.DotNet.Saml.Protocol;
using Gemalto.PnS.DotNet.Saml.SamlModule;

namespace Sample35
{
    /// <summary>
    /// Class WebForm1.
    /// </summary>
    /// <seealso cref="System.Web.UI.Page" />
    public partial class WebForm1 : System.Web.UI.Page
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
                // initialize new single session login context
                var ssoContext = new SsoProfileContext();
                ssoContext.Language = GetLanguage();
                
                // generate authnrequest message and submit
                SingleSignOnClient.InitializeSso(ssoContext, Session, Response);
               
            }
            catch (UnsuccessfulActionException uaException)
            {
                Session.Add("result", "ERROR. Unsuccessful action." + uaException);
                Response.Redirect("/Index.aspx");
            }
            catch (Exception exception)
            {
                Session.Add("result", "ERROR. Exception: " + exception);
                Response.Redirect("/Index.aspx");
            }
            
        }

        private string GetLanguage()
        {
            var language = "en";
            if (Request.Params["lang"] != null)
            {
                language = Request.Params["lang"];
            }

            return language;
        }
    }
}
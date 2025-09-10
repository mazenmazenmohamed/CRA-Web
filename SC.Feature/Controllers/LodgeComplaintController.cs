using Gemalto.PnS.DotNet.Saml;
using Gemalto.PnS.DotNet.Saml.Exceptions;
using Gemalto.PnS.DotNet.Saml.SamlModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web;
using System.Configuration;
using SC.Common.Extensions;

namespace SC.Feature.Controllers
{
    public class LodgeComplaintController : Controller
    {
        public ActionResult LodgeComplaint()
        {
            if (Session["RedirectURL"] != null)
            {
                if (Session["RedirectURL"].ToString() != Sitecore.Context.Item.Url())
                {
                    Response.Redirect(Session["RedirectURL"].ToString());
                }
            }
            return View();
        }
        public ActionResult DomainRegistry()
        {
            if (Session["RedirectURL"] != null)
            {
                if (Session["RedirectURL"].ToString() != Sitecore.Context.Item.Url())
                {
                    Response.Redirect(Session["RedirectURL"].ToString());
                }
            }
            return View();
        }
        public ActionResult SpectrumLicensing()
        {
            if (Session["RedirectURL"] != null)
            {
                if (Session["RedirectURL"].ToString() != Sitecore.Context.Item.Url())
                {
                    Response.Redirect(Session["RedirectURL"].ToString());
                }
            }
            return View();
        }
        // GET: LodgeComplaint
        public void LogoutHandler()
        {
            Session.Abandon();
            Response.Redirect(ConfigurationManager.AppSettings["NASLogoutURL"].ToString());
            var samlCredential = (SamlCredential)Session[SessionConstants.SessionCredential];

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
        private void InitializeSloAndRedirect(SloProfileContext sloContext)
        {
            try
            {
                //logout by calling InitializeSlo on SingleLogoutClient class
                SingleLogoutClient.InitializeSlo(sloContext, System.Web.HttpContext.Current.Session, System.Web.HttpContext.Current.Response);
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
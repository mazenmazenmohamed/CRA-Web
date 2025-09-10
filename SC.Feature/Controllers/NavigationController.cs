using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class NavigationController : Controller
    {
        private readonly INavigationRepository navigationRepository;
        public NavigationController(INavigationRepository navigationRepository)
        {
            this.navigationRepository = navigationRepository;
        }
        public ActionResult HeaderNavigation()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.navigationRepository.GetLinkMenuItems(item);
            return View(items);
        }
        public ActionResult FooterNavigation()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.navigationRepository.GetFooterLinkMenuItems(item);
            return View(items);
        }
        public ActionResult Breadcrumb()
        {
            var items = this.navigationRepository.GetBreadcrumb();
            return this.View(items);
        }
        public ActionResult InnerPageMenu()
        {
            var items = this.navigationRepository.InnerPageMenu();
            return this.View(items);
        }
        public ActionResult SitemapLinks()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.navigationRepository.GetSiteMapLinks(item);
            return View(items);

        }
        //public ActionResult SearchResult(string q)
        //{
        //    List<SearchResultItem> model = this.navigationRepository.SearchByString(q);
        //    return View(model);
        //}

        public ActionResult SearchResult(string q, string N, string F, string T)
        {
            var item = RenderingContext.Current.Rendering.Item;
            SearchResult model = this.navigationRepository.SearchByString(q, N, F, T);
            return View(model);
        }
        public ActionResult OtherServices()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.navigationRepository.GetServicesLink(item);
            return View(items);
        }
        public ActionResult MenuLandingPage()
        {
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.navigationRepository.GetLinkMenuItems(item);
            return View(items);
        }

    }
}
using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class PublicationController : Controller
    {
        private readonly IPublicationRepository _publicationRepository;
        public PublicationController(IPublicationRepository publicationRepository)
        {
            this._publicationRepository = publicationRepository;
        }
        public ViewResult HomePublication()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var model = _publicationRepository.GetHomePagePublicationList(item);
            return View(model);
        }

        //public ViewResult PublicationList(string q,string focuseArea, int page = 1)
        //{
        //    if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
        //    {
        //        return null;
        //    }
        //    var item = RenderingContext.Current.Rendering.Item;
        //    var items = this.NewsRepository.GetNewByFilter(m, y, page, 10, item);
        //    return View(items);
        //}

        public ActionResult PublicationList(int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this._publicationRepository.GetPublicationList(page, pagesize, item);
            return View(items);
        }
    }
}
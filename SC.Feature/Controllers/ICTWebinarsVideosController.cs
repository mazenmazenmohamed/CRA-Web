using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class ICTWebinarsVideosController : Controller
    {
        private readonly IictWebinarsVideosRepository ICTWebinarsVideosRepository;
        public ICTWebinarsVideosController(IictWebinarsVideosRepository ictWebinarsVideosRepository)
        {
            this.ICTWebinarsVideosRepository = ictWebinarsVideosRepository;
        }
        public ActionResult ICTVideosList(int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this.ICTWebinarsVideosRepository.GetICTWebinarsVideosList(page, pagesize, item);
            return View(items);
        }

    }
}
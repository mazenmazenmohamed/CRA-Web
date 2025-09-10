using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class VideosController : Controller
    {
        // GET: Videos


        private readonly IVideosRepository VideosRepository;

        public VideosController(IVideosRepository videoRepository)
        {
            this.VideosRepository = videoRepository;
        }
        public ActionResult VideosListView(int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this.VideosRepository.GetVideosList(page, pagesize, item);
            return View(items);
        }
    }
}
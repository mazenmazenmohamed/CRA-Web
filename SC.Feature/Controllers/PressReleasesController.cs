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
    public class PressReleasesController : Controller
    {

        private readonly IPressReleasesRepository _IPressReleasesRepository;
        public PressReleasesController(IPressReleasesRepository iPressReleasesRepository)
        {
            this._IPressReleasesRepository = iPressReleasesRepository;
        }
        // GET: PressReleases
        public ActionResult PressReleasesListView(string NewsEvent,string focusArea, int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this._IPressReleasesRepository.GetPressReleasesWithFilter(NewsEvent, focusArea, page, pagesize, item);
            return View(items);
        }
    }
}
using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Controllers;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class EventController : SitecoreController
    {
        private readonly IEventRepository _EventRepository;
        public EventController(IEventRepository eventRepository)
        {
            _EventRepository = eventRepository;
        }

        public ActionResult HomeEventList()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this._EventRepository.GetHomePageEvents(item);
            return View(items);
        }
        public ActionResult EventListWithFilter(int m = 0, int y = 0, int page = 1)
        {

            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this._EventRepository.GetEventByFilter(m, y, page, 10, item);
            return View(items);
        }
        public ActionResult EventList(int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this._EventRepository.GetEventList(page, pagesize, item);
            return View(items);
        }
    }
}
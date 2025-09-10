using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsRepository NewsRepository;
        public NewsController(INewsRepository newsRepository)
        {
            this.NewsRepository = newsRepository;
        }
        public ActionResult TopNews()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.NewsRepository.GetTopNews(item);
            
            return View(items.Any()?items.ToList(): items);
        }

        public ActionResult InnerPageNews()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.NewsRepository.GetTopNews(item);
            return View(items.ToList());
        }

        public ActionResult TopNewsSlider()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.NewsRepository.GetTopNews(item);
            return View(items.ToList());

        }
        public ActionResult NewsListWithFilter(int m=0,int y=0, int page=1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.NewsRepository.GetNewByFilter(m,y,page,10,item);
            return View(items);
        }
        public ActionResult NewsList(int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this.NewsRepository.GetNewList(page, pagesize, item);
            return View(items);
        }

    }
}
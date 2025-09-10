using SC.Common;
using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace SC.Feature.Repositories
{

    [Service(typeof(IAnnouncementAndNewsRepositiory))]
    public class AnnouncementAndNewsRepositiory : IAnnouncementAndNewsRepositiory
    {
        public AnnouncementAndNewsListViewModel GetAnnouncementWithFilter(int page, int PageSize, Item RootItem)
        {
            AnnouncementAndNewsListViewModel model = new AnnouncementAndNewsListViewModel();
            //model.FocusArea = new List<SelectListItem>();
            //model.NewsEvent = new List<SelectListItem>();
            //var selectFocusAreaLable = Sitecore.Globalization.Translate.TextByLanguage("SelectFocusArea", Sitecore.Globalization.Language.Current);
            //var selectNewsEventLable = Sitecore.Globalization.Translate.TextByLanguage("SelectNewsAndEvent", Sitecore.Globalization.Language.Current);
            //model.FocusArea.Add(new SelectListItem { Text = selectFocusAreaLable, Value = "0" });
            //model.NewsEvent.Add(new SelectListItem { Text = selectNewsEventLable, Value = "0" });
            List<Item> beforfiler = new List<Item>();
            var lestofPublication = RootItem.Children;

            //Sitecore.Data.Database webDb = Sitecore.Configuration.Factory.GetDatabase("web");
            //var Focusarealist = webDb.GetItem(Templates.AnnouncementAndNews.FocusAreaID);
            //var NewsEventslist = webDb.GetItem(Templates.AnnouncementAndNews.NewsOREventTypeID);
            //if (NewsEventslist != null && NewsEventslist.HasChildren)
            //{
            //    foreach (var item in NewsEventslist.Children.ToList())
            //    {
            //        if (item.Fields[Templates.Category.Fields.CategoryName].HasValue)
            //        {
            //            SelectListItem selectListItem = new SelectListItem();
            //            selectListItem.Text = item.Fields[Templates.Category.Fields.CategoryName].Value;
            //            selectListItem.Value = item.ID.ToString();
            //            model.NewsEvent.Add(selectListItem);
            //        }
            //    }


            //}
            //if (Focusarealist != null && Focusarealist.HasChildren)
            //{
            //    foreach (var item in Focusarealist.Children.ToList())
            //    {
            //        if (item.Fields[Templates.Category.Fields.CategoryName].HasValue)
            //        {
            //            SelectListItem selectListItem = new SelectListItem();
            //            selectListItem.Text = item.Fields[Templates.Category.Fields.CategoryName].Value;
            //            selectListItem.Value = item.ID.ToString();
            //            model.FocusArea.Add(selectListItem);
            //        }
            //    }


            //}

            beforfiler = lestofPublication.OrderByDescending(x => x.Fields[Templates.AnnouncementAndNews.Fields.PublishedDate].GetDateTime()).ToList();
            //if (focusArea != null && focusArea != "0")
            //{
            //    beforfiler = beforfiler.Where(x => x.Fields[Templates.AnnouncementAndNews.Fields.FocusArea].HasValue && x.Fields[Templates.AnnouncementAndNews.Fields.FocusArea].Value.Contains(focusArea)).ToList();
            //}
            //if (NewsEvent != null && NewsEvent != "0")
            //{
            //    beforfiler = beforfiler.Where(x => x.Fields[Templates.AnnouncementAndNews.Fields.NewsOREventType].HasValue && x.Fields[Templates.AnnouncementAndNews.Fields.NewsOREventType].Value.Contains(NewsEvent)).ToList();
            //}
           

            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.AnnouncementAndNewsList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }
    }
}
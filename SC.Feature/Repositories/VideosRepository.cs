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
    [Service(typeof(IVideosRepository))]
    public class VideosRepository : IVideosRepository
    {
        public VideosViewModel GetVideosList(int page, int PageSize, Item RootItem)
        {
            VideosViewModel model = new VideosViewModel();
            List<Item> beforfiler = new List<Item>();
            var listofnews = RootItem.Children;

            beforfiler = listofnews.OrderByDescending(x => x.Fields[Templates.Videos.Fields.PublishedDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {
                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.VideosList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }
    }
}
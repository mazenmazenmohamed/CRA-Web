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
    [Service(typeof(IictWebinarsVideosRepository))]
    public class ICTWebinarsVideosRepository : IictWebinarsVideosRepository
    {
        public ICTWebinarsVideosModel GetICTWebinarsVideosList(int page, int PageSize, Item RootItem)
        {
            ICTWebinarsVideosModel model = new ICTWebinarsVideosModel();
            var ICTWebinarsVideosList = RootItem.Children;
            if (ICTWebinarsVideosList != null && ICTWebinarsVideosList.Count > 0)
            {

                model.TotalRecored = ICTWebinarsVideosList.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)ICTWebinarsVideosList.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.ICTWebinarsVideosList = ICTWebinarsVideosList.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }
    }
}
using SC.Common;
using SC.Common.Infrastructure;
using SC.Feature.Repositories.interfaces;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SC.Common.Extensions;
using SC.Feature.Models;

namespace SC.Feature.Repositories
{
    [Service(typeof(IPublicationRepository))]
    public class PublicationRepository : IPublicationRepository
    {
        public IEnumerable<Item> GetHomePagePublicationList(Item Root)
        {
            List<Item> result = new List<Item>();

            result = GetAllChiledPublication(result, Root);
            if (result != null && result.Count() > 0)
                result = result.OrderByDescending(c => c.Fields[Templates.PublicationsPage.Fields.PublicationDate].GetDateTime(1)).ToList();
            return result;
        }


        public List<Item> GetAllChiledPublication(List<Item> result, Item ParentItem)
        {

            if (ParentItem.Fields[Templates.PublicationsPage.Fields.ShowInHome].IsChecked())
                result.Add(ParentItem);
            var ChildItem = ParentItem.GetChildren();
            if (ChildItem != null && ChildItem.Count() > 0)
            {
                foreach (var item in ChildItem.ToList())
                {
                    result = GetAllChiledPublication(result, item);
                }
            }

            return result;


        }

        public PublicationViewModel GetPublicationList(int page, int PageSize, Item RootItem)
        {
            PublicationViewModel model = new PublicationViewModel();
            List<Item> beforfiler = new List<Item>();
            var listofnews = RootItem.Children;

            beforfiler = listofnews.OrderByDescending(x => x.Fields[Templates.PublicationsPage.Fields.PublicationDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.GetPublicationList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }



    }
}
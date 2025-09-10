using SC.Common;
using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Repositories.interfaces;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Repositories
{

    [Service(typeof(IAdvertisementRepository))]
    public class AdvertisementRepository: IAdvertisementRepository
    {

        public IList<Item> GetHomePageAdvertisement(Item NewsRoot)
        {
            IList<Item> result = new List<Item>();

            DateTime currentdate = DateTime.Now;

            result = NewsRoot.Children.Where(x => x.Fields[Templates.Advertisement.Fields.StartDate].GetDateTime(1) <= currentdate && x.Fields[Templates.Advertisement.Fields.EndDate].GetDateTime(1)>=currentdate).ToList();

            return result;

        }
    }
}
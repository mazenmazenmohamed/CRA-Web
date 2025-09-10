using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface IAdvertisementRepository
    {
        IList<Item> GetHomePageAdvertisement(Item NewsRoot);
    }
}

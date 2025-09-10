using SC.Feature.Models;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface IEventRepository
    {
        IList<Item> GetHomePageEvents(Item Root);
        EventViewModel GetEventByFilter(int Month, int Year, int page, int PageSize, Item RootItem);
        EventViewModel GetEventList(int page, int PageSize, Item RootItem);
    }
}

using SC.Feature.Models;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface INewsRepository
    {
        IEnumerable<Item> GetTopNews(Item NewsRoot);
        NewsViewModel GetNewByFilter(int Month, int Year, int page, int PageSize, Item RootItem);
        NewsViewModel GetNewList(int page, int PageSize, Item RootItem);
    }
}

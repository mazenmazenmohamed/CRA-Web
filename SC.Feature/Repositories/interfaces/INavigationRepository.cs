using SC.Feature.Models;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SC.Feature.Repositories.interfaces
{
    public interface INavigationRepository
    {
        NavigationItems GetLinkMenuItems(Item menuItem);
        NavigationItems GetFooterLinkMenuItems(Item menuRoot);
        NavigationItems GetSiteMapLinks(Item menuRoot);
        NavigationItems GetBreadcrumb();
        NavigationItems InnerPageMenu();
        NavigationItems GetServicesLink(Item menuItem);
        //List<SearchResultItem> SearchByString(string Query, int page = 0, int pageSize = 0);

        SearchResult SearchByString(string Query, string N, string F, string T, int page = 0, int pageSize = 0);
    }
}

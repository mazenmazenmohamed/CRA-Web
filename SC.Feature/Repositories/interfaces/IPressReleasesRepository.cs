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
    public interface IPressReleasesRepository
    {
        PressReleasesListViewModel GetPressReleasesWithFilter(string NewsEvent, string focusArea, int page, int PageSize, Item RootItem);
    }
}
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class SearchResult
    {
        public List<SelectListItem> FocusArea { get; set; }
        public string Q { get; set; }
        public string N { get; set; }
        public string F { get; set; }
        public string T { get; set; }
        public List<SearchResultItem> SearchList { get; set; }

    }
}
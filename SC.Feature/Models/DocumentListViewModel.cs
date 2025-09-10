using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class DocumentListViewModel: PagedList
    {
        public List<SelectListItem> FocusArea { get; set; }
        public string fa { get; set; }
        public string q { get; set; }
        public List<Item> DocList { get; set; }
    }
}
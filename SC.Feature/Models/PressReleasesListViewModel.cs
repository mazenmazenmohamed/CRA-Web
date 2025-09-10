using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class PressReleasesListViewModel : PagedList
    {
        public List<SelectListItem> NewsEvent { get; set; }
        public List<SelectListItem> FocusArea { get; set; }
        public List<Item> PressRelList { get; set; }
    }
}
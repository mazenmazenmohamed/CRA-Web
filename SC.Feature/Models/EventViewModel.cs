using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class EventViewModel:PagedList
    {
        public List<SelectListItem> MonthList { get; set; }
        public List<SelectListItem> YearList { get; set; }
        public string m { get; set; }
        public string y { get; set; }
        public List<Item> EventList { get; set; }
    }
}
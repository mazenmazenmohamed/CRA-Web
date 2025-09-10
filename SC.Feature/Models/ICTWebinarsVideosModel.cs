using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Models
{
    public class ICTWebinarsVideosModel : PagedList
    {
        public List<Item> ICTWebinarsVideosList { get; set; }
    }
}
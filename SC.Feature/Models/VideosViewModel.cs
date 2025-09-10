using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Models
{
    public class VideosViewModel :PagedList
    {
        public List<Item> VideosList { get; set; }
    }
}
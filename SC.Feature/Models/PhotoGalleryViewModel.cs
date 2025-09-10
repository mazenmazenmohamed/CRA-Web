using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Models
{
    public class PhotoGalleryViewModel : PagedList
    {
        public List<Item> PhotoList { get; set; }
    }
}
using SC.Feature.Models;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Feature.Repositories.interfaces
{
    public interface IPhotoGalleryRepository
    {
        PhotoGalleryViewModel GetPhotoList(int page, int PageSize, Item RootItem, string str);
    }
}
using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class PhotoGalleryController : Controller
    {
        // GET: PhotoGallery

        private readonly IPhotoGalleryRepository PhotoGalleryRepository;

        public PhotoGalleryController(IPhotoGalleryRepository photoRepository)
        {
            this.PhotoGalleryRepository = photoRepository;
        }
        public ActionResult PhotoGalleryListView(int page=1, string str="")
        {
            if(string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 4;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this.PhotoGalleryRepository.GetPhotoList(page, pagesize, item, str);
            return View(items);
        }
    }
}
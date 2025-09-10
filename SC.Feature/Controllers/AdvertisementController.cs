using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore.Mvc.Controllers;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class AdvertisementController : SitecoreController
    {

        private readonly IAdvertisementRepository _AdvertisementRepository;
        public AdvertisementController(IAdvertisementRepository advertisementRepository)
        {
            this._AdvertisementRepository = advertisementRepository;
        }


        public ActionResult HomeAdvertisments()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this._AdvertisementRepository.GetHomePageAdvertisement(item);
            return View(items);

        }
    }
}
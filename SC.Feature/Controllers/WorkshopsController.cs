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
    public class WorkshopsController : SitecoreController
    {

        private readonly IWorkshopsRepository WorkshopsRepository;
        public WorkshopsController(IWorkshopsRepository workshopsRepository)
        {
            this.WorkshopsRepository = workshopsRepository;
        }
        public ActionResult TopWorkshopSession()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.WorkshopsRepository.GetTopWorkshopSession(item);
            return View(items);
        }

        public ActionResult InnerPageWorkshopSession()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.WorkshopsRepository.GetTopWorkshopSession(item);
            return View(items);
        }
        public ActionResult ActiveWorkshopSessionlist()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.WorkshopsRepository.GetActiveWorkshopSession(item);
            return View(items);
        }
        public ActionResult TopWorkshopSessionSlider()
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var items = this.WorkshopsRepository.GetTopWorkshopSession(item);
            return View(items);

        }

        public ActionResult RegisterNow(string WorkshopId)
        {
            WorkshopsRegisterViewModel model = new WorkshopsRegisterViewModel();
            if(!string.IsNullOrEmpty(WorkshopId))
            model = this.WorkshopsRepository.GetworkshopsRegisterModel(WorkshopId);
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PayNow(WorkshopsRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                model = this.WorkshopsRepository.WorkshopsRegister(model);
            }
            else
            {
                model = this.WorkshopsRepository.GetworkshopsRegisterModel(model.WorkshopID);
            }
            return Json(new{ result=true }, JsonRequestBehavior.AllowGet);

        }


    }
}
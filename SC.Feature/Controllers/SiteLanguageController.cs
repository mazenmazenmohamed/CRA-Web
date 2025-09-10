using SC.Feature.Repositories.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class SiteLanguageController : Controller
    {
        private readonly ILanguageRepository LanguageRepository;
        public SiteLanguageController(ILanguageRepository languageRepository)
        {
            this.LanguageRepository = languageRepository;
        }
        public ActionResult AllLaguages()
        {
            var model = LanguageRepository.GetWebsiteLaguages();
            return View(model);
        }
    }
}
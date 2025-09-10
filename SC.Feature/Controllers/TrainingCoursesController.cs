using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Sitecore.Mvc.Presentation;
using Sitecore.ContentSearch.SearchTypes;
using SC.Feature.Repositories.interfaces;


namespace SC.Feature.Controllers
{
    public class TrainingCoursesController : Controller
    {
        private readonly IDocumentRepository _IDocumentRepository;
        public TrainingCoursesController(IDocumentRepository iDocumentRepository)
        {
            this._IDocumentRepository = iDocumentRepository;
        }
        // GET: TrainingCourses
        public ActionResult TrainingCoursesList(string q, string fa, int page = 1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 8;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this._IDocumentRepository.GetTrainingCourses(q, fa, page, pagesize, item);
            return View(items);
        }
    }
}
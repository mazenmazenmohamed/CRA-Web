using SC.Feature.Repositories.interfaces;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Controllers
{
    public class DocumentController : Controller
    {

        private readonly IDocumentRepository _IDocumentRepository;
        public DocumentController(IDocumentRepository iDocumentRepository)
        {
            this._IDocumentRepository = iDocumentRepository;
        }
        // GET: Document
        public ActionResult DocumentList(string q, string fa, int page=1)
        {
            if (string.IsNullOrEmpty(RenderingContext.Current.Rendering.DataSource))
            {
                return null;
            }
            var item = RenderingContext.Current.Rendering.Item;
            var pagesize = 10;
            if (RenderingContext.Current.Rendering.Parameters != null && RenderingContext.Current.Rendering.Parameters["PageSize"] != null)
                int.TryParse(RenderingContext.Current.Rendering.Parameters["PageSize"], out pagesize);
            var items = this._IDocumentRepository.GetDocumentListWithFilter(q, fa,page, pagesize, item);
            return View(items);
            
        }

    }
}
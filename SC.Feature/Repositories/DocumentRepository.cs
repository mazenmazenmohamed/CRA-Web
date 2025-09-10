using SC.Common;
using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore.Data.Items;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Feature.Repositories
{

    [Service(typeof(IDocumentRepository))]
    public class DocumentRepository : IDocumentRepository
    {


        public DocumentListViewModel GetDocumentListWithFilter(string q, string focusArea, int page, int PageSize, Item RootItem)
        {
            DocumentListViewModel model = new DocumentListViewModel();
            model.FocusArea = new List<SelectListItem>();
            var selectFocusAreaLable = Sitecore.Globalization.Translate.TextByLanguage("SelectDocumentType", Sitecore.Globalization.Language.Current);
            model.FocusArea.Add(new SelectListItem { Text = selectFocusAreaLable, Value = "0" });
            List<Item> beforfiler = new List<Item>();
            var lestofPublication = RootItem.Children.Where(x=>x.Fields[Templates.DocumentPage.Fields.IsPublish].IsChecked());

            Sitecore.Data.Database webDb = Sitecore.Configuration.Factory.GetDatabase("web");
            var Focusarealist = webDb.GetItem(Templates.DocumentPage.DocumentTypeID);
            if (Focusarealist != null && Focusarealist.HasChildren)
            {
                foreach (var item in Focusarealist.Children.ToList())
                {
                    if (item.Fields[Templates.Category.Fields.CategoryName].HasValue && !item.Fields[Templates.Category.Fields.HideInSearch].IsChecked())
                    {
                        SelectListItem selectListItem = new SelectListItem();
                        selectListItem.Text = item.Fields[Templates.Category.Fields.CategoryName].Value;
                        selectListItem.Value = item.ID.ToString();
                        model.FocusArea.Add(selectListItem);
                    }
                }


            }

            beforfiler = lestofPublication.OrderByDescending(x => x.Fields[Templates.DocumentPage.Fields.DocumentDate].GetDateTime()).ToList();

            if (focusArea != null && focusArea != "0")
            {
                beforfiler = beforfiler.Where(x => x.Fields[Templates.DocumentPage.Fields.DocumentType].HasValue && x.Fields[Templates.DocumentPage.Fields.DocumentType].Value.Contains(focusArea)).ToList();

                model.fa = focusArea;
            }

            if (!string.IsNullOrEmpty(q))
            {
                beforfiler = beforfiler.Where(x => x.Fields[Templates.DocumentPage.Fields.DocumentTitle].HasValue 
                                                  && x.Fields[Templates.DocumentPage.Fields.DocumentTitle].Value.ToLower().Contains(q.ToLower())
                                                  ).ToList();
                model.q = q;
            }


           
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.DocList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }
        public DocumentListViewModel GetTrainingCourses(string q, string focusArea, int page, int PageSize, Item RootItem)
        {
            DocumentListViewModel model = new DocumentListViewModel();
            List<Item> beforfiler = new List<Item>();
            var lestofPublication = RootItem.Children;
            beforfiler = lestofPublication.Where(x=>x.Fields["Title"].HasValue).ToList();
            Sitecore.Data.Database webDb = Sitecore.Configuration.Factory.GetDatabase("web");

            if (focusArea != null && focusArea != "0")
            {
                beforfiler = beforfiler.ToList();

                model.fa = focusArea;
            }

            if (!string.IsNullOrEmpty(q))
            {
                beforfiler = beforfiler.ToList();
                model.q = q;
            }



            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.DocList = beforfiler.OrderByDescending(c => ((Sitecore.Data.Fields.DateField)c.Fields["Date"]).DateTime).Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }


    }
}
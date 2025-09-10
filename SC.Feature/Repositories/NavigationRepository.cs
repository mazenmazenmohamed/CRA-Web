using SC.Common;
using SC.Common.Extensions;
using SC.Common.Infrastructure;
using SC.Feature.Models;
using SC.Feature.Repositories.interfaces;
using Sitecore;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Linq.Utilities;
using Sitecore.ContentSearch.SearchTypes;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Data.Linq.SqlClient;
using Sitecore.ContentSearch.Linq;

namespace SC.Feature.Repositories
{
    [Service(typeof(INavigationRepository))]
    public class NavigationRepository : INavigationRepository
    {
        public Item ContextItem => RenderingContext.Current?.ContextItem ?? Sitecore.Context.Item;
        public NavigationItems GetLinkMenuItems(Item menuRoot)
        {
            if (menuRoot == null)
            {
                throw new ArgumentNullException(nameof(menuRoot));
            }
            NavigationItems result = new NavigationItems();
            result.Items = new List<NavigationItem>();
            this.GetParentNavigationItems(menuRoot, result, Templates.Navigation.Fields.ShowInHeaderNavigation);
            return result;
        }
        public NavigationItems GetFooterLinkMenuItems(Item menuRoot)
        {
            if (menuRoot == null)
            {
                throw new ArgumentNullException(nameof(menuRoot));
            }
            NavigationItems result = new NavigationItems();
            result.Items = new List<NavigationItem>();
            this.GetParentNavigationItems(menuRoot, result, Templates.Navigation.Fields.ShowInFooterNavigation);
            return result;
        }
        public NavigationItems GetSiteMapLinks(Item menuRoot)
        {
            if (menuRoot == null)
            {
                throw new ArgumentNullException(nameof(menuRoot));
            }
            NavigationItems result = new NavigationItems();
            result.Items = new List<NavigationItem>();
            this.GetParentNavigationItems(menuRoot, result, Templates.Navigation.Fields.ShowInSiteMap);
            return result;
        }
        //public List<SearchResultItem> SearchByString(string Query, int page = 0, int pageSize = 0)
        //{
        //    var SearchTemplate = Sitecore.Context.Database.Items.GetItem(Templates.SearchSetting.ID);
        //    var SearchTemplateList = SearchTemplate.GetMultiListValueItems(Templates.DataSourceSelector.Fields.SelectItem);
        //    Expression<Func<SearchResultItem, bool>> predicateQuery = PredicateBuilder.True<SearchResultItem>();
        //    if (SearchTemplateList != null)
        //    {
        //        foreach (var template in SearchTemplateList)
        //        {
        //            var templateFromDb = Sitecore.Context.Database.Items.GetItem(template.ID);
        //            if (templateFromDb != null)
        //                predicateQuery = predicateQuery.Or(p => p.TemplateName == templateFromDb.Name);
        //        }
        //    }
        //    ISearchIndex index = ContentSearchManager.GetIndex("sitecore_web_index");
        //    using (IProviderSearchContext context = index.CreateSearchContext())
        //    {
        //        var searchResult = context.GetQueryable<SearchResultItem>()
        //                             .Where(predicateQuery).Where(x => x.Content.Contains(Query) && x.Language == Sitecore.Globalization.Language.Current.Name);
        //        //if (searchResult != null)
        //        //{
        //        //    //model.TotalItems = (int)Math.Ceiling((decimal)searchResult.Count() / (decimal)pageSize);
        //        //    //model.CurrentPage = page < 0 ? (int)page : 1;
        //        //    //model.TotalPages = model.TotalItems > pageSize ? (model.TotalItems / 10) : 1;
        //        //    //model.EndPage = model.TotalPages;
        //        //    //var skippage = model.TotalItems > pageSize ? (page * pageSize) : 0;
        //        //    //var listofresult = searchResult.ToList().Skip(skippage).Take(pageSize);
        //        //    //foreach (var searchPage in listofresult)
        //        //    //{
        //        //    //    try
        //        //    //    {
        //        //    //        var getpage = searchPage.GetItem();
        //        //    //        if (getpage != null)
        //        //    //        {
        //        //    //            SearchResultData resultData = new SearchResultData();

        //        //    //            resultData.PageName = getpage.Fields["Subtitle"].ToString();
        //        //    //            resultData.Content = getpage.Fields["Content"].ToString();
        //        //    //            resultData.Pagelink = HttpContext.Current.Request.Url.AbsoluteUri.Replace(HttpContext.Current.Request.Url.PathAndQuery, LinkManager.GetItemUrl(getpage));
        //        //    //            result.Add(resultData);
        //        //    //        }
        //        //    //    }
        //        //    //    catch { }
        //        //    //}
        //        //    //model.SearchData = result;

        //        //}
        //        return searchResult.ToList();
        //    }


        //}

        public SearchResult SearchByString(string Query, string N, string From, string To, int page = 0, int pageSize = 0)
        {
            SearchResult model = new SearchResult();
            model.Q = Query;
            model.F = From;
            model.T = To;
            model.FocusArea = new List<SelectListItem>();
            var selectFocusAreaLable = Sitecore.Globalization.Translate.TextByLanguage("Select", Sitecore.Globalization.Language.Current);
            model.FocusArea.Add(new SelectListItem { Text = selectFocusAreaLable, Value = "0" });
            List<Item> beforfiler = new List<Item>();
            //var lestofPublication = RootItem.Children;


            Sitecore.Data.Database webDb = Sitecore.Configuration.Factory.GetDatabase("web");
            var Focusarealist = webDb.GetItem(Templates.DocumentPage.FocusAreaID);
            if (Focusarealist != null && Focusarealist.HasChildren)
            {
                foreach (var item in Focusarealist.Children.ToList())
                {
                    if (item.Fields[Templates.Category.Fields.CategoryName].HasValue)
                    {
                        SelectListItem selectListItem = new SelectListItem();
                        selectListItem.Text = item.Fields[Templates.Category.Fields.CategoryName].Value;
                        selectListItem.Value = item.Fields[Templates.Category.Fields.CategoryName].Value;
                        model.FocusArea.Add(selectListItem);
                    }
                }


            }


            var SearchTemplate = Sitecore.Context.Database.Items.GetItem(Templates.SearchSetting.ID);
            var SearchTemplateList = SearchTemplate.GetMultiListValueItems(Templates.DataSourceSelector.Fields.SelectItem);
            Expression<Func<SearchResultItem, bool>> predicateQuery = PredicateBuilder.True<SearchResultItem>();
            if (SearchTemplateList != null)
            {
                foreach (var template in SearchTemplateList)
                {
                    var templateFromDb = Sitecore.Context.Database.Items.GetItem(template.ID);
                    if (templateFromDb != null)
                        predicateQuery = predicateQuery.Or(p => p.TemplateName == templateFromDb.Name);
                }
            }
            
            ISearchIndex index = ContentSearchManager.GetIndex("sitecore_web_index");
            //Solr
            //using (IProviderSearchContext context = index.CreateSearchContext())
            //{
            //    var searchResult = context.GetQueryable<SearchResultItem>()
            //                         .Where(predicateQuery).Where(x =>  x.Content.Contains(Query) && x.Language == Sitecore.Globalization.Language.Current.Name);
            //    if (!string.IsNullOrEmpty(From) || !string.IsNullOrEmpty(To))
            //    {
            //        //searchResult = searchResult.Where(predicateQuery).Where(x => x.Content.Contains(F) && x.Language == Sitecore.Globalization.Language.Current.Name);
            //        //beforfiler = beforfiler.Where(x => x.Fields[Templates.DocumentPage.Fields.FocusArea].HasValue && x.Fields[Templates.DocumentPage.Fields.FocusArea].Value.Contains(focusArea)).ToList();
            //        searchResult = context.GetQueryable<SearchResultItem>()
            //                         .Where(predicateQuery).Where(x => x.Content.Contains(Query) && x.Language == Sitecore.Globalization.Language.Current.Name).Where(x => x.CreatedDate >= DateTime.ParseExact(From, "MM/dd/yyyy", CultureInfo.InvariantCulture) && x.CreatedDate <= DateTime.ParseExact(To, "MM/dd/yyyy", CultureInfo.InvariantCulture));


            //    }
            //    if (!string.IsNullOrEmpty(N))
            //    {
            //        searchResult = context.GetQueryable<SearchResultItem>()
            //                         .Where(predicateQuery).Where(x => x.Content.Contains(N) && x.Language == Sitecore.Globalization.Language.Current.Name);
            //        //searchResult = searchResult.Where(x => x.Fields[Templates.DocumentPage.Fields.FocusArea].Value.Contains(N)).ToList();
            //    }

            //    //if (searchResult != null)
            //    //{
            //    //    //model.TotalItems = (int)Math.Ceiling((decimal)searchResult.Count() / (decimal)pageSize);
            //    //    //model.CurrentPage = page < 0 ? (int)page : 1;
            //    //    //model.TotalPages = model.TotalItems > pageSize ? (model.TotalItems / 10) : 1;
            //    //    //model.EndPage = model.TotalPages;
            //    //    //var skippage = model.TotalItems > pageSize ? (page * pageSize) : 0;
            //    //    //var listofresult = searchResult.ToList().Skip(skippage).Take(pageSize);
            //    //    //foreach (var searchPage in listofresult)
            //    //    //{
            //    //    //    try
            //    //    //    {
            //    //    //        var getpage = searchPage.GetItem();
            //    //    //        if (getpage != null)
            //    //    //        {
            //    //    //            SearchResultData resultData = new SearchResultData();

            //    //    //            resultData.PageName = getpage.Fields["Subtitle"].ToString();
            //    //    //            resultData.Content = getpage.Fields["Content"].ToString();
            //    //    //            resultData.Pagelink = HttpContext.Current.Request.Url.AbsoluteUri.Replace(HttpContext.Current.Request.Url.PathAndQuery, LinkManager.GetItemUrl(getpage));
            //    //    //            result.Add(resultData);
            //    //    //        }
            //    //    //    }
            //    //    //    catch { }
            //    //    //}
            //    //    //model.SearchData = result;

            //    //}
            //    model.SearchList = searchResult.OrderByDescending(x=>x.CreatedDate).ToList();
            //    return model;
            //}

            //Azure
            if (!string.IsNullOrEmpty(Query))
                Query = $@"""{Query.Trim()}""";
            if (!string.IsNullOrEmpty(N))
                N = $@"""{N.Trim()}""";
            using (IProviderSearchContext context = index.CreateSearchContext())
            {
                var searchResult = context.GetQueryable<SearchResultItem>()
                                     .Where(predicateQuery).Where(x => x.Content.Like(Query) && x.Language == Sitecore.Globalization.Language.Current.Name);
                if (!string.IsNullOrEmpty(From) || !string.IsNullOrEmpty(To))
                {
                    //searchResult = searchResult.Where(predicateQuery).Where(x => x.Content.Contains(F) && x.Language == Sitecore.Globalization.Language.Current.Name);
                    //beforfiler = beforfiler.Where(x => x.Fields[Templates.DocumentPage.Fields.FocusArea].HasValue && x.Fields[Templates.DocumentPage.Fields.FocusArea].Value.Contains(focusArea)).ToList();
                    searchResult = context.GetQueryable<SearchResultItem>()
                                     .Where(predicateQuery).Where(x => x.Content.Like(Query) && x.Language == Sitecore.Globalization.Language.Current.Name).Where(x => x.CreatedDate >= DateTime.ParseExact(From, "MM/dd/yyyy", CultureInfo.InvariantCulture) && x.CreatedDate <= DateTime.ParseExact(To, "MM/dd/yyyy", CultureInfo.InvariantCulture));


                }
                if (!string.IsNullOrEmpty(N))
                {
                    searchResult = context.GetQueryable<SearchResultItem>()
                                     .Where(predicateQuery).Where(x => x.Content.Like(N) && x.Language == Sitecore.Globalization.Language.Current.Name);
                    //searchResult = searchResult.Where(x => x.Fields[Templates.DocumentPage.Fields.FocusArea].Value.Contains(N)).ToList();
                }

                //if (searchResult != null)
                //{
                //    //model.TotalItems = (int)Math.Ceiling((decimal)searchResult.Count() / (decimal)pageSize);
                //    //model.CurrentPage = page < 0 ? (int)page : 1;
                //    //model.TotalPages = model.TotalItems > pageSize ? (model.TotalItems / 10) : 1;
                //    //model.EndPage = model.TotalPages;
                //    //var skippage = model.TotalItems > pageSize ? (page * pageSize) : 0;
                //    //var listofresult = searchResult.ToList().Skip(skippage).Take(pageSize);
                //    //foreach (var searchPage in listofresult)
                //    //{
                //    //    try
                //    //    {
                //    //        var getpage = searchPage.GetItem();
                //    //        if (getpage != null)
                //    //        {
                //    //            SearchResultData resultData = new SearchResultData();

                //    //            resultData.PageName = getpage.Fields["Subtitle"].ToString();
                //    //            resultData.Content = getpage.Fields["Content"].ToString();
                //    //            resultData.Pagelink = HttpContext.Current.Request.Url.AbsoluteUri.Replace(HttpContext.Current.Request.Url.PathAndQuery, LinkManager.GetItemUrl(getpage));
                //    //            result.Add(resultData);
                //    //        }
                //    //    }
                //    //    catch { }
                //    //}
                //    //model.SearchData = result;

                //}
                model.SearchList = searchResult.OrderByDescending(x => x.CreatedDate).ToList();
                return model;
            }


        }

        public NavigationItems GetBreadcrumb()
        {
            var items = new NavigationItems
            {
                Items = this.GetNavigationHierarchy(true).Reverse().ToList()
            };

            for (var i = 0; i < items.Items.Count - 1; i++)
            {
                items.Items[i].Level = i;
            }

            return items;
        }
        public NavigationItems InnerPageMenu()
        {
            var item = this.ContextItem;
            NavigationItems result = new NavigationItems();
            result.Items = new List<NavigationItem>();
            if (item.Parent != null)
            {
                foreach (var child in item.Parent.Children.ToList())
                {
                    if (child.Fields[Templates.Navigation.Fields.ShowInHeaderNavigation].IsChecked())
                    {
                        result.Items.Add(new NavigationItem()
                        {
                            Item = child,
                            Url = LinkManager.GetItemUrl(child),
                        });
                    }
                }
            }
            return result;
        }
        #region Private Method
        private NavigationItems GetParentNavigationItems(Item parentItem, NavigationItems result, ID navigationFor)
        {


            if (parentItem.HasChildren && parentItem.Fields[Templates.Navigation.Fields.ShowChildren].IsChecked())
            {
                foreach (var children in parentItem.Children.ToList())
                {
                    if (children.Fields[navigationFor].IsChecked())
                    {
                        NavigationItem childrennavigationItem = new NavigationItem();
                        if (navigationFor == Templates.Navigation.Fields.ShowInHeaderNavigation && children.Fields[Templates.Navigation.Fields.RemovePageLinkFromHeaderNav].IsChecked())
                            childrennavigationItem.Url = "#";
                        else       
                        childrennavigationItem.Url = LinkManager.GetItemUrl(children);
                        childrennavigationItem.Item = children;
                        childrennavigationItem.SelectionId = LinkManager.GetItemUrl(children);
                        if (children.HasChildren && children.Fields[Templates.Navigation.Fields.ShowChildren].IsChecked())
                        {
                            childrennavigationItem.Children = new NavigationItems();
                            childrennavigationItem.Children.Items = new List<NavigationItem>();
                            childrennavigationItem.Children.Items = GetChildNavigationItems(children, navigationFor);
                        }
                        result.Items.Add(childrennavigationItem);
                    }
                }
            }

            return result;
        }
        private List<NavigationItem> GetChildNavigationItems(Item item, ID navigationFor)
        {
            List<NavigationItem> result = new List<NavigationItem>();
            foreach (var children in item.Children.ToList())
            {
                if (children.Fields[navigationFor].IsChecked())
                {
                    NavigationItem navigation = new NavigationItem();
                    navigation.Item = children;
                    if (navigationFor == Templates.Navigation.Fields.ShowInHeaderNavigation && children.Fields[Templates.Navigation.Fields.RemovePageLinkFromHeaderNav].IsChecked())
                        navigation.Url = "#";
                    else
                        navigation.Url = LinkManager.GetItemUrl(children);
                    navigation.SelectionId = LinkManager.GetItemUrl(children);
                    if (children.HasChildren)
                    {
                        navigation.Children = new NavigationItems();
                        navigation.Children.Items = new List<NavigationItem>();
                        this.GetParentNavigationItems(children, navigation.Children, navigationFor);
                    }
                    result.Add(navigation);

                }
            }
            return result;
        }
        private IEnumerable<NavigationItem> GetNavigationHierarchy(bool forceShowInMenu = false)
        {
            var item = this.ContextItem;
            while (item != null)
            {
                if (this.IncludeInNavigation(item, forceShowInMenu))
                {
                    yield return this.CreateNavigationItem(item, 0);
                }

                item = item.Parent;
            }
        }
        private bool IncludeInNavigation(Item item, bool forceShowInMenu = false)
        {
            return item.HasContextLanguage() && item.IsDerived(Templates.Navigation.ID) && (forceShowInMenu || MainUtil.GetBool(item[Templates.Navigation.Fields.ShowInHeaderNavigation], false));
        }

        private NavigationItem CreateNavigationItem(Item item, int level, int maxLevel = -1)
        {
            return new NavigationItem
            {
                Item = item,
                Url = LinkManager.GetItemUrl(item),
                Children = this.GetChildNavigationItems(item, level + 1, maxLevel),
            };
        }
        private NavigationItems GetChildNavigationItems(Item parentItem, int level, int maxLevel)
        {
            if (level > maxLevel || !parentItem.HasChildren)
            {
                return null;
            }
            var childItems = parentItem.Children.Where(item => this.IncludeInNavigation(item)).Select(i => this.CreateNavigationItem(i, level, maxLevel));
            return new NavigationItems
            {
                Items = childItems.ToList()
            };
        }

        public NavigationItems GetServicesLink(Item menuRoot)
        {
            if (menuRoot == null)
            {
                throw new ArgumentNullException(nameof(menuRoot));
            }
            NavigationItems result = new NavigationItems();
            result.Items = new List<NavigationItem>();
            this.GetParentNavigationItems(menuRoot, result, Templates.ServicesPage.Fields.ShowInOtherServicesMenu);
            return result;
        }

        #endregion Private Method
    }
}
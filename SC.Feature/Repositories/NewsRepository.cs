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
    [Service(typeof(INewsRepository))]
    public class NewsRepository : INewsRepository
    {
        public IEnumerable<Item> GetTopNews(Item NewsRoot)
        {
            return NewsRoot.Children.Where(x => x.Fields[Templates.NewsPage.Fields.ShowInHome].IsChecked()).OrderByDescending(x => x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime()).Take(3).ToList();

        }

        public NewsViewModel GetNewByFilter(int Month, int Year, int page, int PageSize, Item RootItem)
        {
            NewsViewModel model = new NewsViewModel();
            List<Item> beforfiler = new List<Item>();
            model.MonthList = new List<SelectListItem>();
            model.YearList = new List<SelectListItem>();
            model.MonthList.Add(new SelectListItem { Text = "Month", Value = "0" });
            for (int i = 1; i <= 12; i++)
            {
                //DateTime date =  DateTime.Parse("" + i.ToString() + "-1-" + DateTime.Now.Year);
                DateTime date = new DateTime(DateTime.Now.Year, i, 1);
                model.MonthList.Add(new SelectListItem { Text = date.ToString("MMMM"), Value = i.ToString() });
            }

            model.YearList.Add(new SelectListItem { Text = "Year", Value = "0" });

            DateTime startdate = DateTime.Now;
            startdate = startdate.AddYears(-3);
            for (int y = 1; y <= 5; y++)
            {
                model.YearList.Add(new SelectListItem { Text = startdate.AddYears(y).Year.ToString(), Value = startdate.AddYears(y).Year.ToString() });
            }
            model.m = Month.ToString();
            model.y = Year.ToString();
            var listofnews = RootItem.Children;
            DateTime filterStartdate = DateTime.Now;
            DateTime filterEndDate = DateTime.Now;
            bool filteris = false;
            string SMonth = Month.ToString();
            if (Month < 10)
            {
                SMonth = "0" + Month.ToString();
            }
            if (Month == 0 && Year > 0)
            {
                filterStartdate = new DateTime(Year, 1, 1);
                filterEndDate = new DateTime(Year, 12, 31);
                filteris = true;
            }
            else if (Year == 0 && Month > 0)
            {
                filterStartdate = new DateTime(DateTime.Now.Year, Month, 1);
                filterEndDate = new DateTime(DateTime.Now.Year, Month, DateTime.DaysInMonth(DateTime.Now.Year, Month));
                filteris = true;
            }
            else if (Year > 0 && Month > 0)
            {
                filterStartdate = new DateTime(Year, Month, 1);
                filterEndDate = new DateTime(Year, Month, DateTime.DaysInMonth(Year, Month));
                filteris = true;
            }
            if (filteris)
                beforfiler = listofnews.Where(x => x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime() >= filterStartdate && x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime() <= filterEndDate).OrderByDescending(x => x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime()).ToList();
            else
                beforfiler = listofnews.OrderByDescending(x => x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.NewList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }

        public NewsViewModel GetNewList(int page, int PageSize, Item RootItem)
        {
            NewsViewModel model = new NewsViewModel();
            List<Item> beforfiler = new List<Item>();
            model.MonthList = new List<SelectListItem>();
            model.YearList = new List<SelectListItem>();
            model.MonthList.Add(new SelectListItem { Text = "Month", Value = "0" });
            var listofnews = RootItem.Children;

            beforfiler = listofnews.OrderByDescending(x => x.Fields[Templates.NewsPage.Fields.PublishedDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.NewList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }
    }
}
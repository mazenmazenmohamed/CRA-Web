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
    [Service(typeof(IEventRepository))]
    public class EventRepository: IEventRepository
    {
        public IList<Item> GetHomePageEvents(Item Root)
        {
            IList<Item> result = new List<Item>();
            result = Root.Children.Where(x => x.Fields[Templates.EventPage.Fields.ShowInHome].IsChecked()).OrderBy(x => x.Fields[Templates.EventPage.Fields.StartDate].GetDateTime()).Take(10).ToList();
            return result;
        }
        public EventViewModel GetEventByFilter(int Month, int Year, int page, int PageSize, Item RootItem)
        {
            EventViewModel model = new EventViewModel();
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
            var listofEvent = RootItem.Children;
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
                beforfiler = listofEvent.Where(x => x.Fields[Templates.EventPage.Fields.StartDate].GetDateTime() >= filterStartdate && x.Fields[Templates.EventPage.Fields.EndDate].GetDateTime() <= filterEndDate).OrderByDescending(x => x.Fields[Templates.EventPage.Fields.StartDate].GetDateTime()).ToList();
            else
                beforfiler = listofEvent.OrderByDescending(x => x.Fields[Templates.EventPage.Fields.StartDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.EventList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;
        }


        public EventViewModel GetEventList(int page, int PageSize, Item RootItem)
        {
            EventViewModel model = new EventViewModel();
            List<Item> beforfiler = new List<Item>();
            model.MonthList = new List<SelectListItem>();
            model.YearList = new List<SelectListItem>();
            var listofEvent = RootItem.Children;
                beforfiler = listofEvent.OrderByDescending(x => x.Fields[Templates.EventPage.Fields.StartDate].GetDateTime()).ToList();
            if (beforfiler != null && beforfiler.Count > 0)
            {

                model.TotalRecored = beforfiler.Count();
                page = page - 1;
                model.TotlaPage = (int)Math.Ceiling((double)beforfiler.Count() / PageSize);
                var skipPage = PageSize * page;
                model.CurrentPage = page + 1;
                //  model.totalpageing = model.totalpageing + 1;
                model.EventList = beforfiler.Skip(skipPage).Take(PageSize).ToList();
            }
            return model;

        }
    }
}
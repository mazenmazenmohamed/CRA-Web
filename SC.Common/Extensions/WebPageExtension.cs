using SC.Common.Infrastructure;
using Sitecore.Data.Items;
using Sitecore.Links;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SC.Common.Extensions
{
    public static class WebPageExtension
    {
        public static string GetPageAccordion(this Item item)
        {
            string result = string.Empty;
            List<Item> allparent = new List<Item>();
            allparent = item.GetallParentItem(allparent);
            var total = allparent.Count();
            total = total - 1;
            for (int i = total; i >= 0; i--)
            {
                if (allparent[i].Fields[Templates.PageData.Fields.PageSubTitle] != null && !string.IsNullOrEmpty(allparent[i].Fields[Templates.PageData.Fields.PageSubTitle].Value))
                {
                    if (item.Fields[Templates.PageData.Fields.PageSubTitle].Value == allparent[i].Fields[Templates.PageData.Fields.PageSubTitle].Value)
                        result += "<li class=\"active\">" + allparent[i].Fields[Templates.PageData.Fields.PageSubTitle] + "</li>";
                    else
                        result += "<li> <a href=\"" + LinkManager.GetItemUrl(allparent[i]) + "\"  title=\"" + allparent[i].Fields[Templates.PageData.Fields.PageSubTitle] + "\">" + allparent[i].Fields[Templates.PageData.Fields.PageSubTitle] + "</a>";

                }
            }

            return result;
        }
        public static string GetPageAccordionWithPageTitle(this Item item)
        {
            string result = string.Empty;
            List<Item> allparent = new List<Item>();
            allparent = item.GetallParentItem(allparent);
            var total = allparent.Count();
            total = total - 1;
            for (int i = total; i >= 0; i--)
            {
                if (allparent[i].Fields[Templates.PageData.Fields.PageTitle] != null && !string.IsNullOrEmpty(allparent[i].Fields[Templates.PageData.Fields.PageTitle].Value))
                {
                    if (item.Fields[Templates.PageData.Fields.PageTitle].Value == allparent[i].Fields[Templates.PageData.Fields.PageTitle].Value)
                        result += "<li class=\"active\">" + allparent[i].Fields[Templates.PageData.Fields.PageTitle] + "</li>";
                    else
                        result += "<li> <a href=\"" + LinkManager.GetItemUrl(allparent[i]) + "\"  title=\"" + allparent[i].Fields[Templates.PageData.Fields.PageTitle] + "\">" + allparent[i].Fields[Templates.PageData.Fields.PageTitle] + "</a>";

                }
            }

            return result;
        }
        internal static List<Item> GetallParentItem(this Item item, List<Item> list)
        {
            list.Add(item);
            if (item.Parent != null && item.ID != Templates.PageData.HomePage)
                item.Parent.GetallParentItem(list);
            return list;


        }
    }
}
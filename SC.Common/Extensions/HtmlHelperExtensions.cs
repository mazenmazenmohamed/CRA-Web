using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Common.Extensions
{
    public static class HtmlHelperExtensions
    {
        public static IHtmlString TruncateAtWord(this HtmlHelper html, string str, int length)
        {
            if (str == null || str.Length < length)
                return html.Raw(str);
            int iNextSpace = str.LastIndexOf(" ", length, StringComparison.Ordinal);
            return html.Raw(string.Format("{0}<span class=\"dots\">...<span>", str.Substring(0, (iNextSpace > 0) ? iNextSpace : length).Trim()));
        }
    }
}
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Helpers;
using System;
using System.Web;

namespace SC.Common.Extensions
{
    public static class SitecoreHelperExtensions
    {
        public static HtmlString TrueDynamicPlaceholder(this SitecoreHelper helper, string placeholderName, bool useStaticPlaceholderNames = false)
        {
            return useStaticPlaceholderNames ? helper.Placeholder(placeholderName) : helper.DynamicPlaceholder(placeholderName);
        }
        public static HtmlString Field(this SitecoreHelper helper, ID fieldID, Item item)
        {
            Assert.ArgumentNotNullOrEmpty(fieldID, nameof(fieldID));
            Assert.IsNotNull(item, nameof(item));
            return helper.Field(fieldID.ToString(), item);
        }
        public static HtmlString Field(this SitecoreHelper helper, ID fieldID)
        {
            Assert.ArgumentNotNullOrEmpty(fieldID, nameof(fieldID));
            return helper.Field(fieldID.ToString());
        }
        public static HtmlString FiledWithTruncateAtWord(this SitecoreHelper helper, ID fieldID, Item item, int length)
        {
            HtmlString htmlString = new HtmlString("");
            Assert.ArgumentNotNullOrEmpty(fieldID, nameof(fieldID));
            string getstring = helper.Field(fieldID.ToString(), item).ToString();
            if (!string.IsNullOrWhiteSpace(getstring))
            {
                if (getstring.Length > length)
                {
                    var iNextSpace = getstring.LastIndexOf(" ", length, StringComparison.Ordinal);
                    getstring = string.Format("{0}<span class=\"dots\">...<span>", getstring.Substring(0, (iNextSpace > 0) ? iNextSpace : length).Trim());
                }
                htmlString = new HtmlString(getstring);
            }
            return htmlString;
        }

        public static HtmlString Field(this SitecoreHelper helper, ID fieldID, object parameters)
        {
            Assert.ArgumentNotNullOrEmpty(fieldID, nameof(fieldID));
            Assert.IsNotNull(parameters, nameof(parameters));
            return helper.Field(fieldID.ToString(), parameters);
        }


        public static HtmlString Field(this SitecoreHelper helper, ID fieldID, Item item, object parameters)
        {
            Assert.ArgumentNotNullOrEmpty(fieldID, nameof(fieldID));
            Assert.IsNotNull(item, nameof(item));
            Assert.IsNotNull(parameters, nameof(parameters));
            return helper.Field(fieldID.ToString(), item, parameters);
        }
        public static HtmlString ImageField(this SitecoreHelper helper, ID fieldID, Item item, int mh = 0, int mw = 0, string cssClass = null, bool disableWebEditing = false)
        {
            return helper.Field(fieldID.ToString(), item, new
            {
                mh,
                mw,
                DisableWebEdit = disableWebEditing,
                @class = cssClass ?? ""
            });
        }
    }
}
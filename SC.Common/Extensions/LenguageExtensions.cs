using SC.Common.Infrastructure;
using Sitecore.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SC.Common.Extensions
{
    public static class LenguageExtensions
    {
        public static IHtmlString T(this HtmlHelper html, string Key)
        {
            string result = Key;
            Sitecore.Data.Database webDb = Sitecore.Configuration.Factory.GetDatabase("web");
            var alllist = webDb.SelectItems("fast:/sitecore/system/Dictionary//*[@@templateid = '{6D1CD897-1936-4A3A-A511-289A94C2A7B1}']");
            var finditem = alllist.FirstOrDefault(x => x.Fields[Templates._Dictionaryentry.Fields.Key].HasValue && x.Fields[Templates._Dictionaryentry.Fields.Key].Value == Key && x.Language == Sitecore.Globalization.Language.Current);
            if (finditem != null)
                result = finditem.Fields[Templates._Dictionaryentry.Fields.Phrase].HasValue ? finditem.Fields[Templates._Dictionaryentry.Fields.Phrase].Value : Key;
            //return html.Raw(Sitecore.Globalization.Translate.TextByLanguage(Key, Sitecore.Globalization.Language.Current));
            return html.Raw(result);
        }
    }
}